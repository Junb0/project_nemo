using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class SageStoneBless : StageBlessing//현자의 돌
{
    public SageStoneBless(int id) : base(id){}
    protected override void BlessingEffect()
    {
        StageSpecialStat.enchantPercent+=15f;
    }
}
