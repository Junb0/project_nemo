using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class GoodSmellBless : StageBlessing//기분좋은향기
{
    public GoodSmellBless(int id) : base(id){}
    protected override void BlessingEffect()
    {
        NemoStageStatGetter.AddStat(StatType.Hp,50f);
    }
}
