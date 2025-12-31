using UnityEngine;

public class GearboxModel
{
    private readonly GearboxSettings _settings;
    private int _gearIndex;
    private float _shiftTimer;

    public int CurrentGear => _gearIndex;
    public bool IsShifting => _shiftTimer > 0f;

    public GearboxModel(GearboxSettings settings)
    {
        _settings = settings;
        _gearIndex = 0;
    }

    public float GetRatio()
    {
        if (_gearIndex < 0 || _gearIndex >= _settings.gearRatios.Length) return 1f;
        return _settings.gearRatios[_gearIndex];
    }

    public void UpdateAuto(float throttle, float rpm, float dt)
    {
        if (_shiftTimer > 0f)
        {
            _shiftTimer -= dt;
            return;
        }

        if (rpm > _settings.upshiftRpm && _gearIndex < _settings.gearRatios.Length - 1)
        {
            _gearIndex++;
            _shiftTimer = _settings.shiftTime;
        }
        else if (rpm < _settings.downshiftRpm && _gearIndex > 0)
        {
            _gearIndex--;
            _shiftTimer = _settings.shiftTime;
        }
    }
}
