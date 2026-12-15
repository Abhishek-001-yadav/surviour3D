using System;
using UnityEngine;

[Flags]
public enum TimePauseReason
{
    None = 0,
    LevelUp = 1 << 0,
    GameOver = 1 << 1,
    Pause = 1 << 2
}

/// <summary>
/// Coordinates Time.timeScale across systems (LevelUp, GameOver, Pause)
/// so independent systems do not overwrite each other's pause state.
/// </summary>
public static class GameTimeManager
{
    private static TimePauseReason activePauseReasons;
    private static float baseTimeScale = 1f;

    public static bool IsPaused => activePauseReasons != TimePauseReason.None;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStaticState()
    {
        activePauseReasons = TimePauseReason.None;
        baseTimeScale = 1f;
    }

    public static bool IsPausedBy(TimePauseReason reason)
    {
        return (activePauseReasons & reason) != 0;
    }

    public static void SetPaused(TimePauseReason reason, bool paused)
    {
        if (reason == TimePauseReason.None)
            return;

        if (paused)
        {
            activePauseReasons |= reason;
        }
        else
        {
            activePauseReasons &= ~reason;
        }

        ApplyTimeScale();
    }

    public static void SetBaseTimeScale(float timeScale)
    {
        baseTimeScale = Mathf.Max(0f, timeScale);
        ApplyTimeScale();
    }

    public static void ResetAll()
    {
        activePauseReasons = TimePauseReason.None;
        baseTimeScale = 1f;
        ApplyTimeScale();
    }

    private static void ApplyTimeScale()
    {
        Time.timeScale = activePauseReasons != TimePauseReason.None
            ? 0f
            : baseTimeScale;
    }
}
