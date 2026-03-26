using UnityEngine;

public static class TimeManager
{
    private static float _realTimeScale = 1;
    private static float _mutiplier = 1;

    public static void SetTimeScale(float value)
    {
        _realTimeScale = value;

        UpdateTimeScale();
    }

    public static void SetTimeScaleMultiplierForDebugging(float value)
    {
        _mutiplier = value;

        UpdateTimeScale();
    }

    public static void Reset()
    {
        _realTimeScale = 1;
        _mutiplier = 1;

        UpdateTimeScale();
    }

    private static void UpdateTimeScale()
    {
        Time.timeScale = _realTimeScale * _mutiplier;
    }
}