using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class NineTailNemo : Namo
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
    private GameObject effecthit;
    [SerializeField]
    private GameObject effecthitblack;
    [SerializeField]
    private Sprite icon;

    [SerializeField]
    private GameObject attackObj;
    [SerializeField]
    private Sprite attackObjSprite;
    [SerializeField]
    private GameObject hitEffect;
    [SerializeField]
    private GameObject GasGuardObj;
    [SerializeField]
    private Sprite skill1ObjSprite;
    [SerializeField]
    private GameObject healAttObject;


    private bool skill3On = false;
    private int healCount = 0;
    public override void Init()
    {
        id = 1038;
        base.Init();
        SetImage(whiteNamo, whiteRightHand, whiteLeftHand, blackNamo, blackRightHand, blackLeftHand);

        if (GetMyTeam() == Team.Black)
            SetHandEffect(effecthitblack, true, 525);
        else SetHandEffect(effecthit, true, 525);
        if (Skill1()) updateOperate.Add(new SkillBase(this, this, null, 0,"NineTailSkill1"));
        if (Skill2()) updateOperate.Add(new SkillBase(this, this, OnSkill2, 1));
        //if (Skill3()) updateOperate.Add(new SkillBase(this, this, OnSkill3,2));

        healCount = 0;

        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        updateOperate.Add(new NamoFindEnemy(this, this));
        updateOperate.Add(new NamoNormalAttack(this, this, "NineTailAttack"));

    }
    public void OnSkill3()
    {
        skill3On = true;
    }
    public void createAttackObj()
    {
        healCount++;
        if(healCount>=4 && Skill3())
        {
            OnSkill3();
            healCount = 0;
        }
        if (skill3On == false)
        {
            GameObject G = SummonAttackObj(attackObj);
            AttThrowObject att = G.transform.GetComponent<AttThrowObject>();
            AttObject attObject = new AttThrowObjectBuilder().
                SetMyNamo(this).
                SetMyTeam(GetMyTeam()).
                SetPersent(100).
                SetAttObject(att as AttThrowObject).
                SetSpeed(3).
                SetMeetDestroy(true).
                SetSprite(attackObjSprite).
                SetHitEffect(hitEffect, false).
                SetSoundEffect(525).
                SetRotation(transform.rotation).
                SetPosition(transform.position).
                Build();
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
        else
        {
            GameObject G = SummonAttackObj(healAttObject);
            AttThrowObject att = G.transform.GetComponent<AttThrowObject>();
            AttObject attObject = new AttThrowObjectBuilder().
                SetMyNamo(this).
                SetMyTeam(GetMyTeam()).
                SetPersent(100).
                SetAttObject(att as AttThrowObject).
                SetSpeed(3).
                SetMeetDestroy(true).
                SetSprite(attackObjSprite).
                SetScale(GetSize()*2*Vector2.one).
                SetHitEffect(hitEffect, false).
                SetSoundEffect(525).
                SetRotation(transform.rotation).
                SetPosition(transform.position).
                Build();
            OnCreateAttObj.OnNext(att);
            skill3On = false;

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

    public void createAttackObjSkill1()
    {
        GameObject G = SummonAttackObj(attackObj);
        AttThrowObject att = G.transform.GetComponent<AttThrowObject>();
        AttObject attObject = new AttThrowObjectBuilder().
            SetMyNamo(this).
            SetMyTeam(GetMyTeam()).
            SetPersent(GetSkillFactorSkill1(0)).
            SetAttObject(att as AttThrowObject).
            SetSpeed(3).
            SetMeetDestroy(false).
            SetSprite(skill1ObjSprite).
            SetHitEffect(hitEffect, false).
            SetSoundEffect(525).
            SetScale(GetSize() * Vector2.one * 2).
            SetRotation(transform.rotation).
            SetPosition(transform.position).
            SetDebuf(()=>new LoveBuf(this, GetSkillFactorSkill1(1), this), skill1ObjSprite).
            Build();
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
    public void OnSkill2()
    {
        GameObject G = SummonAttackObj(GasGuardObj);
        G.transform.position = transform.position;
        G.GetComponent<AttObject>().SetMyNamo(this);
        G.GetComponent<NamoNineTailGuard>().SetLife(GetSkillFactorSkill2(0));
    }
}
