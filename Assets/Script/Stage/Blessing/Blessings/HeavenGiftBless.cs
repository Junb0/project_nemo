using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class HeavenGiftBless : StageBlessing//천국의 선물
{
    public HeavenGiftBless(int id) : base(id){}
    protected override void BlessingEffect()
    {
        NemoStageStatGetter.AddStat(StatType.Hp,50f);
        NemoStageStatGetter.AddStat(StatType.Damage,50f);
    }
}
