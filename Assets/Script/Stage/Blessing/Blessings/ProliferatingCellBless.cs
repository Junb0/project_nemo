using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class ProliferatingCellBless : StageBlessing//증식 세포
{
    public ProliferatingCellBless(int id) : base(id) { }
    protected override void BlessingEffect()
    {
        StageBinder.stageBlessingController.SetAbsoluteBlessing(id);

            NemoStageStatGetter.AddStat(StatType.Damage, 60f);
            NemoStageStatGetter.AddStat(StatType.Hp, 60f);
    }
}
