using System;
using System.Collections.Generic;
using UniRx;


#if UNITY_EDITOR
using UnityEditor;
#endif

public static class EventBroadcaster
{
    private static Dictionary<Type, object> _subjectGroups = new Dictionary<Type, object>();
    
#if UNITY_EDITOR
    [InitializeOnEnterPlayMode]
    private static void InitializeOnEnterPlayMode()
    {
        _subjectGroups.Clear();
    }
#endif

    public static Subject<T> GetSubject<T>() where T : struct
    {
        var type = typeof(T);
        if (_subjectGroups.ContainsKey(type) == false)
        {
            _subjectGroups.Add(type, new Subject<T>());
        }
        return (Subject<T>)_subjectGroups[type];
    }

    public static void Broadcast<T>(T e) where T : struct
    {
        if (_subjectGroups.TryGetValue(typeof(T), out var handlerGroup))
        {
            ((Subject<T>)handlerGroup).OnNext(e);
        }
    }
}