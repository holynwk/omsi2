using UnityEngine;

public class AeroRollingResistance
{
    private readonly BusConfig _config;
    private readonly Rigidbody _rb;

    public AeroRollingResistance(BusConfig config, Rigidbody rb)
    {
        _config = config;
        _rb = rb;
    }

    public void Apply()
    {
        Vector3 velocity = _rb.velocity;
        float speed = velocity.magnitude;
        Vector3 drag = -velocity.normalized * 0.5f * _config.airDensity * _config.dragArea * speed * speed;
        Vector3 rolling = -velocity.normalized * _config.rollingResistance * (_rb.mass * Physics.gravity.magnitude);
        _rb.AddForce(drag + rolling, ForceMode.Force);
    }
}
