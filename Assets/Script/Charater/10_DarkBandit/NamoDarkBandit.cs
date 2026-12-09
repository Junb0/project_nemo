using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NamoDarkBandit : Namo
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
    private GameObject hideEffect;
    [SerializeField]
    private GameObject attackObj;


    private int count = 0;
    public override void Init()
    {
        id = 1010;
        base.Init();
        SetImage(whiteNamo, whiteRightHand, whiteLeftHand, blackNamo, blackRightHand, blackLeftHand);

        count = 0;

        SetHandEffect(effect, true, 524);
        //updateOperate.Add(new FighterSkill(this, this, effect));
        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        updateOperate.Add(new NamoFindEnemy(this, this));
        updateOperate.Add(new NamoNormalAttack(this, this, "DarkBanditAttack"));
        if (Skill1()) updateOperate.Add(new SkillBase(this, this, DarkSkill1, 0, addDis: 1.5f));
        if (Skill2()) updateOperate.Add(new SkillBase(this, this, null, 1, animation: "DarkBanditSkill2"));
        if (Skill3()) updateOperate.Add(new NamoDarkBanditSkill3(this, this, DarkSkill3));
    }
    public void DarkSkill1()
    {
        AddState(new ShadowBuf(this,GetSkillFactorSkill1(0)));
        GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f,0.5f);
        AddTimer(GetSkillFactorSkill1(0), () => { GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 1f); });
    }
    public void CreateRightHandAttack()
    {
        GameObject G = SummonAttackObj(attackObj);
        AttObject att = G.GetComponent<AttObject>();
            AttObject attObject = new AttThrowObjectBuilder().
            SetMyNamo(this).
            SetMyTeam(GetMyTeam()).
            SetPersent(50).
            SetAttObject(att).
            SetAttType(AttType.Melee).
            SetSpeed(0).
            SetMeetDestroy(false).
            SetSize(Vector2.right*0.08f + Vector2.up*0.48f).
            SetHitEffect(effect, true).
            SetSoundEffect(524).
            SetRotation(GetMyRightHand().rotation).
            SetKnockPower(3).
            SetPosition(GetMyRightHand().position).
            SetLife(0.1f).
            Build();

        AttackObjChain(new AttObjectChainData()
        {
            myNamo = this,
            attObject = att,
            attType = AttType.Melee,
            isInjection = false,
            isCopy = false
        });

        if(count<50)
        {
            count++;
            StatAdd(new modifierStat()            
            {
                statType = NamoStat.StatType.Damage,
                type = NamoStat.ModifierType.Additive,
                value = 0.01f,
                layer = StatLayer.FinalMultiply,
            });
        }
    }

    public void CreateRightHandAttackSkill2()
    {
        GameObject G = SummonAttackObj(attackObj);
        AttObject att = G.GetComponent<AttObject>();
            AttObject attObject = new AttThrowObjectBuilder().
            SetMyNamo(this).
            SetMyTeam(GetMyTeam()).
            SetPersent(GetSkillFactorSkill2(0)*GetSkillDamagePersent(1)).
            SetAttObject(att).
            SetSpeed(0).
            SetMeetDestroy(false).
            SetAttType(AttType.Melee).
            SetSize(Vector2.right*0.08f + Vector2.up*0.48f).
            SetHitEffect(effect, true).
            SetSoundEffect(524).
            SetRotation(GetMyRightHand().rotation).
            SetKnockPower(3).
            SetPosition(GetMyRightHand().position).
            SetLife(0.1f).
            Build();

        AttackObjChain(new AttObjectChainData()
        {
            myNamo = this,
            attObject = att,
            attType = AttType.Melee,
            isInjection = false,
            isCopy = false
        });
    }    
    public void DarkSkill3()
    {
        AddState(new HideBuf(this, GetSkillFactorSkill3(0)));
        AddState(new FinalDamageBuff(this, GetSkillFactorSkill3(0),0.5f));
        GameObject G = BattlePullingManager.InstantiatePulling(hideEffect, GetMyTransform());
        G.transform.position = GetMyTransform().position;
    }
}