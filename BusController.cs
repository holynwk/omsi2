using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BusController : MonoBehaviour
{
    public BusConfig config;
    public Transform[] wheelVisuals;
    public LayerMask groundMask = ~0;
    public int tireSubsteps = 2;

    private Rigidbody _rb;
    private RaycastWheel[] _wheels;
    private EngineModel _engine;
    private TorqueConverterModel _tc;
    private ClutchModel _clutch;
    private GearboxModel _gearbox;
    private DifferentialModel _diff;
    private BrakeSystem _brakes;
    private TractionControl _tcs;
    private SteeringSystem _steering;
    private AeroRollingResistance _aero;

    public float Throttle { get; private set; }
    public float Brake { get; private set; }
    public float Steer { get; private set; }

    public float EngineRpm => _engine != null ? _engine.Rpm : 0f;
    public int GearIndex => _gearbox != null ? _gearbox.CurrentGear : 0;

    public float LastFx { get; private set; }
    public float LastFy { get; private set; }
    public float LastSlipRatio { get; private set; }
    public float LastSlipAngle { get; private set; }

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        Setup();
    }

    private void Setup()
    {
        if (config == null) return;
        _rb.mass = config.curbMassKg;
        _rb.centerOfMass = config.centerOfMassOffset;

        _engine = new EngineModel(config);
        _tc = new TorqueConverterModel(config.torqueConverter);
        _clutch = new ClutchModel(config.clutch);
        _gearbox = new GearboxModel(config.gearbox);
        _diff = new DifferentialModel(config.differential);
        _brakes = new BrakeSystem(config.brakes, config.abs, config.retarder);
        _tcs = new TractionControl(config.tcs);
        _steering = new SteeringSystem(config.steering);
        _aero = new AeroRollingResistance(config, _rb);

        _wheels = new RaycastWheel[4];
        float halfWheelbase = config.wheelbaseMeters * 0.5f;
        float halfTrack = config.frontTrackMeters * 0.5f;
        Vector3[] localPos =
        {
            new Vector3(-halfTrack, 0f, halfWheelbase),
            new Vector3(halfTrack, 0f, halfWheelbase),
            new Vector3(-halfTrack, 0f, -halfWheelbase),
            new Vector3(halfTrack, 0f, -halfWheelbase)
        };
        for (int i = 0; i < _wheels.Length; i++)
        {
            var tire = new TireModelBrush(config.tire);
            bool steer = i < 2;
            bool drive = i >= 2;
            var sus = i < 2 ? config.frontSuspension : config.rearSuspension;
            _wheels[i] = new RaycastWheel(_rb, wheelVisuals != null && i < wheelVisuals.Length ? wheelVisuals[i] : null,
                localPos[i], sus, tire, config.wheelRadiusMeters, config.wheelInertia, tireSubsteps, groundMask, drive, steer);
        }
    }

    private void FixedUpdate()
    {
        if (config == null || _wheels == null) return;

        ReadInput();

        float dt = Time.fixedDeltaTime;
        float speed = _rb.velocity.magnitude;
        float steerAngle = _steering.GetWheelAngle(speed, Steer);
        _steering.ComputeAckermann(steerAngle, config.frontTrackMeters, config.wheelbaseMeters, out float steerL, out float steerR);

        for (int i = 0; i < _wheels.Length; i++)
        {
            float angle = _wheels[i].isSteer ? (i == 0 ? steerL : steerR) : 0f;
            _wheels[i].Simulate(angle, 0f, 0f, config.dryAsphalt, _rb.GetPointVelocity(_wheels[i].localPosition));
        }

        float wheelOmega = (_wheels[2].wheelAngularSpeed + _wheels[3].wheelAngularSpeed) * 0.5f;
        float drivelineOmega = wheelOmega * config.gearbox.finalDrive * _gearbox.GetRatio();
        float engineTorque = _engine.Update(Throttle, drivelineOmega * config.drivelineEfficiencyDrive, dt);
        engineTorque = _tcs.ModifyEngineTorque(LastSlipRatio, engineTorque);

        float turbineTorque;
        float toWheels;
        if (config.useTorqueConverter)
        {
            _tc.Update(_engine.Omega, drivelineOmega, engineTorque, dt, out turbineTorque);
            toWheels = turbineTorque;
        }
        else
        {
            _clutch.Update(1f, _engine.Omega, drivelineOmega, dt, out float clutchTorque);
            toWheels = clutchTorque;
        }

        _gearbox.UpdateAuto(Throttle, EngineRpm, dt);
        float gearRatio = _gearbox.GetRatio() * config.gearbox.finalDrive;
        float wheelTorque = toWheels * gearRatio * config.drivelineEfficiencyDrive;

        _diff.DistributeTorque(wheelTorque, _wheels[2].wheelAngularSpeed, _wheels[3].wheelAngularSpeed, out float tLeft, out float tRight);

        float retarder = _brakes.ComputeRetarderTorque(speed);
        float brakeTorqueRear = _brakes.ComputeWheelBrakeTorque(Brake, _wheels[2].normalForce, false, LastSlipRatio, dt) + retarder * 0.5f;
        float brakeTorqueFront = _brakes.ComputeWheelBrakeTorque(Brake, _wheels[0].normalForce, true, LastSlipRatio, dt);

        for (int i = 0; i < _wheels.Length; i++)
        {
            float drive = 0f;
            float brake = 0f;
            if (_wheels[i].isDrive)
            {
                drive = i == 2 ? tLeft : tRight;
                brake = brakeTorqueRear;
            }
            else
            {
                brake = brakeTorqueFront;
            }
            _wheels[i].Simulate(_wheels[i].steerAngle, drive, brake, config.dryAsphalt, _rb.GetPointVelocity(_wheels[i].localPosition));
        }

        ApplyAntiRoll(_wheels[0], _wheels[1], config.antiRollFront);
        ApplyAntiRoll(_wheels[2], _wheels[3], config.antiRollRear);

        LastFx = _wheels[2].lastFx + _wheels[3].lastFx;
        LastFy = _wheels[2].lastFy + _wheels[3].lastFy;
        LastSlipRatio = (_wheels[2].lastSlipRatio + _wheels[3].lastSlipRatio) * 0.5f;
        LastSlipAngle = (_wheels[2].lastSlipAngle + _wheels[3].lastSlipAngle) * 0.5f;

        _aero.Apply();
    }

    private void ApplyAntiRoll(RaycastWheel left, RaycastWheel right, float rate)
    {
        if (!(left.isGrounded && right.isGrounded)) return;
        float force = rate * (left.compression - right.compression);
        _rb.AddForceAtPosition(left.contactNormal * -force, left.contactPoint, ForceMode.Force);
        _rb.AddForceAtPosition(right.contactNormal * force, right.contactPoint, ForceMode.Force);
    }

    private void ReadInput()
    {
        Throttle = Mathf.Clamp01(Input.GetAxis("Vertical"));
        Brake = Mathf.Clamp01(Input.GetKey(KeyCode.Space) ? 1f : Mathf.Max(0f, -Input.GetAxis("Vertical")));
        Steer = Mathf.Clamp(Input.GetAxis("Horizontal"), -1f, 1f);
    }
}
