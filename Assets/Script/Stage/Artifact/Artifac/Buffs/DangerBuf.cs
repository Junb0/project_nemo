using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class DangerBuf : BufBase
{
    private float timer;
    private int count = 0;
    private float tick = 0;
    System.IDisposable disposable;
    public DangerBuf(Namo namo, float time) : base(namo, time)
    {
        timer = 0;
    }
    public override void Init()
    {
    }
    public override void UpdateBuf()
    {
        base.UpdateBuf();
        timer += Time.deltaTime;
        if (timer >= 3f)
        {
            timer = 0;
            count = (int)namo.GetStat(NamoStat.StatType.k_Poison);
        }
        tick+= Time.deltaTime;
        if(count > 0 && tick >= 0.1f)
        {
            tick = 0;
            GameObject G = BattlePullingManager.InstantiatePulling(AddressableLoader.Load<GameObject>("Artifact/Temp/SlashAttack"));
            AttThrowObject att = G.transform.GetComponent<AttThrowObject>();
            att.SetDefault(namo, 0, namo.GetMyTeam(),AddressableLoader.GetSprite("Artifact/BloodSmash"), namo.transform.position, speed: 3,persent:200);
            att.meetDestroy = false;
            att.transform.rotation = namo.transform.rotation;
            att.transform.localScale = namo.GetSize() * Vector3.one / 2;
            count--;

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
