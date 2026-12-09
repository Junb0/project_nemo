using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class SunExplodeBuf : BufBase
{
    private int count;
    public SunExplodeBuf(Namo namo, float time) : base(namo, time)
    {
        count = 4;
    }

    public override void Init()
    {
        namo.OnDie.Subscribe(_ => CreateExplode());
    }

    public override void UpdateBuf()
    {
        base.UpdateBuf();

        if (namo.GetHp() / namo.GetHpm() < count * 0.2f && count > 0)
        {
            count--;
            CreateExplode();
        }



    }
    public void CreateExplode()
    {
        Sprite sprite = AddressableLoader.Load<Sprite>("Artifact/Temp/Sun");

        GameObject G = BattlePullingManager.InstantiatePulling(AddressableLoader.Load<GameObject>("Nemo/AttackObj/ExplodeObj"));
        AttExplodeObject att = G.transform.GetComponent<AttExplodeObject>();

        att.SetDefault(namo, 0, namo.GetMyTeam(), sprite, namo.transform.position, speed: 0, persent: 100);
        att.SetNetureDamage(namo.GetHpm() * 0.1f);
        att.meetDestroy = false;

        att.GetComponent<TrailRenderer>().startColor = Color.red;
        att.GetComponent<TrailRenderer>().endColor = Color.white;
        att.SetAnimation("InfernoExplode");
        att.SetHitEffect(null, false, 521);
    }
}
