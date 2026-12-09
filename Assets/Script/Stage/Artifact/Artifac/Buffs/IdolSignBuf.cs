using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class IdolSignBuf : BufBase
{
    public IdolSignBuf(Namo namo, float time) : base(namo, time)
    {
        timer = 3;
        attackEffect2 = AddressableLoader.Load<GameObject>("Namo/Idol/StarEffect2");
        starAttackObj = AddressableLoader.Load<GameObject>("Namo/Idol/StarAttack");
        effect = AddressableLoader.Load<GameObject>("Namo/Idol/AttackEffect");
    }
    float timer;
    GameObject attackEffect2;
    GameObject starAttackObj;
    GameObject effect;
    public override void Init()
    {
    }

    public override void UpdateBuf()
    {
        base.UpdateBuf();
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            if (namo.GetTargetNamo() == null) return;
            timer = 15;

        GameObject G = BattlePullingManager.InstantiatePulling(starAttackObj);
        G.transform.position = namo.transform.position;
        G.GetComponent<Animator>().Play("IdolStarAttack", 0, 0);
        for (int i = 0; i < 5; i++)
            {
                AttThrowObject att = G.transform.GetChild(i).GetComponent<AttThrowObject>();

                att.SetDefault(namo, 0.5f, namo.GetMyTeam(), null, namo.transform.position, persent: 8);
                att.meetDestroy = false;
                att.SetLife(4f);
                att.transform.rotation = namo.transform.rotation * Quaternion.Euler(0, 0, 72 * i);
                att.GetComponent<TrailRenderer>().startColor = Color.clear;
                att.GetComponent<TrailRenderer>().endColor = Color.clear;
                att.SetHitEffect(effect, true, 525);

                GameObject G2 = BattlePullingManager.InstantiatePulling(attackEffect2);
                G2.GetComponent<EffectPosTarget>().target = att.transform;

            }
        G.transform.localScale = Vector3.one * 2 * namo.GetSize();
        }

    }
}
