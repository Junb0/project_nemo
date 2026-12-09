using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class ShieldInviBuf : BufBase
{
    int level;
    float temp = 0;
    float timer = 0;
    public ShieldInviBuf(Namo namo, float time, BuffData buffData) : base(namo, time)
    {
    }
    public override void Init()
    {
        level = 0;
    }
    public override void UpdateBuf()
    {
        if(namo.GetShield() <= 0 && namo.GetHp() < namo.GetHpm() && level == 0)
        {
            level = 1;
            temp = namo.GetDef();
            namo.SetDef(100);
            timer = namo.GetStat(NamoStat.StatType.k_Shield) * 1f;
        }
        else if(level == 1)
        {
            timer -= Time.deltaTime;
            if(timer <= 0)
            {
                timer = 0;
                level = 2;
                namo.SetDef(temp);
            }
        }

    }
}
