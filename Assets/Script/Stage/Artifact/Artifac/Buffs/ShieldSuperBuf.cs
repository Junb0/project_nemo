using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class ShieldSuperBuf : BufBase
{
    BuffData buffd;
    public ShieldSuperBuf(Namo namo, float time, BuffData buffData) : base(namo, time)
    {
        buffd = buffData;
    }
    public override void Init()
    {
        namo.AddShield(20*NemoOtherStat.GetStat(buffd.pos, NamoStat.StatType.k_Shield));
    }
}
