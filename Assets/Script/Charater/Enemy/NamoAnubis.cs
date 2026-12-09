using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
public class NamoAnubis  : EnemyNamo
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
    private GameObject hitEffect;

    [SerializeField]
    private ParticleSystem[] partEffect;
    [SerializeField]
    
    private GameObject attackObjExplode;
    [SerializeField]
    private ParticleSystem guardEffect;

    public override void Init()
    {
        id = 2011;
        base.Init();
        SetImage(whiteNamo, whiteRightHand, whiteLeftHand, blackNamo, blackRightHand, blackLeftHand);

        skillSetCoolTime1 = 14;
        skillSetCoolTime2 = 2;
        skillSetCoolTime3 = 10;
        
        skill1Factor = new float[3]{100,100,100};
        skill2Factor = new float[3]{100,100,100};
        skill3Factor = new float[3]{100,100,100};

        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        //updateOperate.Add(new SkillBase(this, this, null,  0, animation: "NamoAncientWeaponSkill1"));

        updateOperate.Add(new NamoFindEnemy(this, this));
        updateOperate.Add(new NamoNormalAttack(this, this,"AnubisAttack"));
        if(Skill1()) updateOperate.Add(new SkillBase(this, this, null, 0,animation:"AnubisAttack 1"));
        if(Skill2()) updateOperate.Add(new SkillBase(this, this,StartSuperAttack, 1));
    }

    public void StartSwordEffect()
    {
        foreach (ParticleSystem ps in partEffect)
        {
            ps.Play();
        }
    }
    public void CreateRightHandAttack()
    {
        GameObject G = SummonAttackObj(attackObj);
        AttObject att = G.GetComponent<AttObject>();
            AttObject attObject = new AttThrowObjectBuilder().
            SetMyNamo(this).
            SetMyTeam(GetMyTeam()).
            SetPersent(100).
            SetAttObject(att).
            SetSpeed(0).
            SetMeetDestroy(false).
            SetSize((Vector2.right*0.08f + Vector2.up*0.48f) * GetSize()).
            SetOffset((Vector2.right * 0f + Vector2.up * 0f) * GetSize()).
            SetHitEffect(effect, true).
            SetSoundEffect(524).
            SetRotation(GetMyRightHand().rotation).
            SetKnockPower(3).
            SetPosition(GetMyRightHand().position).
            SetLife(0.1f).
            Build();
    }

    public void CreateSkillHandAttack()
    {
        GameObject G = SummonAttackObj(attackObj);
        AttObject att = G.GetComponent<AttObject>();
            AttObject attObject = new AttThrowObjectBuilder().
            SetMyNamo(this).
            SetMyTeam(GetMyTeam()).
            SetPersent(200).
            SetAttObject(att).
            SetSpeed(0).
            SetMeetDestroy(false).
            SetSize((Vector2.right * 2.7f + Vector2.up * 2.7f) * GetSize()).
            SetOffset((Vector2.right * 0f + Vector2.up * 0f) * GetSize()).
            SetHitEffect(effect, true).
            SetSoundEffect(524).
            SetRotation(transform.rotation).
            SetKnockPower(15).
            SetPosition(transform.position).
            SetLife(0.1f).
            Build();
    }
    public void StartSuperAttack()
    {

        GameObject G = BattlePullingManager.InstantiatePulling(AddressableLoader.Load<GameObject>("Nemo/AttackObj/AttackAnubisBlack"));
        AttThrowObject attObj = G.GetComponent<AttThrowObject>();
        AttObject attObject = new AttThrowObjectBuilder().
        SetMyNamo(this).
        SetMyTeam(GetMyTeam()).
        SetPersent(50).
        SetAttObject(attObj as AttThrowObject).
        SetSpeed(5).
        SetAirRes(0.03f).
        SetLife(1).
        SetMeetDestroy(false).
        SetPosition(GetTargetPos() + transform.right * 0.5f + transform.up * -0.5f).
        SetRotation(transform.rotation * Quaternion.Euler(0, 0, 45)).
        Build();
        G.transform.GetChild(0).GetComponent<SpriteRenderer>().color = Color.white - Color.black;
        G.transform.GetChild(0).GetComponent<SpriteRenderer>().DOColor(Color.white, 0.5f).onComplete += () =>
        {
            G.transform.GetChild(0).GetComponent<SpriteRenderer>().DOColor(Color.white - Color.black, 0.5f);
        };
        GameObject G2 = BattlePullingManager.InstantiatePulling(AddressableLoader.Load<GameObject>("Nemo/AttackObj/AttackAnubisBlack"));
        AttThrowObject attObj2 = G2.GetComponent<AttThrowObject>();
        AttObject attObject2 = new AttThrowObjectBuilder().
        SetMyNamo(this).
        SetMyTeam(GetMyTeam()).
        SetPersent(50).
        SetAttObject(attObj2 as AttThrowObject).
        SetSpeed(5).
        SetAirRes(0.03f).
        SetLife(1).
        SetMeetDestroy(false).
        SetPosition(GetTargetPos() + transform.right * -0.5f + transform.up * -0.5f).
        SetRotation(transform.rotation * Quaternion.Euler(0, 0, -45)).
        Build();
        G2.transform.GetChild(0).GetComponent<SpriteRenderer>().color = Color.white - Color.black;
        G2.transform.GetChild(0).GetComponent<SpriteRenderer>().DOColor(Color.white, 0.5f).onComplete += () =>
        {
            G2.transform.GetChild(0).GetComponent<SpriteRenderer>().DOColor(Color.white - Color.black, 0.5f);
        };
    }
    }
