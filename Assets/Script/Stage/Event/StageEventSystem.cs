using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;

public abstract class StageBaseEventSystem : MonoBehaviour, IWaveSystem
{
    public Wave wave;
    public int waveIndex;
    public Subject<int> onEndActSubject = new Subject<int>();
    public Subject<StageEvent> OnStartWaveSubject = new Subject<StageEvent>();

    public virtual void StartWave(Wave wave, int waveIndex)
    {
        this.wave = wave;
        this.waveIndex = waveIndex;
    }
    public Subject<int> OnEndActSubject
    {
        get
        {
            return onEndActSubject;
        }
    }
}
public class StageEventSystem : StageBaseEventSystem
{
    public override void StartWave(Wave wave, int waveIndex)
    {
        base.StartWave(wave, waveIndex);

        StageNormalEvent eventWave = (wave as EventWave).GetChanceEvent() as StageNormalEvent;
        OnStartWaveSubject.OnNext(eventWave);
    }
}
