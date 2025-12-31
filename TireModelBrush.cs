using UnityEngine;

public class TireModelBrush
{
    private readonly TireSettings _settings;
    private float _kappaFiltered;
    private float _alphaFiltered;

    public TireModelBrush(TireSettings settings)
    {
        _settings = settings;
    }

    public float CalculateSlipRatio(float contactSpeed, float wheelSpeed)
    {
        float v = Mathf.Max(0.1f, contactSpeed);
        float kappa = (wheelSpeed - v) / v;
        kappa = Mathf.Clamp(kappa, -2f, 2f);
        return kappa;
    }

    public float CalculateSlipAngle(Vector3 lateralVelocity, Vector3 forward)
    {
        float lat = Vector3.Dot(lateralVelocity, Vector3.Cross(Vector3.up, forward));
        float forwardSpeed = Mathf.Max(0.5f, lateralVelocity.magnitude + Mathf.Abs(Vector3.Dot(forward, lateralVelocity)));
        float angle = Mathf.Clamp(Mathf.Atan2(lat, forwardSpeed), -Mathf.PI / 2f, Mathf.PI / 2f);
        return angle;
    }

    public void SolveForces(float fz, float slipRatio, float slipAngle, SurfaceProfile surface, float dt, out float fx, out float fy)
    {
        float mu = surface.mu0 * (1f - surface.loadSensitivity * Mathf.Max(0f, fz - surface.referenceLoad));
        mu = Mathf.Clamp(mu, 0.2f, surface.mu0 + 0.2f);

        float kx = _settings.longitudinalStiffness * surface.longitudinalStiffness * fz * 0.0015f;
        float ky = _settings.lateralStiffness * surface.lateralStiffness * fz * 0.0015f;

        float relax = Mathf.Max(0.01f, _settings.relaxationLength * surface.relaxationScale);
        _kappaFiltered += (slipRatio - _kappaFiltered) * Mathf.Clamp01(dt * Mathf.Max(1f, Mathf.Abs(slipRatio) / relax));
        _alphaFiltered += (slipAngle - _alphaFiltered) * Mathf.Clamp01(dt * Mathf.Max(1f, Mathf.Abs(slipAngle) / relax));

        float fxPeak = mu * fz;
        float fyPeak = mu * fz;

        float fxLinear = kx * _kappaFiltered;
        float fyLinear = -ky * _alphaFiltered;

        fx = Mathf.Clamp(fxLinear, -fxPeak, fxPeak);
        fy = Mathf.Clamp(fyLinear, -fyPeak, fyPeak);

        float combined = Mathf.Sqrt(Mathf.Pow(fx / Mathf.Max(1f, fxPeak), 2f) + Mathf.Pow(fy / Mathf.Max(1f, fyPeak), 2f));
        if (combined > 1f)
        {
            fx /= combined;
            fy /= combined;
            fx *= fxPeak;
            fy *= fyPeak;
        }
    }

    public void ResetRelaxation()
    {
        _kappaFiltered = 0f;
        _alphaFiltered = 0f;
    }
}
