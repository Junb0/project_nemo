using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MagicNamo : Namo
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
    private GameObject attackEffect;
    [SerializeField]
    private GameObject attackObjExplode;
    [SerializeField]
    private Sprite attackObjSprite;
    [SerializeField]
    private GameObject Magicaleffect;

    [SerializeField]
    private Sprite[] icon;
    [SerializeField]
    private GameObject Magicaleffect2;

    private List<AttObject> attObjects;

    public override void Init()
    {
        id = 1003;
        base.Init();
        SetImage(whiteNamo, whiteRightHand, whiteLeftHand, blackNamo, blackRightHand, blackLeftHand);


        if (Skill1()) updateOperate.Add(new MagicNamoSkill1(this, this, effect, Magicaleffect));
        if (Skill2()) updateOperate.Add(new MagicNamoSkill2(this, this));
        if (Skill3()) startNormalAttackOperate.Add(new MagicNamoSkill3(this, this,icon, Magicaleffect2));

        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        updateOperate.Add(new NamoFindEnemy(this, this));
        updateOperate.Add(new NamoNormalAttack(this, this, "Namo_MagicAttack"));
    }
    public override void Update()
    {
        base.Update();
    }
    public void CreateAttObj()
    {
        GameObject G = SummonAttackObj(attackObj);
        AttThrowObject att = G.transform.GetComponent<AttThrowObject>();

        att.SetDefault(this, 1, GetMyTeam(), attackObjSprite, transform.position, speed: 3, persent: 70);
        att.meetDestroy = true;
        att.transform.rotation = transform.rotation;
        att.transform.localScale = Vector3.one;
        att.GetComponent<TrailRenderer>().startColor = Color.blue;
        att.GetComponent<TrailRenderer>().endColor = Color.white;

        att.AddEventDead(CreateExplodeObj);
        att.SetHitEffect(attackEffect,true,504);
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

    public void CreateAttObjSkill2()
    {
        GameObject G = SummonAttackObj(attackObj);
        AttThrowObject att = G.transform.GetComponent<AttThrowObject>();

        att.SetDefault(this, 1, GetMyTeam(), attackObjSprite, transform.position, speed: 1.5f);
        att.meetDestroy = true;
        att.transform.rotation = transform.rotation;
        att.transform.localScale = Vector3.one * 1.5f;
        att.GetComponent<TrailRenderer>().startColor = Color.blue;
        att.GetComponent<TrailRenderer>().endColor = Color.white;

        att.AddEventDead(CreateExplodeObj);
        att.AddEventDead(CreateAttObjSkill2Particle);

        att.SetHitEffect(attackEffect,true,504);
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
    public void CreateAttObjSkill2Particle(Vector2 attObjPos, float persent)
    {
        for (int i = 0; i < 6; i++)
        {
            GameObject G = SummonAttackObj(attackObj);
            AttThrowObject att = G.transform.GetComponent<AttThrowObject>();

            att.SetDefault(this, 1, GetMyTeam(), attackObjSprite, attObjPos, speed: 1.5f,persent: GetSkillFactorSkill2(0)*GetSkillDamagePersent(1)*persent/100);
            att.meetDestroy = true;
            att.transform.rotation = transform.rotation;
            att.transform.Rotate(Vector3.forward * (i * 60));
            att.transform.localScale = Vector3.one * 1;
            att.GetComponent<TrailRenderer>().startColor = Color.blue;
            att.GetComponent<TrailRenderer>().endColor = Color.white;

            att.AddEventDead(CreateExplodeObj);
        att.SetHitEffect(attackEffect,true,504);
        //OnCreateAttObjSkill.OnNext(att);
            AttackObjChain(new AttObjectChainData()
            {
                myNamo = this,
                attObject = att,
                attType = AttType.Throw,
                isInjection = false,
                isCopy = false
        });
        }
    }
    public void CreateAttObjSkill1()
    {
        GameObject G = SummonAttackObj(attackObj);
        AttThrowObject att = G.transform.GetComponent<AttThrowObject>();

        att.SetDefault(this, 1, GetMyTeam(), attackObjSprite, transform.position, speed: 1.5f,persent: GetSkillFactorSkill1(0)*GetSkillDamagePersent(0));
        att.meetDestroy = true;
        att.transform.rotation = transform.rotation;
        att.transform.localScale = Vector3.one*2;
        att.GetComponent<TrailRenderer>().startColor = Color.blue;
        att.GetComponent<TrailRenderer>().endColor = Color.white;

        att.AddEventDead(CreateExplodeObjSkill1);
        att.SetHitEffect(attackEffect,true,504);

        AttackObjChain(new AttObjectChainData()
        {
            myNamo = this,
            attObject = att,
            attType = AttType.Throw,
            isInjection = false,
            isCopy = false
        });

        OnCreateAttObjSkill.OnNext(att);
    }
    public void CreateExplodeObjSkill1(Vector2 attObjPos, float persent)
    {
        //if (!gameObject.activeSelf) return;

        GameObject G = SummonAttackObj(attackObjExplode);
        AttExplodeObject att = G.transform.GetComponent<AttExplodeObject>();

        att.SetDefault(this, 10, GetMyTeam(),  attackObjSprite, attObjPos, speed: 0, persent: GetSkillFactorSkill1(0)*GetSkillDamagePersent(0)*persent/100);
        att.meetDestroy = false;
        att.transform.rotation = transform.rotation;

        att.GetComponent<TrailRenderer>().startColor = Color.blue;
        att.GetComponent<TrailRenderer>().endColor = Color.white;
        att.SetAnimation("BigExplode");
        att.SetHitEffect(attackEffect,true);

        AttackObjChain(new AttObjectChainData()
        {
            myNamo = this,
            attObject = att,
            attType = AttType.Explode,
            isInjection = false,
            isCopy = false
        });
    }

    public void CreateExplodeObj(Vector2 attObjPos, float Damage = 100)
    {
        //if (!gameObject.activeSelf) return;

        GameObject G = SummonAttackObj(attackObjExplode);
        AttExplodeObject att = G.transform.GetComponent<AttExplodeObject>();

        att.SetDefault(this, 0, GetMyTeam(),  attackObjSprite, attObjPos, speed: 0, persent: 50);
        att.meetDestroy = false;
        att.transform.rotation = transform.rotation;

        att.GetComponent<TrailRenderer>().startColor = Color.blue;
        att.GetComponent<TrailRenderer>().endColor = Color.white;
        att.SetAnimation("ExplodeAnimator");
        att.SetHitEffect(attackEffect,true);

        AttackObjChain(new AttObjectChainData()
        {
            myNamo = this,
            attObject = att,
            attType = AttType.Explode,
            isInjection = false,
            isCopy = false
        });
    }
}
