using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class PowerBaptismBless : StageBlessing // 힘의 세례
{
    public PowerBaptismBless(int id) : base(id) { }
    protected override void BlessingEffect()
    {
        NemoStageStatGetter.AddStat(StatType.Damage, 150f);
    }
}
