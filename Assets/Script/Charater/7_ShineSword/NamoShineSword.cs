using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NamoShineSword : Namo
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
    private Sprite WhiteRightSwing;
    [SerializeField]
    private Sprite BlackRightSwing;

    [SerializeField]
    private GameObject SkillEffect1;
    [SerializeField]
    private Sprite[] skillIcon;

    [SerializeField]
    private GameObject attackObj;
    [SerializeField]
    private Sprite attackObjSprite;

    public override void Init()
    {
        id = 1007;
        base.Init();
        SetImage(whiteNamo, whiteRightHand, whiteLeftHand, blackNamo,  blackRightHand, blackLeftHand);


        //SetHandEffect(effect, true, 508);
        //updateOperate.Add(new FighterSkill(this, this, effect));
        //updateOperate.Add(new FighterSkill2(this, this));

        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        updateOperate.Add(new NamoShineNormalAttack(this, this, "ShineSword_Attack", "ShineSword_BigAttack",SkillEffect1));
        updateOperate.Add(new NamoFindEnemy(this, this));
        if (Skill2()) hitEnemyOperate.Add(new NamoShineSkill2(this, this, skillIcon));
        if (Skill3()) hitEnemyOperate.Add(new NamoShineSkill3(this, this));
    }
    public void PlaySoundEffect()
    {
        EventBroadcaster.Broadcast(new PlaySFX(508, transform.position));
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
        SetSize(Vector2.one * 0.5f  * GetSize()).
        SetHitEffect(effect, false).
        SetSoundEffect(508).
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

    public void BaseHandAttackBig()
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
        SetSize(Vector2.one * 0.8f  * GetSize()).
        SetHitEffect(effect, false).
        SetSoundEffect(508).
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

        att.SetDefault(this, 4, GetMyTeam(), attackObjSprite, transform.position, speed: 3, persent: GetSkillFactorSkill3(0) * GetSkillDamagePersent(2));
        att.meetDestroy = false;
        att.transform.rotation = transform.rotation;
        att.transform.localScale = Vector3.one;
        att.GetComponent<TrailRenderer>().startColor = Color.blue;
        att.GetComponent<TrailRenderer>().endColor = Color.blue;
        att.GetComponent<BoxCollider2D>().size = new Vector2(1.28f, 0.48f);
        OnCreateAttObjSkill.OnNext(att);
        EventBroadcaster.Broadcast(new PlaySFX(508, transform.position));

        AttackObjChain(new AttObjectChainData()
        {
            myNamo = this,
            attObject = att,
            attType = AttType.Throw,
            isInjection = false,
            isCopy = false
        });
    }


    public void SetSwing(int t)
    {
        if(t == 1)
        {
            PlaySoundEffect();
            if(GetMyTeam() == Team.White)
                GetMyRightHand().GetComponent<SpriteRenderer>().sprite = WhiteRightSwing;
            else
                GetMyRightHand().GetComponent<SpriteRenderer>().sprite = BlackRightSwing;
        }
        else
        {
            if (GetMyTeam() == Team.White)
                GetMyRightHand().GetComponent<SpriteRenderer>().sprite = whiteRightHand;
            else
                GetMyRightHand().GetComponent<SpriteRenderer>().sprite = blackRightHand;
        }
    }
}