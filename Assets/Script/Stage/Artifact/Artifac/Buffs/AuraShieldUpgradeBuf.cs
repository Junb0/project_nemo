using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class AuraShieldUpgradeBuf : BufBase
{
    bool isActive;
    public AuraShieldUpgradeBuf(Namo namo, float time, BuffData buffData) : base(namo, time)
    {
        isActive = false;
    }
    public override void Init()
    {
        List<IAura> auraList = namo.GetAuraList();
        isActive = true;
        for(int i=0;i<auraList.Count;i++)
        {
            auraList[i].AddPower(0.5f);
            auraList[i].AddSize(0.5f);
        }
    }
    public override void UpdateBuf()
    {
        if(namo.GetShield() <= 0 && isActive)
        {
            isActive = false;
            List<IAura> auraList = namo.GetAuraList();
            for(int i=0;i<auraList.Count;i++)
            {
                auraList[i].AddPower(-0.5f);
                auraList[i].AddSize(-0.5f);
            }
        }
    }
}
