using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class SunPowerBuf : BufBase,IAuraBuf
{
    public SunPowerBuf(Namo namo, float time) : base(namo, time)
    {
        
        priority = 6;
    }
    public override void Init()
    {
        GameObject G = BattlePullingManager.InstantiatePulling(AddressableLoader.Load<GameObject>("Artifact/SunRing"),namo.transform);
        SunRing sunRing = G.GetComponent<SunRing>();
        sunRing.Init(this.level,1);
        namo.AddAura(sunRing);
    }
}
