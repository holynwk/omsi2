using UnityEngine;

public class TractionControl
{
    private readonly TCSSettings _settings;
    public TractionControl(TCSSettings settings) { _settings = settings; }

    public float ModifyEngineTorque(float slipRatio, float engineTorque)
    {
        if (!_settings.enabled) return engineTorque;
        if (slipRatio <= _settings.slipThreshold) return engineTorque;
        float cut = Mathf.Clamp01((slipRatio - _settings.slipThreshold) * _settings.engineCutGain);
        return engineTorque * (1f - cut);
    }
}
