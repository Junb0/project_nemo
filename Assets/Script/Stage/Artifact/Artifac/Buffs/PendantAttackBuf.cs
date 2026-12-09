using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

//Artifact/Sprite/PendantAttack
public class PendantAttackBuf : BufBase
{
    private float timer = 0;
    private float count = 0;
    public PendantAttackBuf(Namo namo, float time) : base(namo, time)
    {
    }
    public override void Init()
    {
    }
    public override void UpdateBuf()
    {
        base.UpdateBuf();
        timer -= Time.deltaTime;
        if (timer <= 0)
        {
            count = 3;
            timer = 3;
        }
        if (count > 0 && count * 0.2f + 2.4f > timer)
        {
            Vector3 quaternionToTarget = Quaternion.Euler(0, 0, 1) * (namo.GetTargetPos() - namo.transform.position);
            Quaternion targetRotation = Quaternion.LookRotation(forward: Vector3.forward, upwards: quaternionToTarget);
            GameObject G = BattlePullingManager.InstantiatePulling(AddressableLoader.Load<GameObject>("Nemo/AttackObj/AttackObj"));
            AttThrowObject attObj = G.GetComponent<AttThrowObject>();
            Sprite sprite = AddressableLoader.Load<Sprite>("Artifact/Sprite/PendantAttack");
            AttObject attObject = new AttThrowObjectBuilder().
                SetMyNamo(namo).
                SetMyTeam(namo.GetMyTeam()).
                SetPersent(90).
                SetAttObject(attObj as AttThrowObject).
                SetSpeed(3).
                SetAirRes(0.1f).
                SetLife(0.5f).
                SetMeetDestroy(false).
                SetSprite(sprite).
                SetPosition(namo.transform.position).
                SetRotation(targetRotation).
                Build();
            count--;
        }
    }
}
