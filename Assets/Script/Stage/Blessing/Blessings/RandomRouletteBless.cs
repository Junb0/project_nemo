using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class RandomRouletteBless : StageBlessing//랜덤 룰렛
{
    public RandomRouletteBless(int id) : base(id){}
    protected override void BlessingEffect()
    {
        StageBinder.stageBlessingController.RandomUseBlessing(BlessingRarity.Legendary);
    }
}
