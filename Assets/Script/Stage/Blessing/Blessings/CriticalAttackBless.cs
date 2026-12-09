using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class CriticalAttackBless : StageBlessing//치명적 일격
{
    public CriticalAttackBless(int id) : base(id){}
    protected override void BlessingEffect()
    {
        StageBinder.namoDeckCreate.OnNamoDeckAllCreate.Subscribe(_ =>
        {
            foreach(var namo in StageBinder.namoDeckCreate.DeckNamoList)
            {
                namo.AddCritical(10);
            }
        }).AddTo(StageBinder.normalStageSystem);
    }
}
