using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class HappyPartyBless : StageBlessing//즐거운 연회회
{
    int count = 0;
    List<NamoStat.StatType> statTypes = new List<NamoStat.StatType> { NamoStat.StatType.k_Poison, NamoStat.StatType.k_Fire, NamoStat.StatType.k_Electric, NamoStat.StatType.k_Shield, NamoStat.StatType.k_Grow };
    public HappyPartyBless(int id) : base(id){}
    protected override void BlessingEffect()
    {
        count = 0;
        NemoOtherStat.OnChangeOtherStatAll.Subscribe(statType =>
        {
            if(statTypes.Contains(statType))
            {
                UpdateValue();
            }
        }).AddTo(StageBinder.normalStageSystem);
        UpdateValue();
    }
    public void UpdateValue()
    {
        int temp = 0;
        foreach(var type in statTypes)
        {
            if(NemoOtherStat.GetStatAll(type) > 0)
            {
                temp += (int)NemoOtherStat.GetStatAll(type);
            }
        }
        if(temp > count)
        {
            int dist = temp - count;
            count = temp;
            NemoStageStatGetter.AddStat(StatType.Damage,10f * dist);
            NemoStageStatGetter.AddStat(StatType.Hp,10f * dist);
        }
    }
}
