using UnityEngine;

public class TorqueConverterModel
{
    private readonly TorqueConverterSettings _settings;
    private bool _locked;

    public TorqueConverterModel(TorqueConverterSettings settings)
    {
        _settings = settings;
    }

    public float Update(float engineOmega, float turbineOmega, float engineTorque, float dt, out float turbineTorque)
    {
        float ratio = Mathf.Clamp(turbineOmega / Mathf.Max(1f, engineOmega), 0f, 1.5f);
        float torqueRatio = _settings.torqueRatio.Evaluate(ratio);
        float capacity = _settings.capacityFactor.Evaluate(ratio);

        if (!_locked && ratio > _settings.lockUpThreshold)
        {
            _locked = true;
        }
        else if (_locked && ratio < _settings.lockUpThreshold - _settings.lockUpHysteresis)
        {
            _locked = false;
        }

        if (_locked)
        {
            turbineTorque = engineTorque;
            return engineTorque;
        }

        turbineTorque = engineTorque * torqueRatio;
        float slipTorque = capacity * (engineOmega - turbineOmega);
        turbineTorque = Mathf.Max(0f, turbineTorque - slipTorque);
        return turbineTorque;
    }
}
