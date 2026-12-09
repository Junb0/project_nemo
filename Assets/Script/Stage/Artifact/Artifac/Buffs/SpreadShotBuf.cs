using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class SpreadShotBuf : BufBase
{
    System.IDisposable disposable;
    System.IDisposable disposable2;
    public SpreadShotBuf(Namo namo, float time) : base(namo, time)
    {
    }
    
    public override void Init()
    {
        disposable = namo.OnCreateAttObj.Subscribe(att =>
        {
            System.Action split4Way = null;
            split4Way = () =>
            {
                if (att.isCopy) return;
                for (int i = 0; i < 4; i++)
                {
                    GameObject attCopy = BattlePullingManager.InstantiatePulling(att.gameObject);
                    AttThrowObject attCopyObj = attCopy.GetComponent<AttThrowObject>();
                    attCopyObj.Copy(att);
                    attCopyObj.SetPersent(att.GetPersent() / 5);
                    attCopy.transform.Rotate(0, 0, 90 * i);
                    attCopy.transform.position += attCopy.transform.up * 0.25f;
                }
            };
            att.onDeadNonCopy += split4Way;
        });
        disposable2 = namo.OnCreateAttObjSkill.Subscribe(att =>
        {
            System.Action split4Way = null;
            split4Way = () =>
            {
                if (att.isCopy) return;
                for (int i = 0; i < 4; i++)
                {
                    GameObject attCopy = BattlePullingManager.InstantiatePulling(att.gameObject);
                    AttThrowObject attCopyObj = attCopy.GetComponent<AttThrowObject>();
                    attCopyObj.Copy(att);
                    attCopyObj.SetPersent(att.GetPersent() / 5);
                    attCopy.transform.Rotate(0, 0, 90 * i);
                    attCopy.transform.position += attCopy.transform.up * 0.25f;
                }
            };
            att.onDeadNonCopy += split4Way;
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
        if (disposable2 != null)
        {
            disposable2.Dispose();
            disposable2 = null;
        }
        return true;
    }
}
