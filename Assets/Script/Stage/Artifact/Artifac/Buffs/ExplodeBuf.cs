using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class ExplodeBuf : BufBase
{
    public System.IDisposable disposable;
    public GameObject attobj = AddressableLoader.Load<GameObject>("Nemo/AttackObj/ExplodeObj");
    public Sprite attackObjSprite = AddressableLoader.Load<Sprite>("Namo/Sprite/1003/MagicBall");

    public ExplodeBuf(Namo namo, float time) : base(namo, time)
    {
    }
    public override void Init()
    {
        disposable = namo.OnDieCheck.Subscribe(_ =>
        {
            if (namo.GetHp() > 0) return;
            CreateExplodeObj(namo.transform.position);
            RemoveBuf();
        });
    }
    public void CreateExplodeObj(Vector2 pos)
    {
        //if (!gameObject.activeSelf) return;
        GameObject G = BattlePullingManager.InstantiatePulling(attobj);
        AttExplodeObject att = G.transform.GetComponent<AttExplodeObject>();

        att.SetDefault(null, 0, Team.White, attackObjSprite, pos, speed: 0, persent: 100);
        att.meetDestroy = false;
        att.SetNetureDamage(namo.GetAttDamage()*10);

        float randomAngle = Random.Range(0f, 360f);
        att.transform.rotation = Quaternion.Euler(0f, 0f, randomAngle);

        att.GetComponent<TrailRenderer>().startColor = Color.blue;
        att.GetComponent<TrailRenderer>().endColor = Color.white;
        att.SetAnimation("BigExplode");
    }
    public override bool RemoveBuf()
    {
        if (!base.RemoveBuf())return false;
        if (disposable != null)
        {
            disposable.Dispose();
            disposable = null;
        }
        return true;
    }
}
