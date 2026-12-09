using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class SpeedRunBless : StageBlessing//스피드런
{
    public SpeedRunBless(int id) : base(id){}
    protected override void BlessingEffect()
    {
        StageBinder.namoDeckCreate.OnNamoDeckAllCreate.Subscribe(_ =>
        {
            foreach(var namo in StageBinder.namoDeckCreate.CreatedNamoList)
            {
                namo.AddState(new SpeedRunBuf(namo, 8,0.5f));
                namo.AddState(new SpeedRun2Buf(namo, 8,0.5f));

            }
        });
    }
}
