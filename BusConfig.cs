using UnityEngine;

[CreateAssetMenu(menuName = "Bus/BusConfig", fileName = "BusConfig")]
public class BusConfig : ScriptableObject
{
    [Header("Mass & Geometry")]
    public float curbMassKg = 12500f;
    public float maxPassengerMassKg = 4500f;
    public Vector3 centerOfMassOffset = new Vector3(0f, -0.6f, 0.2f);
    public float wheelbaseMeters = 6.0f;
    public float frontTrackMeters = 2.05f;
    public float rearTrackMeters = 2.05f;
    public float wheelRadiusMeters = 0.5f;

    [Header("Wheels & Axles")]
    public bool hasTagLiftAxle = false;
    public bool tagAxleDriven = false;
    public float tagAxleOffsetMeters = -2.0f;

    [Header("Suspension")]
    public SuspensionSettings frontSuspension;
    public SuspensionSettings rearSuspension;
    public float antiRollFront = 45000f;
    public float antiRollRear = 55000f;

    [Header("Tires")]
    public TireSettings tire;
    public SurfaceProfile dryAsphalt;
    public SurfaceProfile wetAsphalt;

    [Header("Engine")]
    public AnimationCurve torqueCurve;
    public float maxRpm = 2200f;
    public float idleRpm = 650f;
    public float engineInertia = 1.1f;
    public float frictionTorque = 80f;
    public float engineBrakingTorque = 400f;
    public float throttleResponse = 6f;
    public float limiterSoftZone = 80f;
    public float limiterHardCutRpm = 2300f;

    [Header("Turbo")]
    public bool enableTurbo = false;
    public float turboSpoolRate = 2.5f;
    public float turboDecayRate = 1.2f;
    public float turboMaxBoost = 0.35f;

    [Header("Drivetrain")]
    public bool useTorqueConverter = true;
    public TorqueConverterSettings torqueConverter;
    public ClutchSettings clutch;
    public GearboxSettings gearbox;
    public DifferentialSettings differential;
    public float drivelineInertia = 0.5f;
    public float wheelInertia = 1.4f;
    public float drivelineEfficiencyDrive = 0.9f;
    public float drivelineEfficiencyCoast = 0.85f;

    [Header("Brakes")]
    public BrakeSettings brakes;
    public ABSSettings abs;
    public RetarderSettings retarder;

    [Header("TCS")]
    public TCSSettings tcs;

    [Header("Steering")]
    public SteeringSettings steering;

    [Header("Aero & Rolling")]
    public float airDensity = 1.225f;
    public float dragArea = 7.8f; // CdA
    public float rollingResistance = 0.009f;

    [Header("Telemetry")]
    public bool enableCsvLogging = false;
    public string csvFileName = "bus_telemetry.csv";
}

[System.Serializable]
public class SuspensionSettings
{
    public float springRate = 180000f;
    public float damperRate = 24000f;
    public float travel = 0.25f;
    public float bumpStopRate = 500000f;
}

[System.Serializable]
public class TireSettings
{
    public float referenceLoad = 3500f;
    public float relaxationLength = 0.5f;
    public float longitudinalStiffness = 13f;
    public float lateralStiffness = 15f;
}

[System.Serializable]
public class TorqueConverterSettings
{
    public AnimationCurve torqueRatio = AnimationCurve.Linear(0f, 2.0f, 1f, 1.0f);
    public AnimationCurve capacityFactor = AnimationCurve.Linear(0f, 8f, 1f, 1.5f);
    public float lockUpThreshold = 0.92f;
    public float lockUpHysteresis = 0.03f;
}

[System.Serializable]
public class ClutchSettings
{
    public float maxTorque = 2000f;
    public float engagementRate = 2.5f;
}

[System.Serializable]
public class GearboxSettings
{
    public float[] gearRatios = new float[] { 3.5f, 2.1f, 1.4f, 1.0f, 0.74f, 0.64f };
    public float finalDrive = 5.4f;
    public float shiftTime = 0.45f;
    public float upshiftRpm = 1900f;
    public float downshiftRpm = 1100f;
}

[System.Serializable]
public class DifferentialSettings
{
    public float biasRatio = 2.5f;
    public float preloadTorque = 150f;
}

[System.Serializable]
public class BrakeSettings
{
    public float frontBias = 0.6f;
    public float maxBrakeTorque = 18000f;
}

[System.Serializable]
public class ABSSettings
{
    public bool enabled = true;
    public float slipThreshold = -0.18f;
    public float releaseRate = 8000f;
    public float applyRate = 7000f;
}

[System.Serializable]
public class RetarderSettings
{
    public bool enabled = true;
    public AnimationCurve retarderTorqueVsSpeed = AnimationCurve.Linear(0f, 0f, 25f, 2500f);
}

[System.Serializable]
public class TCSSettings
{
    public bool enabled = true;
    public float slipThreshold = 0.14f;
    public float engineCutGain = 0.4f;
}

[System.Serializable]
public class SteeringSettings
{
    public AnimationCurve steerVsSpeed = AnimationCurve.Linear(0f, 1f, 30f, 0.32f);
    public float maxSteerAngle = 38f;
    public float ackermannGain = 1.1f;
}
