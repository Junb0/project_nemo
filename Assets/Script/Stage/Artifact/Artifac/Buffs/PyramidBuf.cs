using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class PyramidBuf : BufBase
{
    private float timer = 0;
    public PyramidBuf(Namo namo, float time) : base(namo, time)
    {
        timer = 2f;
    }
    public override void Init()
    {

    }
    public override void UpdateBuf()
    {
        base.UpdateBuf();
        timer -= Time.deltaTime;
        if (namo.GetTargetNamo() == null) return;
        if (timer <= 0)
        {

            timer = 15;
            GameObject G = BattlePullingManager.InstantiatePulling(AddressableLoader.Load<GameObject>("Artifact/PyramidAttack"));
            G.GetComponent<PyramidAttack>().Init(namo);
        }
    }
}
