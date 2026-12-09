using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class blessingPosionBless : StageBlessing // 축복 중독
{
    public blessingPosionBless(int id) : base(id) { }
    protected override void BlessingEffect()
    {
        NemoStageStatGetter.AddStat(StatType.Damage, 30f*StageBinder.stageBlessingController.SelectBlendingList.Count);
        NemoStageStatGetter.AddStat(StatType.Hp, 30f*StageBinder.stageBlessingController.SelectBlendingList.Count);
    
        StageBinder.stageBlessingController.OnUseBlessing.Subscribe(_ =>
        {
            NemoStageStatGetter.AddStat(StatType.Damage, 30f);
            NemoStageStatGetter.AddStat(StatType.Hp, 30f);
            
        });
    }
}
