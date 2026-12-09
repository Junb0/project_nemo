using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class IceIcicleBuf : BufBase
{
    System.IDisposable[] disposable;
    Sprite sprite = AddressableLoader.Load<Sprite>("Artifact/IceGodrom");
    float timer = 0;
    public IceIcicleBuf(Namo namo, float time) : base(namo, time)
    {
    }
    public override void Init()
    {
        timer = 12;
    }
    public override void UpdateBuf()
    {
        base.UpdateBuf();
        timer += Time.deltaTime;
        if(timer >= 14f)
        {
            timer = 0;

            GameObject G = BattlePullingManager.InstantiatePulling(AddressableLoader.Load<GameObject>("Nemo/AttackObj/AttackObj"));
            AttThrowObject attObj = G.GetComponent<AttThrowObject>();
            AttObject attObject = new AttThrowObjectBuilder().
            SetMyNamo(namo).
            SetMyTeam(namo.GetMyTeam()).
            SetPersent(500).
            SetAttObject(attObj as AttThrowObject).
            SetSpeed(3).
            SetLife(50).
            SetMeetDestroy(true).
            SetSprite(sprite).
            SetPosition(namo.transform.position).
            SetDebuf(()=> new IcicleDebuf(namo,2f,0),sprite).
            SetRotation(namo.transform.rotation).
            Build();
        }
    }
}
