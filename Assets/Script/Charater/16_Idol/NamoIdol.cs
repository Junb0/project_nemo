using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NamoIdol : Namo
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
    [SerializeField] private GameObject attackEffect;
    [SerializeField] private GameObject attackEffect2;
    [SerializeField]
    private GameObject starAttackObj;

    [SerializeField]private GameObject SongBuff;

    public override void Init()
    {
        id = 1016;

        base.Init();
        SetImage(whiteNamo, whiteRightHand, whiteLeftHand, blackNamo, blackRightHand, blackLeftHand);


        SetHandEffect(effect, true);
        //updateOperate.Add(new FighterSkill(this, this, effect));
        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        updateOperate.Add(new NamoFindEnemy(this, this));
        updateOperate.Add(new NamoNormalAttack(this, this, "IdolAttack"));

        if(Skill1()) updateOperate.Add(new SkillBase(this, this, null, 0,animation:"IdolAttackSkill1"));
        //if(Skill1()) updateOperate.Add(new SkillBase(this, this, null, 12,0,animation:"NamoPsychicSkill1"));
        if(Skill2()) updateOperate.Add(new SkillBase(this, this, StarAttackSummon, 1));
        if(Skill3()) updateOperate.Add(new SkillBase(this, this, CreateSong, 2));
    }
    public void CreateAttObj()
    {
        GameObject G = SummonAttackObj(attackObj);
        AttThrowObject att = G.transform.GetComponent<AttThrowObject>();

        att.SetDefault(this, 0.5f, GetMyTeam(), null, transform.position, speed: 3, persent: 60);
        att.meetDestroy = false;
        att.SetLife(1f);
        att.transform.rotation = transform.rotation;
        att.GetComponent<TrailRenderer>().startColor = Color.clear;
        att.GetComponent<TrailRenderer>().endColor = Color.clear;
        att.SetHitEffect(effect,true,525);
        G = SummonAttackObj(attackEffect);
        G.GetComponent<EffectPosTarget>().target = att.transform;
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
    public void AttSkill1()
    {
        for(int i=0;i<3;i++)
        {
            GameObject G = SummonAttackObj(attackObj);
            AttThrowObject att = G.transform.GetComponent<AttThrowObject>();

            att.SetDefault(this, 0.5f, GetMyTeam(), null, transform.position, speed: 3);
            att.meetDestroy = false;
            att.SetLife(1f);
            att.transform.rotation = transform.rotation * Quaternion.Euler(0, 0, 30 * (i - 1));
            att.GetComponent<TrailRenderer>().startColor = Color.clear;
            att.GetComponent<TrailRenderer>().endColor = Color.clear;
        att.SetHitEffect(effect,true,525);

            G = SummonAttackObj(attackEffect);
            G.GetComponent<EffectPosTarget>().target = att.transform;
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
    }
    public void StarAttackSummon()
    {
        GameObject G = SummonAttackObj(starAttackObj);
        G.transform.position = transform.position;
        G.GetComponent<Animator>().Play("IdolStarAttack", 0, 0);
        for (int i = 0; i < 5; i++)
        {
            AttThrowObject att = G.transform.GetChild(i).GetComponent<AttThrowObject>();

            att.SetDefault(this, 0.5f, GetMyTeam(), null, transform.position, persent: GetSkillFactorSkill2(0) * GetSkillDamagePersent(1));
            att.meetDestroy = false;
            att.SetLife(4f);
            att.transform.rotation = transform.rotation * Quaternion.Euler(0, 0, 72 * i);
            att.GetComponent<TrailRenderer>().startColor = Color.clear;
            att.GetComponent<TrailRenderer>().endColor = Color.clear;
            att.SetHitEffect(effect, true, 525);

            GameObject G2 = SummonAttackObj(attackEffect2);
            G2.GetComponent<EffectPosTarget>().target = att.transform;

            AttackObjChain(new AttObjectChainData()
            {
                myNamo = this,
                attObject = att,
                attType = AttType.Throw,
                isInjection = false,
                isCopy = false
            });

        }
        G.transform.localScale = Vector3.one * 2 * GetSize();

    }
    public void CreateSong()
    {
        GameObject G = SummonAttackObj(SongBuff);
        G.transform.position = transform.position;
        G.GetComponent<AttThrowObject>().SetMyNamo(this); 
        G.GetComponent<NamoIdolBuff>().type = GetSkillFactorSkill3(0)/100f;
    }
}