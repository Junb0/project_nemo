using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class TraitUpgradeBless : StageBlessing//속성 강화
{
    public TraitUpgradeBless(int id) : base(id){}
    protected override void BlessingEffect()
    {
        foreach(var trait in StageBinder.stageTraitController.TraitList)
        {
            trait.Value.SetDamageMultiplier(1.2f);
        }   
    }
}
