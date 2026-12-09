using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;

public class BigMagicNamo : Namo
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
    private Sprite skillAttackSprite;
    [SerializeField]
    private Sprite BigExplodeSprite;
    [SerializeField]
    private BigMagicOrb bigMagicOrbPrefab;
    [SerializeField]
    private BigMagicEffect bigMagicEffect;
    private List<BigMagicOrb> attObjects;


    public override void Init()
    {
        id = 1039;
        base.Init();
        attObjects = new List<BigMagicOrb>(); 
        SetImage(whiteNamo, whiteRightHand, whiteLeftHand, blackNamo, blackRightHand, blackLeftHand);


        if (Skill1()) updateOperate.Add(new SkillBase(this,this, OnSkill1, 0, addDis:100));
        if (Skill2()) updateOperate.Add(new SkillBase(this,this, () => {
            for(int i=0;i< GetSkillFactorSkill2(0);i++)
            {
                BigMagicOrb orb = Instantiate(bigMagicOrbPrefab, transform);
                orb.Init(this);
                attObjects.Add(orb);
            }
        }, 1));
        if (Skill3()) startNormalAttackOperate.Add(new SkillBase(this, this, OnSkill3, 2));

        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        updateOperate.Add(new NamoFindEnemy(this, this));
        updateOperate.Add(new NamoNormalAttack(this, this, "BigMagicAttack"));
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
        att.SetHitEffect(attackEffect, true, 504);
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
    public void OnSkill1()
    {
        BigMagicOrb orb = Instantiate(bigMagicOrbPrefab, transform);
        orb.Init(this);
        attObjects.Add(orb);
        if(attObjects.Count >= 5)
        {
            foreach(var e in attObjects)
            {
                e.Update();
            }
            foreach(var o in attObjects)
            {
                o.AttackStart();
            }
            attObjects.Clear();
        }
    }
    public void CreateExplodeObj(Vector2 attObjPos, float Damage = 100)
    {
        //if (!gameObject.activeSelf) return;

        GameObject G = SummonAttackObj(attackObjExplode);
        AttExplodeObject att = G.transform.GetComponent<AttExplodeObject>();

        att.SetDefault(this, 0, GetMyTeam(), attackObjSprite, attObjPos, speed: 0, persent: 50);
        att.meetDestroy = false;
        att.transform.rotation = transform.rotation;

        att.GetComponent<TrailRenderer>().startColor = Color.blue;
        att.GetComponent<TrailRenderer>().endColor = Color.white;
        att.SetAnimation("ExplodeAnimator");
        att.SetHitEffect(attackEffect, true);

        AttackObjChain(new AttObjectChainData()
        {
            myNamo = this,
            attObject = att,
            attType = AttType.Explode,
            isInjection = false,
            isCopy = false
        });
    }
    public void CreateSkill1(Transform pos)
    {
        GameObject G = SummonAttackObj(attackObj);
        AttThrowObject att = G.transform.GetComponent<AttThrowObject>();

        att.SetDefault(this, 1, GetMyTeam(), skillAttackSprite, pos.position, speed: 3, persent: GetSkillFactorSkill1(1) * GetSkillDamagePersent(0));
        att.meetDestroy = true;

        Quaternion rot = Quaternion.LookRotation(Vector3.forward, targetPos - pos.position);
        
        att.transform.rotation = rot;
        att.transform.localScale = Vector3.one;
        att.GetComponent<TrailRenderer>().startColor = Color.blue;
        att.GetComponent<TrailRenderer>().endColor = Color.white;

        att.AddEventDead(CreateExplodeObjSkill1);
        att.SetHitEffect(attackEffect, true, 504);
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
    public void CreateExplodeObjSkill1(Vector2 attObjPos, float Damage = 100)
    {
        //if (!gameObject.activeSelf) return;

        GameObject G = SummonAttackObj(attackObjExplode);
        AttExplodeObject att = G.transform.GetComponent<AttExplodeObject>();

        att.SetDefault(this, 0, GetMyTeam(), attackObjSprite, attObjPos, speed: 0, persent: GetSkillFactorSkill1(2) * GetSkillDamagePersent(0));
        att.meetDestroy = false;
        att.transform.rotation = transform.rotation;

        att.GetComponent<TrailRenderer>().startColor = Color.blue;
        att.GetComponent<TrailRenderer>().endColor = Color.white;
        att.SetAnimation("ExplodeAnimator");
        att.SetHitEffect(attackEffect, true);

        AttackObjChain(new AttObjectChainData()
        {
            myNamo = this,
            attObject = att,
            attType = AttType.Explode,
            isInjection = false,
            isCopy = false
        });
    }
    public void OnSkill3()
    {
        BigMagicEffect effect = Instantiate(bigMagicEffect, targetPos, Quaternion.identity);
        effect.Init(this);
    }
    public void BigExplode(Vector3 pos)
    {
        GameObject G = SummonAttackObj(attackObjExplode);
        AttExplodeObject att = G.transform.GetComponent<AttExplodeObject>();

        att.SetDefault(this, 0, GetMyTeam(), BigExplodeSprite, pos, speed: 0, persent: GetSkillFactorSkill3(0)*GetSkillDamagePersent(2));
        att.meetDestroy = false;
        att.transform.rotation = transform.rotation;
        att.transform.localScale = Vector3.one * 1.5f * GetSize();

        att.GetComponent<TrailRenderer>().startColor = Color.red;
        att.GetComponent<TrailRenderer>().endColor = Color.white;
        att.SetAnimation("BigBigExplode");
        att.SetHitEffect(effect, false, 521);
        att.hitNamo.Subscribe((namo) =>
        {
            OnSkill1();
        });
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
