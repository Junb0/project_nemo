using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class SaveIsFirstBless : StageBlessing//안전 제일
{
    public SaveIsFirstBless(int id) : base(id){}
    protected override void BlessingEffect()
    {
        StageBinder.namoDeckCreate.OnNamoDeckAllCreate.Subscribe(_ =>
        {
            foreach(var namo in StageBinder.namoDeckCreate.CreatedNamoList)
            {
                namo.AddState(new SaveIsFirstBlessBuf(namo, 999999));
            }
        });
    }
}
