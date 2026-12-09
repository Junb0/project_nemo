using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class IceGolamSummonBuf : BufBase
{
    public IceGolamSummonBuf(Namo namo, float time) : base(namo, time)
    {
    }
    public override void Init()
    {
        
        //BattlePullingManager.InstantiatePulling(summonNamo,namo.transform.parent);
        NemoInfoDatabase.NemoStatData statData = namo.statData;
        NemoInfoDatabase.NemoStatData plusStatData = namo.plusStatData;

        statData.hp = statData.hp * 0.4f;
        statData.damage = statData.damage * 1.5f;
        StageBinder.namoDeckCreate.Spawn("Nemo/IceGolem", namo.transform.position + Vector3.up * 3, statData, plusStatData, false, false, false);
    }
}
