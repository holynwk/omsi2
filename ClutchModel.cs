using UnityEngine;

public class ClutchModel
{
    private readonly ClutchSettings _settings;
    private float _engagement;

    public ClutchModel(ClutchSettings settings)
    {
        _settings = settings;
    }

    public float Update(float desiredEngagement, float engineOmega, float drivelineOmega, float dt, out float transmittedTorque)
    {
        _engagement = Mathf.MoveTowards(_engagement, desiredEngagement, dt * _settings.engagementRate);
        float slip = engineOmega - drivelineOmega;
        transmittedTorque = Mathf.Clamp(slip * _settings.maxTorque * _engagement, -_settings.maxTorque, _settings.maxTorque);
        return transmittedTorque;
    }
}
