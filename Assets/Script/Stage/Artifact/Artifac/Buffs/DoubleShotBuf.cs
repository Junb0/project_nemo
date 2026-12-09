using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class DoubleShotBuf : BufBase
{
    System.IDisposable disposable;
    System.IDisposable disposable2;
    public DoubleShotBuf(Namo namo, float time) : base(namo, time)
    {
    }
    public override void Init()
    {
        disposable = namo.OnCreateAttObj.Subscribe(att =>
        {
            GameObject attCopy =  BattlePullingManager.InstantiatePulling(att.gameObject);
            AttThrowObject attCopyObj = attCopy.GetComponent<AttThrowObject>();
            attCopyObj.Copy(att);
            attCopy.transform.position += att.transform.right * 0.1f;
        });
        disposable2 = namo.OnCreateAttObjSkill.Subscribe(att =>
        {
            GameObject attCopy =  BattlePullingManager.InstantiatePulling(att.gameObject);
            AttThrowObject attCopyObj = attCopy.GetComponent<AttThrowObject>();
            attCopyObj.Copy(att);
            attCopy.transform.position += att.transform.right * 0.1f;
        });
        namoAbilityStat abilityStat = namo.GetAbilityStat();
        abilityStat.attackCopy += 1;
        abilityStat.skillAttackCopy += 1;
    }
    public override bool RemoveBuf()
    {
        if (!base.RemoveBuf()) return false;
        if (disposable != null)
        {
            disposable.Dispose();
            disposable = null;
        }
        if (disposable2 != null)
        {
            disposable2.Dispose();
            disposable2 = null;
        }
        return true;
    }
}
