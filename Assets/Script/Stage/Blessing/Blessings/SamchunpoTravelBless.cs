using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class SamchunpoTravelBless : StageBlessing//삼천포 여행
{
    public SamchunpoTravelBless(int id) : base(id){}
    protected override void BlessingEffect()
    {
        
        StageBinder.normalStageSystem.OnStartWaveFrontSubject.Subscribe(_ =>
        {
            NemoStageStatGetter.AddStat(StatType.Hp,2f);
            NemoStageStatGetter.AddStat(StatType.Damage,2f);

        });
    }
}
