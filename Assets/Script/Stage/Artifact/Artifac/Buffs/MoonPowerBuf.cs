using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class MoonPowerBuf : BufBase,IAuraBuf
{
    public MoonPowerBuf(Namo namo, float time) : base(namo, time)
    {
        priority = 6;
    }
    public override void Init()
    {
        GameObject G = BattlePullingManager.InstantiatePulling(AddressableLoader.Load<GameObject>("Artifact/MoonRing"),namo.transform);
        MoonRing moonRing = G.GetComponent<MoonRing>();
        moonRing.Init(this.level,1);
        namo.AddAura(moonRing);
    }

}
