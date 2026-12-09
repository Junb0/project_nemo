using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NamoTerminater  : EnemyNamo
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
    [SerializeField] private GameObject missileObj;
    [SerializeField] private GameObject missileEffect;


    public override void Init()
    {
        id = 2003;
        base.Init();
        SetImage(whiteNamo, whiteRightHand, whiteLeftHand, blackNamo, blackRightHand, blackLeftHand);

        skillSetCoolTime1 = 12;
        skillSetCoolTime2 = 16;
        skillSetCoolTime3 = 10;
        
        skill1Factor = new float[3]{100,100,100};
        skill2Factor = new float[3]{100,100,100};
        skill3Factor = new float[3]{100,100,100};

        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        //updateOperate.Add(new SkillBase(this, this, null,  0, animation: "NamoAncientWeaponSkill1"));

        updateOperate.Add(new NamoFindEnemy(this, this));
        updateOperate.Add(new NamoNormalAttack(this, this,"DoubleShotAttack"));
        if(Skill1()) updateOperate.Add(new SkillBase(this, this, null, 0,animation:"SuperShot"));
        if(Skill2()) updateOperate.Add(new SkillBase(this, this, CreateMissile, 1));
    }

    public void GunShot(int right)
    {
        GameObject G = SummonAttackObj(attackObj);
        if(0==right)
        {
            G.transform.position = GetMyLeftHand().position;
        }
        else
        {
            G.transform.position = GetMyRightHand().position;
        }
        AttThrowObject att = G.transform.GetComponent<AttThrowObject>();
        att.SetDefault(this, 0, GetMyTeam(),  50, critical, criticalDamage,  statData.ignoreGuard);

        att.SetSpeed(3);
        att.meetDestroy = true;
        Vector3 quaternionToTarget = Quaternion.Euler(0, 0, 1) * (G.transform.position - GetTargetPos());
        Quaternion targetRotation = Quaternion.LookRotation(forward: Vector3.forward, upwards: quaternionToTarget);
        G.transform.rotation = targetRotation;
        //180도 회전
        G.transform.Rotate(0, 0, 180);
        att.SetSprite(attackObjSprite);
        att.SetEndTrail(Color.red);
        att.SetStartTrail(Color.red);
        att.SetHitEffect(hitEffect,soundEffectId:503);
    }

        public void GunShotBlank(int right)
    {
        GameObject G = SummonAttackObj(attackObj2);
        if(0==right)
        {
            G.transform.position = GetMyLeftHand().position;
        }
        else
        {
            G.transform.position = GetMyRightHand().position;
        }
        TerminaterShot att = G.transform.GetComponent<TerminaterShot>();
        att.Init();
        att.SetDefault(this, 0, GetMyTeam(),  70, critical, criticalDamage,  statData.ignoreGuard);

        att.SetSpeed(3);
        att.meetDestroy = true;
        Vector3 quaternionToTarget = Quaternion.Euler(0, 0, 1) * (G.transform.position - GetTargetPos());
        Quaternion targetRotation = Quaternion.LookRotation(forward: Vector3.forward, upwards: quaternionToTarget);
        G.transform.rotation = targetRotation;
        //180도 회전
        G.transform.Rotate(0, 0, 180);
        att.SetSprite(attackObjSprite);
        att.SetEndTrail(Color.red);
        att.SetStartTrail(Color.red);
        att.SetHitEffect(hitEffect,soundEffectId:503);
    }
    public void CreateMissile()
    {
         Transform t = StageBinder.namoDeckCreate.transform.Find("DamageEffect").Find("NemoList").Find("White");
        float dis = 0;
        Transform index = null;
        for(int i=0;i<t.childCount;i++)
        {
            if(t.GetChild(i).gameObject.activeSelf == false)continue;
            float d = Vector2.Distance(t.GetChild(i).position, transform.position);
            if(d > dis)
            {
                dis = d;
                index = t.GetChild(i);
            }
        }

        for(int i=0;i<16;i++)
        {
        GameObject G = SummonAttackObj(missileObj);
        NightLoadAttObj att = G.transform.GetComponent<NightLoadAttObj>();

        if(i<8)
        att.SetDefault(this, 0f, GetMyTeam(), null, transform.position, speed: 2,persent:30);
        else
        att.SetDefault(this, 0f, GetMyTeam(),  null, transform.position, speed: 4,persent:30);

        

        att.target = index;
        att.team = GetMyTransform().parent;

        att.meetDestroy = true;
        att.SetLife(3f);
        att.transform.rotation = transform.rotation;
        att.transform.Rotate(0,0,i%8*20+110);
        att.GetComponent<TrailRenderer>().startColor = Color.red;
        att.GetComponent<TrailRenderer>().endColor = Color.clear;
        att.SetHitEffect(effect);

        G = SummonAttackObj(missileEffect);
        G.GetComponent<EffectPosTarget>().target = att.transform;
        }
    }

}
