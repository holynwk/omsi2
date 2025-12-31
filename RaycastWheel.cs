using UnityEngine;

public class RaycastWheel
{
    public Transform visual;
    public Vector3 localPosition;
    public bool isDrive;
    public bool isSteer;
    public SuspensionSettings suspension;
    public TireModelBrush tireModel;
    public float wheelRadius;
    public float wheelInertia;

    public float steerAngle;
    public float compression;
    public float compressionVelocity;
    public float normalForce;
    public float wheelAngularSpeed;
    public Vector3 contactPoint;
    public Vector3 contactNormal;
    public bool isGrounded;

    public float lastFx;
    public float lastFy;
    public float lastSlipRatio;
    public float lastSlipAngle;

    private readonly Rigidbody _rigidbody;
    private readonly int _substeps;
    private float _substepDelta => Time.fixedDeltaTime / _substeps;
    private readonly LayerMask _layerMask;

    public RaycastWheel(Rigidbody rb, Transform visual, Vector3 localPos, SuspensionSettings sus, TireModelBrush tire, float radius, float inertia, int substeps, LayerMask mask, bool drive, bool steer)
    {
        _rigidbody = rb;
        this.visual = visual;
        localPosition = localPos;
        suspension = sus;
        tireModel = tire;
        wheelRadius = radius;
        wheelInertia = Mathf.Max(0.01f, inertia);
        _substeps = Mathf.Max(1, substeps);
        _layerMask = mask;
        isDrive = drive;
        isSteer = steer;
    }

    public void Simulate(float steerInput, float driveTorque, float brakeTorque, SurfaceProfile surface, Vector3 chassisVelocity)
    {
        steerAngle = steerInput;
        float remainingTorque = driveTorque - brakeTorque * Mathf.Sign(wheelAngularSpeed);
        for (int i = 0; i < _substeps; i++)
        {
            Step(surface, chassisVelocity, remainingTorque / _substeps);
        }
    }

    private void Step(SurfaceProfile surface, Vector3 chassisVelocity, float torque)
    {
        Vector3 worldPos = _rigidbody.transform.TransformPoint(localPosition);
        Vector3 down = -_rigidbody.transform.up;
        isGrounded = Physics.Raycast(worldPos, down, out RaycastHit hit, suspension.travel + wheelRadius, _layerMask);
        float targetCompression = 0f;
        if (isGrounded)
        {
            contactPoint = hit.point;
            contactNormal = hit.normal;
            float distance = hit.distance - wheelRadius;
            targetCompression = Mathf.Max(0f, suspension.travel - distance);
        }
        float prevCompression = compression;
        compression = Mathf.Clamp(targetCompression, 0f, suspension.travel);
        compressionVelocity = (compression - prevCompression) / _substepDelta;

        normalForce = 0f;
        if (compression > 0f && isGrounded)
        {
            float springForce = suspension.springRate * compression;
            float damperForce = suspension.damperRate * compressionVelocity;
            float bumpStop = Mathf.Max(0f, compression - suspension.travel) * suspension.bumpStopRate;
            normalForce = Mathf.Max(0f, springForce + damperForce + bumpStop);
            Vector3 force = contactNormal * normalForce;
            _rigidbody.AddForceAtPosition(force, contactPoint, ForceMode.Force);
        }

        if (!isGrounded)
        {
            tireModel.ResetRelaxation();
            ApplyAngularDynamics(torque, 0f);
            lastFx = lastFy = lastSlipRatio = lastSlipAngle = 0f;
            return;
        }

        Vector3 wheelForward = Quaternion.AngleAxis(steerAngle, _rigidbody.transform.up) * _rigidbody.transform.forward;
        Vector3 wheelRight = Vector3.Cross(contactNormal, wheelForward).normalized;
        wheelForward = Vector3.Cross(wheelRight, contactNormal).normalized;

        Vector3 contactVelocity = _rigidbody.GetPointVelocity(contactPoint);
        Vector3 lateralVel = Vector3.ProjectOnPlane(contactVelocity, wheelForward);
        lateralVel = Vector3.ProjectOnPlane(lateralVel, contactNormal);
        Vector3 longitudinalVel = Vector3.Project(contactVelocity, wheelForward);

        float wheelLinearSpeed = wheelAngularSpeed * wheelRadius;
        float slipRatio = tireModel.CalculateSlipRatio(longitudinalVel.magnitude, wheelLinearSpeed);
        float slipAngle = tireModel.CalculateSlipAngle(lateralVel, wheelForward);
        lastSlipRatio = slipRatio;
        lastSlipAngle = slipAngle;

        tireModel.SolveForces(normalForce, slipRatio, slipAngle, surface, Time.fixedDeltaTime, out float fx, out float fy);
        lastFx = fx;
        lastFy = fy;

        Vector3 forceLong = wheelForward * fx;
        Vector3 forceLat = wheelRight * fy;
        _rigidbody.AddForceAtPosition(forceLong + forceLat, contactPoint, ForceMode.Force);

        float driveAngularAccel = torque / wheelInertia;
        float roadAngularAccel = -fx * wheelRadius / wheelInertia;
        wheelAngularSpeed += (driveAngularAccel + roadAngularAccel) * _substepDelta;
    }

    private void ApplyAngularDynamics(float driveTorque, float resistingTorque)
    {
        float angularAccel = (driveTorque - resistingTorque) / wheelInertia;
        wheelAngularSpeed += angularAccel * _substepDelta;
    }
}
