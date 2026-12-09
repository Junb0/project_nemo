using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class AttackInjectMiniSwordBuf : BufBase
{

    System.IDisposable disposable;
    private float timer;
    private int count = 0;
    public AttackInjectMiniSwordBuf(Namo namo, float time) : base(namo, time)
    {
        timer = 0;
        count  =0;
    }
    public override void Init()
    {
        disposable = namo.OnCreateInjectionAttObj.Subscribe(att =>
        {
            count ++;
        }).AddTo(namo);
    }
    public override void UpdateBuf()
    {
        base.UpdateBuf();
        timer += Time.deltaTime;
        if(timer >= 1f)
        {
            timer = 0;
            CreateAttackSpear();
        }
    }
    public void CreateAttackSpear()
    {
        int temp = count;
        for(int i=0;i<temp+1;i++)
        {
            GameObject G = BattlePullingManager.InstantiatePulling(AddressableLoader.Load<GameObject>("Nemo/AttackObj/AttackObj"));
            AttThrowObject att = G.transform.GetComponent<AttThrowObject>();
            att.SetDefault(namo, 0, namo.GetMyTeam(),AddressableLoader.GetSprite("Sprite/MiniSword"), namo.transform.position + new Vector3(i%2 * 0.1f * (i/2) - (0.05f*i), 0, 0),
             speed: 3,persent:150);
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
        count = 0;
    }

}
