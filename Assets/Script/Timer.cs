using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;



public class TimeAction
{
    public float time;
    public UnityAction action;
    private bool isCancelled = false;
    public TimeAction(float time, UnityAction action)
    {
        this.time = time;
        this.action = action;
    }
public void Cancel()
    {
        isCancelled = true;
    }

    public bool IsCancelled => isCancelled;
}

public class Timer : MonoBehaviour
{
    private static readonly List<TimeAction> list = new();
    private static readonly List<TimeAction> toAdd = new();
    private static readonly List<TimeAction> toRemove = new();
    public static TimeAction AddTimer(float time, UnityAction action)
    {
        var timeAction = new TimeAction(time, action);
        toAdd.Add(timeAction);
        return timeAction;
    }
    private void Update()
    {
        // Add new timers safely
        if (toAdd.Count > 0)
        {
            list.AddRange(toAdd);
            toAdd.Clear();
        }

        foreach (var action in list)
        {
            if (action.IsCancelled)
            {
                toRemove.Add(action);
                continue;
            }

            action.time -= Time.deltaTime;
            if (action.time <= 0f)
            {
                try
                {
                    action.action?.Invoke();
                }
                catch (System.Exception e)
                {
                    Debug.LogError($"Timer callback threw an exception: {e}");
                }
                toRemove.Add(action);
            }
        }

        if (toRemove.Count > 0)
        {
            foreach (var item in toRemove)
                list.Remove(item);
            toRemove.Clear();
        }
    }

    public static void StopAll()
    {
        list.Clear();
        toAdd.Clear();
        toRemove.Clear();
    }
}
