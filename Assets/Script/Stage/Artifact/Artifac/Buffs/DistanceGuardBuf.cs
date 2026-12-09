using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class DistanceGuardBuf : BufBase
{
    private float timer = 0;
    public DistanceGuardBuf(Namo namo, float time) : base(namo, time)
    {
    }
    public override void Init()
    {
        DChainDamageDistanceReduce dChainDamageDistanceReduce = new DChainDamageDistanceReduce();
        dChainDamageDistanceReduce.damageGuard = 0.5f;
        namo.AddDamageChain(dChainDamageDistanceReduce);
    }
}
