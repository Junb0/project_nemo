using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class FreePowerBuf : BufBase
{    public FreePowerBuf(Namo namo, float time) : base(namo, time)
    {
    }
    public override void Init()
    {
        int index = 0;
        for(int i=0;i<StageBinder.namoDeckCreate.DeckNamoList.Count;i++)
        {
            if(StageBinder.namoDeckCreate.DeckNamoList[i] == namo)
            {
                index = i;
                break;
            }
        }
        int  att = (int)((NemoStageStatGetter.GetStat(StatType.Damage)) / (float)NemoStageStatGetter.statPlusGaze);
        int hp = (int)((NemoStageStatGetter.GetStat(StatType.Hp)) / (float)NemoStageStatGetter.statPlusGaze);
        namo.AddCritical(att);
        namo.AddCriticalDamage(hp);
       
    }
}
