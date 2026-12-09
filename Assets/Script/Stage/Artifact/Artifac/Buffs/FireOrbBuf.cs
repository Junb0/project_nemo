using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class FireOrbBuf : BufBase
{
    private float timer;
    public FireOrbBuf(Namo namo, float time) : base(namo, time)
    {
    }
    public override void Init()
    {
        timer = 1f;
        namo.AddDamageAttackerChain(new DChainFireOrbBonus());
    }
    public override void UpdateBuf()
    {
        base.UpdateBuf();
        timer -= Time.deltaTime;
        if (timer <= 0)
        {
            timer = 1f;
            FireOrb();
        }
    }
    void FireOrb()
    {
        GameObject G = BattlePullingManager.InstantiatePulling(AddressableLoader.Load<GameObject>("Nemo/AttackObj/AttackObj"));
        AttThrowObject att = G.transform.GetComponent<AttThrowObject>();
        att.SetDefault(namo, 0, namo.GetMyTeam(), AddressableLoader.GetSprite("Namo/Sprite/1003/MagicBallFire"), namo.transform.position, speed: 3, persent: 100);
        att.meetDestroy = true;
        att.transform.rotation = namo.transform.rotation;
        float fireLevel = namo.GetStat(NamoStat.StatType.k_Fire);
        att.transform.localScale = namo.GetSize() * Vector3.one * (1.5f + 0.03f * fireLevel);
        att.AddEventDead((Vector2 pos) => SpawnFireOrbExplosion(pos));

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
    void SpawnFireOrbExplosion(Vector2 pos)
    {
        GameObject G = BattlePullingManager.InstantiatePulling(AddressableLoader.Load<GameObject>("Nemo/AttackObj/ExplodeObj"));
        AttExplodeObject att = G.transform.GetComponent<AttExplodeObject>();

        att.SetDefault(namo, 0, namo.GetMyTeam(), AddressableLoader.GetSprite("Namo/Sprite/1003/MagicBallFire"), pos, speed: 0, persent: 50);
        att.meetDestroy = false;
        att.transform.rotation = namo.transform.rotation;

        att.GetComponent<TrailRenderer>().startColor = Color.red;
        att.GetComponent<TrailRenderer>().endColor = Color.white;
        att.SetAnimation("InfernoExplode");
        att.SetHitEffect(null, false, 521);
    }
}
