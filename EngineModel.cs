using UnityEngine;

public class EngineModel
{
    private readonly BusConfig _config;
    private float _omega;
    private float _throttleFiltered;
    private float _turbo;

    public float Rpm => Mathf.Max(1f, _omega * Mathf.Rad2Deg / 6f);
    public float Omega => _omega;

    public EngineModel(BusConfig config)
    {
        _config = config;
        _omega = _config.idleRpm * Mathf.Deg2Rad * 6f;
    }

    public void SetOmega(float omega) => _omega = Mathf.Max(0f, omega);

    public float Update(float throttleInput, float loadTorque, float dt)
    {
        float targetThrottle = Mathf.Clamp01(throttleInput);
        _throttleFiltered = Mathf.MoveTowards(_throttleFiltered, targetThrottle, dt * _config.throttleResponse);

        float rpm = Rpm;
        float limiterSoft = Mathf.InverseLerp(_config.maxRpm - _config.limiterSoftZone, _config.maxRpm, rpm);
        float limiterScale = Mathf.Clamp01(1f - limiterSoft);
        if (rpm > _config.limiterHardCutRpm)
        {
            limiterScale = 0f;
        }

        float throttleEffective = _throttleFiltered * limiterScale;
        float torqueCurve = _config.torqueCurve.Evaluate(rpm);
        float turboGain = 1f + (_config.enableTurbo ? _turbo * _config.turboMaxBoost : 0f);
        float engineTorque = torqueCurve * throttleEffective * turboGain;

        if (_config.enableTurbo)
        {
            float targetBoost = throttleEffective;
            _turbo = Mathf.MoveTowards(_turbo, targetBoost, dt * (_turbo < targetBoost ? _config.turboSpoolRate : _config.turboDecayRate));
        }

        if (throttleEffective < 0.05f)
        {
            engineTorque -= _config.engineBrakingTorque * (1f - throttleEffective);
        }

        engineTorque -= _config.frictionTorque;

        float angularAccel = (engineTorque - loadTorque) / Mathf.Max(0.001f, _config.engineInertia);
        _omega = Mathf.Max(0f, _omega + angularAccel * dt);
        return engineTorque;
    }
}
