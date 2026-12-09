using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class HpBaptismBless : StageBlessing // 체력의 세례
{
    public HpBaptismBless(int id) : base(id) { }
    protected override void BlessingEffect()
    {
        NemoStageStatGetter.AddStat(StatType.Hp, 150f);
    }
}
