using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class AttackTowerBuf : BufBase
{
    public float count = 0;
    public AttackTowerBuf(Namo namo, float time) : base(namo, time)
    {
    }
    public override void Init()
    {
        namo.AddAttackState(new PoisonExplodeBuf(namo, time));
    }
}
