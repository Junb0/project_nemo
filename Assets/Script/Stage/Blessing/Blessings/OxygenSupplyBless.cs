using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class OxygenSupplyBless : StageBlessing//산소 배급
{
    public OxygenSupplyBless(int id) : base(id){}
    protected override void BlessingEffect()
    {
        for(int i=0;i<NemoStageStatGetter.GetNemoCount();i++)
        {
            NemoOtherStat.AddStat(i,NamoStat.StatType.k_Fire,2);
        }
    }
}
