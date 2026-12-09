using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class HolyGrailCurseBuf : BufBase
{
    System.IDisposable[] disposable;
    public HolyGrailCurseBuf(Namo namo, float time) : base(namo, time)
    {
    }
    public override void Init()
    {
        float posion = namo.GetStat(NamoStat.StatType.k_Poison);
        if(posion > 16)
        {
            posion = 16;
        }
        namo.AddAttackState(new HolyGrailDebuf(namo, 4, (int)posion));
    }
}
