using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class OrbitalSupplyLineBless : StageBlessing//궤도 보급선
{
    public OrbitalSupplyLineBless(int id) : base(id){}
    protected override void BlessingEffect()
    {
        StageBinder.stageActSystem.onEndEventSubject.Subscribe(_ =>
        {
            NemoStageStatGetter.AddStat(StatType.Damage,30f);
            NemoStageStatGetter.AddStat(StatType.Hp,30f);
        });
    }
}
