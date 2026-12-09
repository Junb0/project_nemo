
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;

public class StageRewardSystem : StageBaseEventSystem
{
    public override void StartWave(Wave wave, int waveIndex)
    {
        base.StartWave(wave, waveIndex);

        StageRewardEvent eventWave = (wave as RewardWave).GetChanceEvent() as StageRewardEvent;
        eventWave.onEndActSubject.Take(1).Subscribe(_ =>
        {
            onEndActSubject.OnNext(_);
        });

        OnStartWaveSubject.OnNext(eventWave);
    }
}