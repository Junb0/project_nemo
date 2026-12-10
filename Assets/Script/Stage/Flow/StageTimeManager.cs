using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
public enum TimeStopReason
{
    None,
    Pause,   // 유저 일시정지
    Quiz,    // 퀴즈 강제정지
}
public class StageTimeManager
{
    public StageTimeManager()
    {
        Init();
    }
    public static float speed = 1f;

    private HashSet<TimeStopReason> stopReasons = new();

    public void SetSpeed(float newSpeed)
    {
        bool changed = speed != newSpeed;
        speed = newSpeed;
        if (changed) SteamMetrics.Speed(newSpeed);
        ApplyTimeScale();
    }

    public void Stop(TimeStopReason reason)
    {
        if (stopReasons.Add(reason) && reason == TimeStopReason.Pause) SteamMetrics.Pause();
        ApplyTimeScale();
    }

    public void Init()
    {
        stopReasons.Clear();
        ApplyTimeScale();
    }
    public void Resume(TimeStopReason reason)
    {
        stopReasons.Remove(reason);
        ApplyTimeScale();
    }
    public float GetSpeed()
    {
        return stopReasons.Count > 0 ? 0f : speed;
    }
    private void ApplyTimeScale()
    {
        Debug.Log($"[StageTimeManager] ApplyTimeScale: {(stopReasons.Count > 0 ? 0f : speed)}");
        Time.timeScale = stopReasons.Count > 0 ? 0f : speed;
    }

    public bool IsStoppedBy(TimeStopReason reason)
    {
        return stopReasons.Contains(reason);
    }

    public bool IsTimeStopped()
    {
        return stopReasons.Count > 0;
    }
}