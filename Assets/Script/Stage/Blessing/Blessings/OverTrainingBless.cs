using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class OverTrainingBless : StageBlessing//오버 트레이닝
{
    public OverTrainingBless(int id) : base(id) { }
    protected override void BlessingEffect()
    {
        NamoStat.StatType[] statTypes = new NamoStat.StatType[] { NamoStat.StatType.k_Poison, NamoStat.StatType.k_Fire, NamoStat.StatType.k_Electric, NamoStat.StatType.k_Shield, NamoStat.StatType.k_Grow };
        NemoOtherStat.OnChangeOtherStatAll.Subscribe(statType =>
        {
            for(int i=0;i<NemoStageStatGetter.GetNemoCount();i++)
            {
                int count = 0;
                foreach(var type in statTypes)
                {
                    if(NemoOtherStat.GetStat(i,type) > 0)
                    {
                        count+= (int)NemoOtherStat.GetStat(i,type);
                    }
                }
                if(count>=10)
                {
                    NemoStageStatGetter.SetArtifactMax(i,1,"OverTraining");
                }
            }
        }).AddTo(StageBinder.normalStageSystem);
    }
}
