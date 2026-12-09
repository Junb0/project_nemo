using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NamoSage : Namo
{
    [SerializeField]
    private Sprite whiteNamo;
    [SerializeField]
    private Sprite blackNamo;
    [SerializeField]
    private Sprite whiteLeftHand;
    [SerializeField]
    private Sprite whiteRightHand;
    [SerializeField]
    private Sprite blackLeftHand;
    [SerializeField]
    private Sprite blackRightHand;
    [SerializeField]
    private GameObject effect;
    [SerializeField]
    private GameObject attackObj;
    [SerializeField]
    private Sprite attackObjSprite;
    [SerializeField]
    private GameObject targetEffect;
    [SerializeField]
    private GameObject targetEffect2;
    [SerializeField]
    private GameObject targetEffect3;
    [SerializeField]
    private GameObject WindEffect;

    public override void Init()
    {
        id = 1028;
        base.Init();
        SetImage(whiteNamo, whiteRightHand, whiteLeftHand, blackNamo, blackRightHand, blackLeftHand);


        SetHandEffect(effect, true);
        //updateOperate.Add(new FighterSkill(this, this, effect));
        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        updateOperate.Add(new NamoFindEnemy(this, this));
        updateOperate.Add(new NamoNormalAttack(this, this, "Namo_MagicAttack"));
        if(Skill3()) updateOperate.Add(new SkillBase(this, this, null, 2,animation:"SageWindSkill"));
        if(Skill2()) updateOperate.Add(new SkillBase(this, this, Skill2Teleport, 1));
        //if(Skill2()) updateOperate.Add(new SkillBase(this, this, null, 12,1,animation:"NamoPsychicSkill2"));
        if(Skill1()) updateOperate.Add(new SkillBase(this, this, null, 0,animation:"SageWindSkill3"));
    }
    public void CreateAttObj()
    {
        GameObject G = SummonAttackObj(attackObj);
        G.transform.position = transform.position;
        AttThrowObject att = G.transform.GetComponent<AttThrowObject>();
        att.SetDefault(this, 0, GetMyTeam(), 90, critical, criticalDamage, statData.ignoreGuard);

        att.SetSpeed(4);
        att.meetDestroy = false;
        att.transform.rotation = transform.rotation;
        att.SetLife(2);
        att.SetSprite(attackObjSprite);
        att.GetComponent<TrailRenderer>().startColor = Color.clear;
        att.GetComponent<TrailRenderer>().endColor = Color.clear;
        att.AirRes = 0.1f;
        //att.SetHitEffect(hitEffect);
        att.SetHitEffect(effect,false,531);

        GameObject T = SummonAttackObj(targetEffect);
        T.GetComponent<EffectPosTarget>().target = G.transform;
        OnCreateAttObj.OnNext(att);
        
        AttackObjChain(new AttObjectChainData()
        {
            myNamo = this,
            attObject = att,
            attType = AttType.Throw,
            isInjection = false,
            isCopy = false
        });
    }
    
    public void CreateWindObj()
    {
        GameObject G = SummonAttackObj(attackObj);
        G.transform.position = transform.position;
        AttThrowObject att = G.transform.GetComponent<AttThrowObject>();
        att.SetDefault(this, 20, GetMyTeam(), GetSkillFactorSkill1(0)*GetSkillDamagePersent(0), critical, criticalDamage,  statData.ignoreGuard);

        att.SetSpeed(20);
        att.transform.localScale = new Vector3(10f, 10f, 1.5f);
        att.meetDestroy = false;
        att.transform.rotation = transform.rotation;
        att.SetLife(2);
        att.SetSprite(attackObjSprite);
        att.GetComponent<TrailRenderer>().startColor = Color.clear;
        att.GetComponent<TrailRenderer>().endColor = Color.clear;
        att.AirRes = 0;
        //att.SetHitEffect(hitEffect);
        att.SetHitEffect(effect,false,531);

        GameObject T = SummonAttackObj(targetEffect2);
        T.GetComponent<EffectPosTarget>().target = G.transform;
        OnCreateAttObjSkill.OnNext(att);

        AttackObjChain(new AttObjectChainData()
        {
            myNamo = this,
            attObject = att,
            attType = AttType.Throw,
            isInjection = false,
            isCopy = false
        });
    }
    public void Skill2Teleport()
    {
        Transform parent = transform.parent;
        //parent의 자식중에 제일 가까운 유닛으로 이동
        float minDis = 100;
        Transform target = null;

        for (int i = 0; i < parent.childCount; i++)
        {
            Transform child = parent.GetChild(i);
            if(child.gameObject.activeSelf == false) continue;
            if (child == transform) continue;
            float dis = Vector2.Distance(child.position, transform.position);
            if (dis < minDis)
            {
                minDis = dis;
                target = child;
            }
        }
        if (target != null)
        {

            GameObject G = SummonAttackObj(WindEffect);
            G.transform.position = transform.position;

            transform.position = target.position;
            transform.rotation = target.rotation;
            transform.Translate(0, -0.32f, 0);

            target.GetComponent<Namo>().GetHeal((int)(target.GetComponent<Namo>().GetHpm() * GetSkillFactorSkill2(0)/100));

            G = SummonAttackObj(WindEffect);
            G.transform.position = transform.position;
        }
    }

    public void Skill3Grab()
    {

        GameObject T = SummonAttackObj(targetEffect3);
        T.GetComponent<EffectPosTarget>().target = GetTargetNamo().GetMyTransform();

        float knockPower = -((Vector2)(GetTargetNamo().GetMyTransform().position - transform.position)).magnitude * 10;
        Vector3 v = transform.up;

        GetTargetNamo().SetXspeed(v.x * knockPower);
        GetTargetNamo().SetYspeed(v.y * knockPower);
        GetTargetNamo().GetDamage(GetAttDamage(), critical, criticalDamage, this, GetSkillFactorSkill3(0) * GetSkillDamagePersent(2));

        EventBroadcaster.Broadcast(new PlaySFX(531, transform.position));
    }

}