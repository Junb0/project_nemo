using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class iceOrbBuf : BufBase
{
    System.IDisposable disposable;
    Sprite iceOrb = AddressableLoader.Load<Sprite>("Artifact/IceBless");
    GameObject explodeObj = AddressableLoader.Load<GameObject>("Nemo/AttackObj/ExplodeObj");
    Sprite explodeSprite = AddressableLoader.Load<Sprite>("Namo/Sprite/1003/MagicBall");
    private float timer = 0;
    public iceOrbBuf(Namo namo, float time) : base(namo, time)
    {
    }
    public override void Init()
    {
        timer = 0;
    }
    public override void UpdateBuf()
    {
        base.UpdateBuf();
        timer += Time.deltaTime;
        if(timer >= 3f)
        {
            timer = 0;

            GameObject G = BattlePullingManager.InstantiatePulling(AddressableLoader.Load<GameObject>("Artifact/IceOrb"));
            AttThrowObject attObj = G.GetComponent<AttThrowObject>();
            AttObject attObject = new AttThrowObjectBuilder().
            SetMyNamo(namo).
            SetMyTeam(namo.GetMyTeam()).
            SetPersent(50).
            SetAttObject(attObj as AttThrowObject).
            SetSpeed(0).
            SetAirRes(0.03f).
            SetLife(50).
            SetMeetDestroy(true).
            SetSprite(iceOrb).
            SetPosition(namo.GetTargetPos() + namo.transform.right * 0.5f + namo.transform.up * -0.5f).
            SetRotation(namo.transform.rotation).
            Build();
            G.transform.parent = namo.transform;
            attObj.AddEventDead(CreateExplodeObj);
        }
    }

    public void CreateExplodeObj(Vector2 attObjPos, float Damage = 100)
    {
        //if (!gameObject.activeSelf) return;

        GameObject G = BattlePullingManager.InstantiatePulling(explodeObj);
        AttExplodeObject att = G.transform.GetComponent<AttExplodeObject>();

        att.SetDefault(namo, 0, namo.GetMyTeam(),  explodeSprite, attObjPos, speed: 0, persent: 200);
        att.meetDestroy = false;
        att.transform.rotation = namo.transform.rotation;

        att.GetComponent<TrailRenderer>().startColor = Color.blue;
        att.GetComponent<TrailRenderer>().endColor = Color.white;
        att.SetAnimation("ExplodeAnimator");
    }
}
