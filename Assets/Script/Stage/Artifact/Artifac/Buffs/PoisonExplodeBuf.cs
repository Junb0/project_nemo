using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class PoisonExplodeBuf :  BufBase
{
    private IDamageChain data;
    public PoisonExplodeBuf(Namo namo, float time) : base(namo, time)
    {
    }
    public override void Init()
    {
        data = new DChainPoisonExplode();
        namo.AddDamageChain(data);
    }
    public override bool RemoveBuf()
    {
        namo.RemoveDamageChain(data);
        return base.RemoveBuf();
    }
}
