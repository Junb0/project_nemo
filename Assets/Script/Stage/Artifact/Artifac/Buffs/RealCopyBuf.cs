using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class RealCopyBuf : BufBase
{
    public RealCopyBuf(Namo namo, float time) : base(namo, time)
    {
    }

    public override void Init()
    {
        namo.AddSummonChain(new DChainPowerUp());
        NemoInfoDatabase.NemoStatData statData = namo.statData;
        NemoInfoDatabase.NemoStatData plusStatData = namo.plusStatData;
        Namo tNamo = StageBinder.namoDeckCreate.Spawn(namo.GetId(),namo.transform.position,statData,plusStatData,namo.Skill1(),namo.Skill2(),namo.Skill3());            
        tNamo.SetParent(-1, namo);
        namo.AddSummonNamo(tNamo);
    }
}
