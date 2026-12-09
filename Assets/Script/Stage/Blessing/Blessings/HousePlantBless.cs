using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class HousePlantBless : StageBlessing//온실속 화초
{
    public HousePlantBless(int id) : base(id){}
    protected override void BlessingEffect()
    {
        for(int i=0;i<NemoStageStatGetter.GetNemoCount();i++)
        {
            NemoOtherStat.AddStat(i,NamoStat.StatType.k_Shield,1);
        }
    }
}
