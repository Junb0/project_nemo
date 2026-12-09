using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class IceNinjaSummonBuf : BufBase
{
    bool flag = false;
    public IceNinjaSummonBuf(Namo namo, float time) : base(namo, time)
    {
    }   
    public override void Init()
    {
        flag = false;
    }
    public override void UpdateBuf()
    {
        base.UpdateBuf();
        if(!flag && namo.GetHp() <= namo.GetHpm() * 0.5f)
        {
            flag = true;
        NemoInfoDatabase.NemoStatData statData = namo.statData;
        NemoInfoDatabase.NemoStatData plusStatData = namo.plusStatData;

        statData.hp = statData.hp * 0.3f;
        statData.damage = statData.damage * 0.1f;
        for(int i=0;i<5;i++)
        StageBinder.namoDeckCreate.Spawn(1009, namo.transform.position, statData, plusStatData, true, false, false);
        }
    }
}
