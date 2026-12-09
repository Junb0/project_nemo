using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class ChoosePersonBless : StageBlessing//선택받은 자
{
    public ChoosePersonBless(int id) : base(id){}
    protected override void BlessingEffect()
    {
        foreach(var i in StageBinder.normalStageSystem.GetTraitList())
        {
            if(StageBinder.stageTraitController.GetLevel(i) > 0)
            StageBinder.stageTraitController.LevelUp(i);
        }
    }
}
