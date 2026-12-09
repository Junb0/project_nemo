using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class GodSpearAttackBuf : BufBase
{
    System.IDisposable disposable;
    private GameObject attobj = AddressableLoader.Load<GameObject>("Nemo/AttackObj/AttackObj");
    private Sprite small = AddressableLoader.GetSprite("Sprite/GodSpearSmall");
    private Sprite big = AddressableLoader.GetSprite("Sprite/GodSpearBig");
    private float timer;
    private int count = 0;
    public GodSpearAttackBuf(Namo namo, float time) : base(namo, time)
    {
        timer = 0;
        count  =0;
    }
    public override void Init()
    {
        disposable = namo.OnCreateInjectionAttObj.Subscribe(att =>
        {
            count ++;
            if(count >= 30)
            {
                count = 0;
                CreateAttackGodSpear();
            }
        }).AddTo(namo);
    }
    public override void UpdateBuf()
    {
        base.UpdateBuf();
        timer += Time.deltaTime;
        if(timer >= 2f)
        {
            timer = 0;
            CreateAttackSpear();
        }
    }
    public void CreateAttackSpear()
    {
        GameObject G = BattlePullingManager.InstantiatePulling(attobj);
        AttThrowObject att = G.transform.GetComponent<AttThrowObject>();
        att.SetDefault(namo, 0, namo.GetMyTeam(), small, namo.transform.position, speed: 3,persent:300);
        att.meetDestroy = true;
        att.transform.rotation = namo.transform.rotation;
        att.transform.localScale = namo.GetSize() * Vector3.one;

        AttObjectChainData data = new AttObjectChainData()
        {
            myNamo = namo,
            attObject = att,
            attType = AttType.Throw,
            isInjection = true,
            isCopy = false
        };
        namo.AttackObjChain(data);
    }
    public void CreateAttackGodSpear()
    {
        GameObject G = BattlePullingManager.InstantiatePulling(attobj);
        AttThrowObject att = G.transform.GetComponent<AttThrowObject>();
        att.SetDefault(namo, 0, namo.GetMyTeam(), big, namo.transform.position, speed: 3,persent:100);
        att.meetDestroy = false;
        att.SetNetureDamage(namo.GetAttDamage()*10 + namo.GetHpm()/2);
        att.transform.rotation = namo.transform.rotation;
        att.transform.localScale = namo.GetSize() * Vector3.one * 3;
        att.SetSize(Vector2.one / 2);

        AttObjectChainData data = new AttObjectChainData()
        {
            myNamo = namo,
            attObject = att,
            attType = AttType.Throw,
            isInjection = true,
            isCopy = false
        };
        namo.AttackObjChain(data);
    }
}
