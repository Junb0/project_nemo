using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class AnubisBuf : BufBase
{
    public AnubisBuf(Namo namo, float time) : base(namo, time)
    {
        timer = 0;
    }
    float timer;
    public override void Init()
    {
    }
    public override void UpdateBuf()
    {
        base.UpdateBuf();
        timer += Time.deltaTime;
        if (timer >= 2f)
        {
            if (namo.GetTargetNamo() == null) return;
            timer = 0;

            GameObject G = BattlePullingManager.InstantiatePulling(AddressableLoader.Load<GameObject>("Nemo/AttackObj/AttackAnubis"));
            AttThrowObject attObj = G.GetComponent<AttThrowObject>();
            AttObject attObject = new AttThrowObjectBuilder().
            SetMyNamo(namo).
            SetMyTeam(namo.GetMyTeam()).
            SetPersent(150).
            SetAttObject(attObj as AttThrowObject).
            SetSpeed(5).
            SetAirRes(0.03f).
            SetLife(1).
            SetMeetDestroy(false).
            SetPosition(namo.GetTargetPos() + namo.transform.right * 0.5f + namo.transform.up * -0.5f).
            SetRotation(namo.transform.rotation * Quaternion.Euler(0, 0, 45)).
            Build();
            G.transform.GetChild(0).GetComponent<SpriteRenderer>().color = Color.white - Color.black;
            G.transform.GetChild(0).GetComponent<SpriteRenderer>().DOColor(Color.white, 0.5f).onComplete += () =>
            {
                G.transform.GetChild(0).GetComponent<SpriteRenderer>().DOColor(Color.white - Color.black, 0.5f);
            };
            GameObject G2 = BattlePullingManager.InstantiatePulling(AddressableLoader.Load<GameObject>("Nemo/AttackObj/AttackAnubis"));
            AttThrowObject attObj2 = G2.GetComponent<AttThrowObject>();
            AttObject attObject2 = new AttThrowObjectBuilder().
            SetMyNamo(namo).
            SetMyTeam(namo.GetMyTeam()).
            SetPersent(150).
            SetAttObject(attObj2 as AttThrowObject).
            SetSpeed(5).
            SetAirRes(0.03f).
            SetLife(1).
            SetMeetDestroy(false).
            SetPosition(namo.GetTargetPos() + namo.transform.right * -0.5f + namo.transform.up * -0.5f).
            SetRotation(namo.transform.rotation * Quaternion.Euler(0, 0, -45)).
            Build();
            G2.transform.GetChild(0).GetComponent<SpriteRenderer>().color = Color.white - Color.black;
            G2.transform.GetChild(0).GetComponent<SpriteRenderer>().DOColor(Color.white, 0.5f).onComplete += () =>
            {
                G2.transform.GetChild(0).GetComponent<SpriteRenderer>().DOColor(Color.white - Color.black, 0.5f);
            };
        }
    }
}
