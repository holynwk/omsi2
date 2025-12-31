using UnityEngine;

public class DifferentialModel
{
    private readonly DifferentialSettings _settings;

    public DifferentialModel(DifferentialSettings settings)
    {
        _settings = settings;
    }

    public void DistributeTorque(float inputTorque, float leftOmega, float rightOmega, out float leftTorque, out float rightTorque)
    {
        float omegaDiff = Mathf.Abs(leftOmega - rightOmega) + 0.01f;
        float biasTorque = Mathf.Clamp(omegaDiff * _settings.biasRatio, -_settings.preloadTorque, _settings.preloadTorque);
        leftTorque = inputTorque * 0.5f + biasTorque;
        rightTorque = inputTorque * 0.5f - biasTorque;
    }
}
