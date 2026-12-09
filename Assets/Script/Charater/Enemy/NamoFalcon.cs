using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class NamoFalcon  : EnemyNamo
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
    private GameObject attackObjExplode;


    public override void Init()
    {
        id = 2010;
        base.Init();
        SetImage(whiteNamo, whiteRightHand, whiteLeftHand, blackNamo, blackRightHand, blackLeftHand);

        skillSetCoolTime1 = 16;
        skillSetCoolTime2 = 8;
        skillSetCoolTime3 = 10;
        
        skill1Factor = new float[3]{100,100,100};
        skill2Factor = new float[3]{100,100,100};
        skill3Factor = new float[3]{100,100,100};

        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        //updateOperate.Add(new SkillBase(this, this, null,  0, animation: "NamoAncientWeaponSkill1"));

        updateOperate.Add(new NamoFindEnemy(this, this));
        updateOperate.Add(new NamoNormalAttack(this, this,"FalconAttack"));
        if(Skill2()) updateOperate.Add(new SkillBase(this, this, Skill2Start, 1,addDis:1f));
        //if(Skill1()) updateOperate.Add(new SkillBase(this, this, Skill1Start, 0));
    }
    
    public void CreateExplodeObj()
    {
         if(!Skill1())return;
        //if (!gameObject.activeSelf) return;

        GameObject G = SummonAttackObj(attackObjExplode);
        AttExplodeObject att = G.transform.GetComponent<AttExplodeObject>();

        att.SetDefault(this, 0, GetMyTeam(),  null, transform.position, speed: 0, persent: 50);
        att.meetDestroy = false;
        att.transform.rotation = transform.rotation;

        //att.GetComponent<TrailRenderer>().startColor = Color.blue;
        //att.GetComponent<TrailRenderer>().endColor = Color.white;
        att.SetAnimation("Tornedo");
        att.SetLife(5);
        //att.SetHitEffect(attackEffect,true);
    }
    public void Skill2Start()
    {
        StartCoroutine(Skill2StartCoroutine());
    }
    IEnumerator Skill2StartCoroutine()
    {
            SetFrontSpeed(-6);
        for(int i = 0; i < 15; i++)
        {
            CreateAttackObj(transform.position, i * 10 - 70);
        }
        yield return new WaitForSeconds(0.5f);
            SetFrontSpeed(-10);
        for(int i = 0; i < 15; i++)
        {
            CreateAttackObj(transform.position, i * 10 - 65);
        }
        yield return new WaitForSeconds(0.5f);
            SetFrontSpeed(-14);
        for(int i = 0; i < 15; i++)
        {
            CreateAttackObj(transform.position, i * 10 - 75);
        }
    }
    public void CreateAttackObj(Vector2 vec, float spin)
    {
        GameObject G = SummonAttackObj(attackObj);

        G.transform.position = vec;
        
        AttThrowObject att = G.transform.GetComponent<AttThrowObject>();
        att.SetDefault(this, 0, GetMyTeam(),  30, critical, criticalDamage,  statData.ignoreGuard);
        att.SetSprite(attackObjSprite);
        att.SetSpeed(3);
        att.SetLife(3);
        att.meetDestroy = true;
        G.transform.rotation = transform.rotation;
        G.transform.Rotate(0, 0, spin);
        //180도 회전
    }
}
