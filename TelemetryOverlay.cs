using UnityEngine;
using UnityEngine.UI;

public class TelemetryOverlay : MonoBehaviour
{
    public Text label;
    public Rigidbody targetRb;
    private BusController _controller;

    private void Awake()
    {
        _controller = GetComponent<BusController>();
    }

    private void Update()
    {
        if (label == null || _controller == null) return;
        float speedKph = targetRb != null ? targetRb.velocity.magnitude * 3.6f : 0f;
        label.text =
            $"Speed: {speedKph:0.0} kph\n" +
            $"Gear: {_controller.GearIndex + 1}\n" +
            $"Engine RPM: {_controller.EngineRpm:0}\n" +
            $"Throttle: {_controller.Throttle:0.00}\n" +
            $"Brake: {_controller.Brake:0.00}\n" +
            $"Steer: {_controller.Steer:0.00}\n" +
            $"Fx/Fy: {_controller.LastFx:0.0}/{_controller.LastFy:0.0}\n" +
            $"Slip κ/α: {_controller.LastSlipRatio:0.00}/{_controller.LastSlipAngle:0.00}";
    }
}
