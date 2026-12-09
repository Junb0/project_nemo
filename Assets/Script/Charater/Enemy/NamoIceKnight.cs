using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NamoIceKnight  : EnemyNamo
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
        id = 2013;
        base.Init();
        SetImage(whiteNamo, whiteRightHand, whiteLeftHand, blackNamo, blackRightHand, blackLeftHand);

        skillSetCoolTime1 = 16;
        skillSetCoolTime2 = 4;
        skillSetCoolTime3 = 10;
        
        skill1Factor = new float[3]{100,100,100};
        skill2Factor = new float[3]{100,100,100};
        skill3Factor = new float[3]{100,100,100};

        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        //updateOperate.Add(new SkillBase(this, this, null,  0, animation: "NamoAncientWeaponSkill1"));

        updateOperate.Add(new NamoFindEnemy(this, this));
        updateOperate.Add(new NamoNormalAttack(this, this,"IceKnightAttack"));
        if(Skill1()) updateOperate.Add(new SkillBase(this, this, null, 0,animation:"IceKnightSkill"));
    }

    public void StartSwordEffect()
    {
        foreach (ParticleSystem ps in partEffect)
        {
            ps.Play();
        }
    }

    public void CreateRightHandAttack2()
    {
        GameObject G = SummonAttackObj(attackObj);
        AttObject att = G.GetComponent<AttObject>();
        AttObject attObject = new AttThrowObjectBuilder().
        SetMyNamo(this).
        SetMyTeam(GetMyTeam()).
        SetPersent(300).
        SetAttObject(att).
        SetSpeed(0).
        SetAttType(AttType.Melee).
        SetMeetDestroy(false).
        SetSize((Vector2.right * 1.5f + Vector2.up * 1.2f) * GetSize()).
        SetOffset((Vector2.right * 0f + Vector2.up * 0.7f) * GetSize()).
        SetHitEffect(hitEffect, true).
        SetSoundEffect(524).
        SetKnockPower(30).
        SetPosition(transform.position).
        SetRotation(this.transform.rotation).
        SetDebuf(()=>new DebufMoveSpeedBuf(this,4,-1f)).
        SetLife(0.1f).
        Build();

        AddState(new moveSpeedBuf(this, 4f, 2));
    }
    public void Explode()
    {
            GameObject G = BattlePullingManager.InstantiatePulling(attackObjExplode);
            AttExplodeObject att = G.transform.GetComponent<AttExplodeObject>();

            att.SetDefault(this, 0, this.GetMyTeam(),  attackObjSprite, this.transform.position + this.transform.up * 1f, speed: 0, persent: 20);
            att.meetDestroy = false;
            att.transform.rotation = this.transform.rotation;

            att.GetComponent<TrailRenderer>().startColor = Color.blue;
            att.GetComponent<TrailRenderer>().endColor = Color.white;
            att.SetAnimation("BigExplode");
    }

    


}
