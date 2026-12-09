using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class SlashAttackBuf : BufBase
{
    System.IDisposable disposable;
    public SlashAttackBuf(Namo namo, float time) : base(namo, time)
    {
    }
    public override void Init()
    {
        namo.AddAttObjectChain(new DChain2xDamage());
        disposable = namo.OnAttack.Subscribe(_ =>
        {
            GameObject G = BattlePullingManager.InstantiatePulling(AddressableLoader.Load<GameObject>("Artifact/Temp/SlashAttack"));
            AttThrowObject att = G.transform.GetComponent<AttThrowObject>();
            att.SetDefault(namo, 0, namo.GetMyTeam(),AddressableLoader.GetSprite("Assets/Sprite/namo/7_ShineSwordMan/namo_shine_smash.png"), namo.transform.position, speed: 3,persent:65);
            att.meetDestroy = false;
            att.transform.rotation = namo.transform.rotation;
            att.transform.localScale = namo.GetSize() * Vector3.one / 2;

            AttObjectChainData data = new AttObjectChainData()
            {
                myNamo = namo,
                attObject = att,
                attType = AttType.Throw,
                isInjection = true,
                isCopy = false
            };
            namo.AttackObjChain(data);
        });
        
    }
    public override bool RemoveBuf()
    {
        if (!base.RemoveBuf()) return false;
        if (disposable != null)
        {
            disposable.Dispose();
            disposable = null;
        }
        return true;
    }
}
