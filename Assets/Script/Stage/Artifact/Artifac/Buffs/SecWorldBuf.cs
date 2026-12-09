using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class SecWorldBuf : BufBase
{
    float count;
    BuffData buffData;
    public SecWorldBuf(Namo namo, float time, BuffData buffData) : base(namo, time)
    {
        this.buffData = buffData;
    }
    public override void Init()
    {

        int idx = buffData.pos;
        NamoStat.StatType[] statTypes = new NamoStat.StatType[] { NamoStat.StatType.k_Poison, NamoStat.StatType.k_Fire, NamoStat.StatType.k_Electric, NamoStat.StatType.k_Shield};
                int count = 0;
        foreach(var type in statTypes)
        {
            if(NemoOtherStat.GetStat(idx,type) > 0)
            {
                count+= (int)NemoOtherStat.GetStat(idx,type);
            }
        }
        if(count>=5)
        {
            NemoStageStatGetter.SetArtifactMax(idx ,count/5,"SecWorld");
        }
        NemoOtherStat.OnChangeOtherStat[idx].Subscribe(statType =>
        {
            int count = 0;
            foreach(var type in statTypes)
            {
                if(NemoOtherStat.GetStat(idx,type) > 0)
                {
                    count+= (int)NemoOtherStat.GetStat(idx,type);
                }
            }
            if(count>=5)
            {
                NemoStageStatGetter.SetArtifactMax(idx ,count/5,"SecWorld");
            }
        
        }).AddTo(StageBinder.namoDeckCreate);
    }
}
