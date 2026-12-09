using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class ThisIsButtonBless : StageBlessing//대가를 치르는 버튼
{
    public ThisIsButtonBless(int id) : base(id){}
    protected override void BlessingEffect()
    {
        

        NemoStageStatGetter.AddStat(StatType.Damage,500f);
        NemoStageStatGetter.AddStat(StatType.Hp,500f);
        StageBinder.stageTraitController.canUp = false;
    }
}
