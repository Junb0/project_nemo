using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class ExpertBuf : BufBase
{
    public ExpertBuf(Namo namo, float time) : base(namo, time)
    {
    }
    public override void Init()
    {
        int count = 0;
        count += (int)namo.GetStat(NamoStat.StatType.k_Poison);
        count += (int)namo.GetStat(NamoStat.StatType.k_Fire);
        count += (int)namo.GetStat(NamoStat.StatType.k_Electric);
        count += (int)namo.GetStat(NamoStat.StatType.k_Grow);
        count += (int)namo.GetStat(NamoStat.StatType.k_Shield);
        namo.AddCritical(count * 10f);
    }
}
