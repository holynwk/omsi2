using UnityEngine;

public class BrakeSystem
{
    private readonly BrakeSettings _settings;
    private readonly ABSSettings _absSettings;
    private readonly RetarderSettings _retarderSettings;

    public BrakeSystem(BrakeSettings brakeSettings, ABSSettings absSettings, RetarderSettings retarderSettings)
    {
        _settings = brakeSettings;
        _absSettings = absSettings;
        _retarderSettings = retarderSettings;
    }

    public float ComputeWheelBrakeTorque(float pedal, float normalLoad, bool isFront, float slipRatio, float dt)
    {
        float bias = isFront ? _settings.frontBias : 1f - _settings.frontBias;
        float torque = pedal * _settings.maxBrakeTorque * bias;

        if (_absSettings.enabled && slipRatio < _absSettings.slipThreshold)
        {
            float factor = Mathf.InverseLerp(_absSettings.slipThreshold, -1f, slipRatio);
            torque = Mathf.Max(0f, torque * factor);
        }

        return Mathf.Clamp(torque, 0f, normalLoad * 2f);
    }

    public float ComputeRetarderTorque(float speed)
    {
        if (!_retarderSettings.enabled) return 0f;
        return _retarderSettings.retarderTorqueVsSpeed.Evaluate(speed);
    }
}
