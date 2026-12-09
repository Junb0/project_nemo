using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class TraitExplainBless : StageBlessing//속성 강의
{
    public TraitExplainBless(int id) : base(id){}
    protected override void BlessingEffect()
    {
        StageBinder.stageTraitController.RandomLevelUp();
    }
}
