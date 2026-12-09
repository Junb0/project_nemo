using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NamoReaper : Namo
{
    [SerializeField]
    private Sprite whiteNamo;
    [SerializeField]
    private Sprite blackNamo;
    [SerializeField]
    private Sprite whiteRightHand;
    [SerializeField]
    private Sprite whiteLeftHand;
    [SerializeField]
    private Sprite blackRightHand;
    [SerializeField]
    private Sprite blackLeftHand;
    [SerializeField]
    private GameObject effect;
    [SerializeField]
    private GameObject reaperParri;

    [SerializeField]
    private GameObject attackObj;
    [SerializeField]
    private GameObject attackObj2;
    [SerializeField]
    private Sprite attackObjSprite;
    [SerializeField]
    private GameObject DeadEffect;
    [SerializeField]
    private Sprite icon;

    [SerializeField]
    private Sprite scareIcon;

    [SerializeField]
    private GameObject targetEffect;
    public override void Init()
    {
        id = 1005;
        base.Init();
        SetImage(whiteNamo,  whiteRightHand, whiteLeftHand, blackNamo, blackRightHand, blackLeftHand);


        SetHandEffect(effect,true,505);

        if (Skill1()) updateOperate.Add(new NamoReaperSkill1(this, this));
        if (Skill2()) takeDamageOperate.Add(new SkillBase(this,this, reaperParriEffect, 1,addDis:100));
        if (Skill3()) deadOperate.Add(new NamoReaperSkill3(this, this, DeadEffect));
        takeDamageOperate.Add(new SkillBase(this,this, ParriCheck));

        //updateOperate.Add(new FighterSkill2(this, this));

        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        updateOperate.Add(new NamoFindEnemy(this, this));
        updateOperate.Add(new NamoNormalAttack(this, this, "Reaper_Attack"));
    }

    public void BaseHandAttack()
    {
        GameObject G = SummonAttackObj(attackObj);
        AttObject att = G.GetComponent<AttObject>();
        AttObject attObject = new AttThrowObjectBuilder().
        SetMyNamo(this).
        SetMyTeam(GetMyTeam()).
        SetAttType(AttType.Melee).
        SetPersent(100).
        SetAttObject(att).
        SetSpeed(0).
        SetMeetDestroy(false).
        SetSize(Vector2.one * 1.3f  * GetSize()).
        SetHitEffect(effect, false).
        SetSoundEffect(505).
        SetPosition(GetMyRightHand().position).
        SetLife(0.1f).
        Build();

        AttackObjChain(new AttObjectChainData()
        {
            myNamo = this,
            attObject = attObject,
            attType = AttType.Melee,
            isInjection = false,
            isCopy = false
        });
    }

    public void CreateAttObj()
    {
        GameObject G = SummonAttackObj(attackObj);
        AttThrowObject att = G.transform.GetComponent<AttThrowObject>();

        att.SetDefault(this, 2, GetMyTeam(), null, transform.position, speed: 3,persent:GetSkillFactorSkill1(0)*GetSkillDamagePersent(0));
        att.SetSoundEffect(505);
        att.meetDestroy = false;
        att.transform.rotation = transform.rotation;
        att.transform.localScale = Vector3.one*2;
        att.GetComponent<BoxCollider2D>().size = new Vector2(0.64f, 0.64f);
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
    public void ParriCheck()
    {
        if (IsState<ScareParriBuf>())
        {
            GameObject G = SummonAttackObj(attackObj2);
            AttThrowObject att = G.transform.GetComponent<AttThrowObject>();

            att.SetDefault(this, 5, GetMyTeam(), null, transform.position, speed: 3,persent:0);
            att.meetDestroy = true;
            att.SetAttackDebuf(()=>new ScareBuf(this,2),scareIcon); 

            att.SetSprite(null);

            AttackObjChain(new AttObjectChainData()
            {
                myNamo = this,
                attObject = att,
                attType = AttType.Throw,
                isInjection = false,
                isCopy = false
            });

            if(hitEnemyRecent==null)return;
            G.transform.position = transform.position;
            Vector3 quaternionToTarget = Quaternion.Euler(0, 0, 1) * (hitEnemyRecent.transform.position-G.transform.position);
            Quaternion targetRotation = Quaternion.LookRotation(forward: Vector3.forward, upwards: quaternionToTarget);
            G.transform.rotation = targetRotation;

            GameObject G2 = SummonAttackObj(targetEffect);
            G2.GetComponent<EffectPosTarget>().target = G.transform;
        }
    }
    public void reaperParriEffect()
    {
        GameObject G = SummonAttackObj(reaperParri);
        G.transform.position = transform.position;

        AddState(new ScareParriBuf(this,GetSkillFactorSkill2(0)),icon);
        G.GetComponent<EffectPosTarget>().target = this.GetMyTransform();
    }
}

public class ScareParriBuf : BufBase
{
    public ScareParriBuf(Namo namo, float time) : base(namo, time){}
    public override void Init()
    {}
}