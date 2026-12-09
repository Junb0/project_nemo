using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class GiftBoxBless : StageBlessing//선물상자
{
    public GiftBoxBless(int id) : base(id){}
    protected override void BlessingEffect()
    {
        NemoStageStatGetter.AddStat(StatType.Damage,50f);
    }
}
