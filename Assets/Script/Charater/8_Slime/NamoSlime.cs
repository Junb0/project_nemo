using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class NamoSlime : Namo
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
    private GameObject effectblack;
    [SerializeField]
    private GameObject explodeObj;
    [SerializeField]
    private GameObject DeadObj;

    [SerializeField]
    private GameObject namoSlime;
    [SerializeField]
    private GameObject attackObj;

    [SerializeField]
    private Sprite slow;
    public override void Init()
    {

        id = 1008;
        base.Init();
        SetImage(whiteNamo, whiteRightHand, whiteLeftHand, blackNamo, blackRightHand, blackLeftHand);


        if (GetMyTeam() == Team.White)SetHandEffect(effect, true,509);
        else SetHandEffect(effectblack, true,509);
        //updateOperate.Add(new FighterSkill(this, this, effect));
        //updateOperate.Add(new FighterSkill2(this, this));

        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        updateOperate.Add(new NamoNormalAttack(this, this, "Namo_Punch"));
        updateOperate.Add(new NamoFindEnemy(this, this));
        if (Skill1()) deadOperate.Add(new NamoSlimeSkill1(this, this, CreateMe));
        if (Skill2()) hitEnemyOperate.Add(new NamoSlimeSkill2(this, this));
        if (Skill3()) deadOperate.Add(new NamoSlimeSkill3(this, this, CreateDead));
    }
    public void CreateExplode()
    {
        AttExplodeObject g = SummonAttackObj(explodeObj).GetComponent<AttExplodeObject>();
        g.SetDefault(this, 5, GetMyTeam(), null, transform.position, GetSkillFactorSkill2(0) * GetSkillDamagePersent(1));
        g.SetHitEffect(effect, true);
        EventBroadcaster.Broadcast(new PlaySFX(510, transform.position));

        AttackObjChain(new AttObjectChainData()
        {
            myNamo = this,
            attObject = g,
            attType = AttType.Explode,
            isInjection = false,
            isCopy = false
        });
    }
    public void BaseHandAttack()
    {
        GameObject G = SummonAttackObj(attackObj);
        AttObject att = G.GetComponent<AttObject>();
        AttObject attObject = new AttThrowObjectBuilder().
        SetMyNamo(this).
        SetAttType(AttType.Melee).
        SetMyTeam(GetMyTeam()).
        SetPersent(100).
        SetAttObject(att).
        SetSpeed(0).
        SetMeetDestroy(false).
        SetSize(Vector2.one * 0.16f * GetSize()).
        SetHitEffect(effect, false).
        SetSoundEffect(501).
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
    public void StartSize()
    {
        transform.DOScale(Vector3.one * 3 *GetSize(), 2).OnComplete(() =>
        {
            transform.DOScale(Vector3.one * GetSize(), 0.33f);
        });
    }
    public void CreateDead()
    {
        AttExplodeObject g = SummonAttackObj(DeadObj).GetComponent<AttExplodeObject>();
        g.SetDefault(this, 0, GetMyTeam(), null, transform.position, GetSkillFactorSkill3(0) * GetSkillDamagePersent(2), life: GetSkillFactorSkill3(0));
        g.SetAttackDebuf(() => new DebufMoveSpeedBuf(this, 2, 0.8f), slow);

    }
    public void CreateMe()
    {
        for(int i = 0; i < 4; i++)
        {



        NemoInfoDatabase.NemoStatData data = GetStatData();
        data.hp *= GetSkillFactorSkill1(0)/100;
        data.damage *= GetSkillFactorSkill1(0)/100;

        StageBinder.namoDeckCreate.Spawn(id, transform.position+Vector3.right*Random.Range(-0.1f,0.1f)+Vector3.up*Random.Range(-0.1f,0.1f)
        ,data,plusStatData,false,false,true,GetMyTeam());
        }
    }
}
