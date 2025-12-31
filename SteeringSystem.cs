using UnityEngine;

public class SteeringSystem
{
    private readonly SteeringSettings _settings;
    public SteeringSystem(SteeringSettings settings) => _settings = settings;

    public float GetWheelAngle(float speed, float steerInput)
    {
        float steerScale = _settings.steerVsSpeed.Evaluate(speed);
        return _settings.maxSteerAngle * steerScale * Mathf.Clamp(steerInput, -1f, 1f);
    }

    public void ComputeAckermann(float steerAngle, float track, float wheelbase, out float left, out float right)
    {
        if (Mathf.Abs(steerAngle) < 0.01f)
        {
            left = right = steerAngle;
            return;
        }
        float turnRadius = wheelbase / Mathf.Tan(steerAngle * Mathf.Deg2Rad);
        float leftRadius = turnRadius - (track * 0.5f * Mathf.Sign(steerAngle));
        float rightRadius = turnRadius + (track * 0.5f * Mathf.Sign(steerAngle));
        left = Mathf.Rad2Deg * Mathf.Atan(wheelbase / Mathf.Max(0.1f, leftRadius)) * _settings.ackermannGain;
        right = Mathf.Rad2Deg * Mathf.Atan(wheelbase / Mathf.Max(0.1f, rightRadius)) * _settings.ackermannGain;
    }
}
