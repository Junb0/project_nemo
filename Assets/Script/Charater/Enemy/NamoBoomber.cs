using System.Collections;
using System.Collections.Generic;

using Unity.VisualScripting;
using UnityEngine;

public class NamoBoomber  : EnemyNamo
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
    private GameObject attackObjExplode;
    [SerializeField]
    private Sprite attacktObjExplodeSprite;

    private bool superBoob = false;


    public override void Init()
    {
        id = 2006;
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
        updateOperate.Add(new NamoNormalAttack(this, this,"MagicGirlAttack"));
        if(Skill1()) updateOperate.Add(new SkillBase(this, this, Skill1S, 0));
        if(Skill2()) updateOperate.Add(new SkillBase(this, this, Skill2S, 1));
    }
    public void Skill2S()
    {
        superBoob=true;
    }
    public void Skill1S()
    {
        StartCoroutine(Skill1Coroutine());
    }
    IEnumerator Skill1Coroutine()
    {
        for(int i = 0; i < 15; i++)
        {
            yield return new WaitForSeconds(0.02f);
            GameObject G = CreateAttackObj(0);
            G.transform.rotation = Quaternion.Euler(0, 0, i * 24);
            G = CreateAttackObj(0);
            G.transform.rotation = Quaternion.Euler(0, 0, i * 24+ 180);
        }
    }
    public void CreateBigAttackObj()
    {
        GameObject G = SummonAttackObj(attackObj);

        G.transform.position = transform.position;
        AttThrowObject att = G.transform.GetComponent<AttThrowObject>();
        att.SetDefault(this, 0, GetMyTeam(),  100, critical, criticalDamage,  statData.ignoreGuard);
        G.transform.localScale = new Vector3(10, 10, 10);

        att.SetSpeed(1);
        att.meetDestroy = true;
        G.transform.rotation = transform.rotation;
        //180도 회전
        att.SetSprite(attackObjSprite);
        att.SetEndTrail(Color.red);
        att.SetStartTrail(Color.red);
        att.AddEventDead(CreateExplodeBigObj);
    }
    public GameObject CreateAttackObj(int isBig)
    {

    
        if(superBoob && isBig == 1)
        {
            CreateBigAttackObj();
            superBoob = false;
             return null;
        }
        GameObject G = SummonAttackObj(attackObj);

        G.transform.position = transform.position;
        
        AttThrowObject att = G.transform.GetComponent<AttThrowObject>();
        att.SetDefault(this, 0, GetMyTeam(),  50, critical, criticalDamage,  statData.ignoreGuard);

        att.SetSpeed(3);
        att.meetDestroy = true;
        G.transform.rotation = transform.rotation;
        //180도 회전
        att.SetSprite(attackObjSprite);
        att.SetEndTrail(Color.red);
        att.SetStartTrail(Color.red);
        att.AddEventDead(CreateExplodeObj);
        return G;
    }

    public void CreateExplodeObj(Vector2 attObjPos)
    {
        //if (!gameObject.activeSelf) return;

        GameObject G = SummonAttackObj(attackObjExplode);
        AttExplodeObject att = G.transform.GetComponent<AttExplodeObject>();

        att.SetDefault(this, 0, GetMyTeam(),  attacktObjExplodeSprite, attObjPos, speed: 0, persent: 50);
        att.meetDestroy = false;
        att.transform.rotation = transform.rotation;

        att.GetComponent<TrailRenderer>().startColor = Color.blue;
        att.GetComponent<TrailRenderer>().endColor = Color.white;
        att.SetAnimation("ExplodeAnimator");
    }
    public void CreateExplodeBigObj(Vector2 attObjPos)
    {
        //if (!gameObject.activeSelf) return;

        GameObject G = SummonAttackObj(attackObjExplode);
        AttExplodeObject att = G.transform.GetComponent<AttExplodeObject>();

        att.SetDefault(this, 0, GetMyTeam(),  attacktObjExplodeSprite, attObjPos, speed: 0, persent: 130);
        att.meetDestroy = false;
        att.transform.rotation = transform.rotation;
        att.transform.localScale = new Vector3(10, 10, 10);
        att.SetKnockBackPower(15);

        att.GetComponent<TrailRenderer>().startColor = Color.red;
        att.GetComponent<TrailRenderer>().endColor = Color.white;
        att.SetAnimation("MaxExplode");
    }
}
