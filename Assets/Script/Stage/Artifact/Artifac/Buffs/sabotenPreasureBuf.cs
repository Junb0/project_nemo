using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class sabotenPreasureBuf : BufBase //보석 선인장
{
    public sabotenPreasureBuf(Namo namo, float time) : base(namo, time)
    {
    }
    public override void Init()
    {
        //공격한 attackNamo 향해 공격
        namo.OnHitDamage.Subscribe(attackNamo =>
        {
            for (int i = 0; i < 3; i++)
            {



                GameObject G = BattlePullingManager.InstantiatePulling(AddressableLoader.Load<GameObject>("Nemo/AttackObj/AttackObj"));
                G.transform.localPosition = Vector3.zero;
                AttThrowObject att = G.GetComponent<AttThrowObject>();
                AttObject attObject = new AttThrowObjectBuilder().
                SetMyNamo(namo).
                SetMyTeam(namo.GetMyTeam()).
                SetPersent(100).
                SetNetureDamage(namo.GetHpm() * 0.004f).
                SetAttObject(att as AttThrowObject).
                SetSpeed(3).
                SetMeetDestroy(true).
                SetSprite(AddressableLoader.Load<Sprite>("Artifact/AttObj/Saboten")).
                SetSoundEffect(503).
                SetPosition(namo.transform.position).
                Build();

                if (namo.hitEnemyRecent == null) return;
                Vector3 quaternionToTarget = Quaternion.Euler(0, 0, 1) * (namo.hitEnemyRecent.transform.position - G.transform.position);
                Quaternion targetRotation = Quaternion.LookRotation(forward: Vector3.forward, upwards: quaternionToTarget);
                //-60~60 분사
                float angle = UnityEngine.Random.Range(-60f, 60f);
                targetRotation *= Quaternion.Euler(0, 0, angle);
                G.transform.rotation = targetRotation;
            }
        });
    }
}
