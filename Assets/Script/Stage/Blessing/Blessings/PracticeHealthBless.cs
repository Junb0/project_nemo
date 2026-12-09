using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class PracticeHealthBless : StageBlessing//근력 훈련련
{
    public PracticeHealthBless(int id) : base(id){}
    protected override void BlessingEffect()
    {
        NemoStageStatGetter.AddStat(StatType.Damage,200f);
        NemoStageStatGetter.AddStat(StatType.Hp,200f);
    
    }
}
