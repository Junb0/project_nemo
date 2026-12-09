using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class GuardEngelBuf : BufBase
{
    
    public GameObject attobj = AddressableLoader.Load<GameObject>("Nemo/AttackObj/ExplodeObj");
    public Sprite attackObjSprite = AddressableLoader.Load<Sprite>("Namo/Sprite/1003/MagicBallFire");
    private float timer;
    public GuardEngelBuf(Namo namo, float time, float persent) : base(namo, time)
    {
        timer = 0;
    }
    public override void Init()
    {
        namo.AddAttObjectChain(new DChainCopyInjection());
    }
    public override void UpdateBuf()
    {
        base.UpdateBuf();
        timer += Time.deltaTime;
        if(timer >= 2f)
        {
            timer = 0;
            CreateAttackSpear();    
        }
    }
    public void CreateAttackSpear()
    {
        GameObject G = BattlePullingManager.InstantiatePulling(AddressableLoader.Load<GameObject>("Nemo/AttackObj/AttackObj"));
        AttThrowObject att = G.transform.GetComponent<AttThrowObject>();
        att.SetDefault(namo, 0, namo.GetMyTeam(),AddressableLoader.GetSprite("Sprite/Boom"), namo.transform.position,
            speed: 3,persent:30);
        att.meetDestroy = true;
        att.transform.rotation = namo.transform.rotation;
        att.transform.localScale = namo.GetSize() * Vector3.one;
        att.AddEventDead(CreateExplodeObj);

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
    public void CreateExplodeObj(Vector2 pos, float temp)
    {
        //if (!gameObject.activeSelf) return;
        GameObject G = BattlePullingManager.InstantiatePulling(attobj);
        AttExplodeObject att = G.transform.GetComponent<AttExplodeObject>();

        att.SetDefault(null, 0, Team.White, attackObjSprite, pos, speed: 0, persent: 150);
        att.meetDestroy = false;

        float randomAngle = Random.Range(0f, 360f);
        att.transform.rotation = Quaternion.Euler(0f, 0f, randomAngle);

        att.GetComponent<TrailRenderer>().startColor = Color.blue;
        att.GetComponent<TrailRenderer>().endColor = Color.white;
        att.SetAnimation("BigExplode");
    }


}
