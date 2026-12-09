using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class WeakAuraBuf : BufBase,IAuraBuf
{
    public WeakAuraBuf(Namo namo, float time) : base(namo, time)
    {
        priority = 6;
    }
    public override void Init()
    {
        GameObject G = BattlePullingManager.InstantiatePulling(AddressableLoader.Load<GameObject>("Artifact/WeakRing"),namo.transform);
        WeakRing weakRing = G.GetComponent<WeakRing>();
        weakRing.Init(this.level,1);
        namo.AddAura(weakRing);
    }

}
