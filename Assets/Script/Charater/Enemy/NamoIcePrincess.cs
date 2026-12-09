using System.Collections;
using System.Collections.Generic;

using Unity.VisualScripting;
using UnityEngine;

public class NamoIcePrincess  : EnemyNamo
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
    private GameObject attackObj2;
    [SerializeField]
    private Sprite attackObjSprite;

    [SerializeField]
    private GameObject hitEffect;
    [SerializeField]
    private NightLoadAttObj homingAttObj;


    private bool superBoob = false;


    public override void Init()
    {
        id = 2014;
        base.Init();
        SetImage(whiteNamo, whiteRightHand, whiteLeftHand, blackNamo, blackRightHand, blackLeftHand);

        skillSetCoolTime1 = 14;
        skillSetCoolTime2 = 17;
        skillSetCoolTime3 = 10;
        
        skill1Factor = new float[3]{100,100,100};
        skill2Factor = new float[3]{100,100,100};
        skill3Factor = new float[3]{100,100,100};

        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        //updateOperate.Add(new SkillBase(this, this, null,  0, animation: "NamoAncientWeaponSkill1"));

        updateOperate.Add(new NamoFindEnemy(this, this));
        updateOperate.Add(new NamoNormalAttack(this, this,"IcePrincessAttack"));
        if(Skill1()) updateOperate.Add(new SkillBase(this, this, Skill1S, 0));
        if(Skill2()) updateOperate.Add(new SkillBase(this, this, Skill2S, 1));
    }
    public void Skill2S()
    {
        GameObject G = SummonAttackObj(attackObj);

        G.transform.position = transform.position;
        
        AttThrowObject att = G.transform.GetComponent<AttThrowObject>();
        att.SetDefault(this, 15, GetMyTeam(),  100, critical, criticalDamage,  statData.ignoreGuard);

        att.SetSpeed(3);
        att.transform.localScale = Vector2.one * 3f * GetSize();
        att.meetDestroy = false;
        G.transform.rotation = transform.rotation;
        att.SetAttackDebuf(()=>new DebufMoveSpeedBuf(this,2f,-1f));
        //180도 회전
        att.SetSprite(attackObjSprite);
        att.SetEndTrail(Color.white);
        att.SetStartTrail(Color.blue);
    }
    public void Skill1S()
    {
        CreateHomingAttack();
    }
    public GameObject CreateAttackObj()
    {
        GameObject G = SummonAttackObj(attackObj);

        G.transform.position = transform.position;
        
        AttThrowObject att = G.transform.GetComponent<AttThrowObject>();
        att.SetDefault(this, 0, GetMyTeam(),  100, critical, criticalDamage,  statData.ignoreGuard);

        att.SetSpeed(3);
        att.meetDestroy = true;
        G.transform.rotation = transform.rotation;
        //180도 회전
        att.SetSprite(attackObjSprite);
        att.SetEndTrail(Color.white);
        att.SetStartTrail(Color.blue);
        return G;
    }
    public void CreateHomingAttack()
    {
        for(int i=0;i<20;i++)
        {
            GameObject G = SummonAttackObj(homingAttObj.gameObject);
            NightLoadAttObj  att = G.transform.GetComponent<NightLoadAttObj>();

            att.SetDefault(this, 0f, GetMyTeam(), attackObjSprite, transform.position, speed: 5,persent:10);
            att.meetDestroy = false;
            att.Lcount = 4;
            att.SetLife(5f);
            if(GetTargetNamo() != null)
            att.target = GetTargetNamo().GetMyTransform();
            att.team = GetMyTransform().parent;
            att.transform.rotation = transform.rotation;
            att.transform.Rotate(0,0,18*i-18);
            att.GetComponent<TrailRenderer>().startColor = Color.clear;
            att.GetComponent<TrailRenderer>().endColor = Color.clear;
            att.SetSprite(attackObjSprite);
            att.SetHitEffect(effect,false,526);
        }
    }
}
