using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class AttackExplodeBuf : BufBase
{
    System.IDisposable disposable;
    System.IDisposable disposable2;
    public GameObject attobj = AddressableLoader.Load<GameObject>("Nemo/AttackObj/ExplodeObj");
    public Sprite attackObjSprite = AddressableLoader.Load<Sprite>("Namo/Sprite/1003/MagicBall");
    public AttackExplodeBuf(Namo namo, float time) : base(namo, time)
    {
    }
    public override void Init()
    {
        disposable = namo.OnCreateAttObj.Subscribe(att =>
        {
            att.AddEventDead(CreateExplodeObj);
        });
        disposable2 = namo.OnCreateAttObjSkill.Subscribe(att =>
        {
            att.AddEventDead(CreateExplodeObj);
        });
    }
    public void CreateExplodeObj(Vector2 attObjPos, float Damage = 100)
    {
        //if (!gameObject.activeSelf) return;
        GameObject G = BattlePullingManager.InstantiatePulling(attobj);
        AttExplodeObject att = G.transform.GetComponent<AttExplodeObject>();
        att.SetDefault(namo, 0, Team.White, attackObjSprite, attObjPos, speed: 0, persent: Damage*0.30f);
        att.meetDestroy = false;
        float randomAngle = Random.Range(0f, 360f);
        att.transform.rotation = Quaternion.Euler(0f, 0f, randomAngle);
        att.GetComponent<TrailRenderer>().startColor = Color.blue;
        att.GetComponent<TrailRenderer>().endColor = Color.white;
        att.SetAnimation("ExplodeAnimator");
    }
}
