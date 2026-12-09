using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NamoBlueDuelSword  : EnemyNamo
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
    private ParticleSystem[] swordEffect;
    [SerializeField]
    
    private GameObject attackObjExplode;
    [SerializeField]
    private ParticleSystem guardEffect;

    public override void Init()
    {
        id = 2002;
        base.Init();
        SetImage(whiteNamo, whiteRightHand, whiteLeftHand, blackNamo, blackRightHand, blackLeftHand);

        skillSetCoolTime1 = 14;
        skillSetCoolTime2 = 18;
        skillSetCoolTime3 = 10;
        
        skill1Factor = new float[3]{100,100,100};
        skill2Factor = new float[3]{100,100,100};
        skill3Factor = new float[3]{100,100,100};

        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        //updateOperate.Add(new SkillBase(this, this, null,  0, animation: "NamoAncientWeaponSkill1"));

        updateOperate.Add(new NamoFindEnemy(this, this));
        updateOperate.Add(new NamoNormalAttack(this, this,"DuelAttack"));
        Debug.Log("NamoBlueDuelSword Init" + Skill2());
        if(Skill1()) updateOperate.Add(new SkillBase(this, this, null, 0,animation:"DuelAttack3"));
        if(Skill2()) updateOperate.Add(new SkillBase(this, this, null, 1,animation:"DuelGuard"));
    }

    public void StartSwordEffect()
    {
        foreach (ParticleSystem ps in swordEffect)
        {
            ps.Play();
        }
    }
    public void SummonExplode()
    {
        guardEffect.Play();
        GameObject G = SummonAttackObj(attackObjExplode);
        AttExplodeObject att = G.transform.GetComponent<AttExplodeObject>();
        att.SetDefault(this, 10, GetMyTeam(),  null, transform.position, speed: 0, persent: GetSkillFactorSkill1(0)*GetSkillDamagePersent(0));
        att.meetDestroy = false;
        att.transform.rotation = transform.rotation;
        att.SetKnockBackPower(35);
        att.SetAttackDebuf(()=>new SleepDeBuf(this,2));

        att.SetAnimation("BigExplode");
    }
    public void Guard()
    {
        statData.guard = 90;
        knockbackGuard = 1f;
    }
    public void UnGuard()
    {
        statData.guard = 0;
        knockbackGuard = 0;
    }

}
