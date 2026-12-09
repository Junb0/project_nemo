using UnityEngine;
using UniRx;

public interface ILauncherLoader
{
    public float Progress { get; }
    public bool IsDone { get; }
    public Subject<Unit> OnComplete { get; }
}
