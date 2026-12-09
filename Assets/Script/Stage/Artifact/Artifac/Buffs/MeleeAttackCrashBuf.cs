using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class MeleeAttackCrashBuf : BufBase
{
    public MeleeAttackCrashBuf(Namo namo, float time) : base(namo, time)
    {
    }
    public override void Init()
    {
        namo.AddAttObjectChain(new DChainCrashMeleeAttack());
    }
}
