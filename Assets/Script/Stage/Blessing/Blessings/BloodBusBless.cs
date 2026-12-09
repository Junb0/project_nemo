using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class BloodBusBless : StageBlessing//수혈버스 대기중중
{
    public BloodBusBless(int id) : base(id){}
    protected override void BlessingEffect()
    {
        StageBinder.namoDeckCreate.OnNamoDeckAllCreate.Subscribe(_ =>
        {
            foreach(var namo in StageBinder.namoDeckCreate.CreatedNamoList)
            {
                namo.AddState(new BloodBusBuf(namo, 999999));
            }
        });
    }
}
