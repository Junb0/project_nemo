using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class NamoCosmicDragon  : EnemyNamo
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
    private ParticleSystem heartBarrier;
    [SerializeField]
    private Sprite heartIcon;


    public override void Init()
    {
        id = 2008;
        base.Init();
        SetImage(whiteNamo, whiteRightHand, whiteLeftHand, blackNamo, blackRightHand, blackLeftHand);

        skillSetCoolTime1 = 16;
        skillSetCoolTime2 = 12;
        skillSetCoolTime3 = 10;
        
        skill1Factor = new float[3]{100,100,100};
        skill2Factor = new float[3]{100,100,100};
        skill3Factor = new float[3]{100,100,100};

        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        //updateOperate.Add(new SkillBase(this, this, null,  0, animation: "NamoAncientWeaponSkill1"));

        updateOperate.Add(new NamoFindEnemy(this, this));
        updateOperate.Add(new NamoNormalAttack(this, this,"CosmicDragonAttack"));
        if(Skill1()) updateOperate.Add(new SkillBase(this, this, Skill1Start, 0));
        if(Skill2()) updateOperate.Add(new SkillBase(this, this, Skill2Start, 1,addDis:1f));
    }
    public void Skill2Start()
    {
        StartCoroutine(Skill2Coroutine());
    }
    public void CreateAttackObj(Vector2 vec)
    {
        GameObject G = SummonAttackObj(attackObj);

        G.transform.position = vec;
        
        AttThrowObject att = G.transform.GetComponent<AttThrowObject>();
        att.SetDefault(this, 0, GetMyTeam(),  15, critical, criticalDamage,  statData.ignoreGuard);

        att.SetSpeed(0);
        att.SetLife(6);
        att.meetDestroy = false;
        Vector3 quaternionToTarget = Quaternion.Euler(0, 0, 1) * (G.transform.position - GetTargetPos());
        Quaternion targetRotation = Quaternion.LookRotation(forward: Vector3.forward, upwards: quaternionToTarget);
        G.transform.rotation = targetRotation;
        G.transform.Rotate(0, 0, 180);
        //180도 회전
        att.SetSprite(null);
        Timer.AddTimer(3,()=>att.SetSpeed(3));
    }
    IEnumerator Skill2Coroutine()
    {
        for(int i = 0; i < 5; i++)
        {
            for(int j = 0; j < 5; j++)
            {
                Vector2 vec = new Vector2(transform.position.x + (j-2)*0.5f, transform.position.y + (i-2)*0.5f+1f);
                CreateAttackObj(vec);
                yield return new WaitForSeconds(0.1f);
            }
        }
    }
    public void Skill1Start()
    {
        heartBarrier.transform.GetChild(0).gameObject.SetActive(true);
        heartBarrier.transform.GetChild(0).GetComponent<AttThrowObject>().SetDefault(this, 0, GetMyTeam(),  12, critical, criticalDamage,  statData.ignoreGuard);
        heartBarrier.transform.GetChild(0).GetComponent<AttThrowObject>().meetDestroy = false;
        heartBarrier.transform.GetChild(0).GetComponent<AttThrowObject>().SetLife(10);
        heartBarrier.transform.GetChild(0).GetComponent<AttThrowObject>().SetKnockBackPower(5);
        StartCoroutine(Skill1Coroutine());
    }
    IEnumerator Skill1Coroutine()
    {
        heartBarrier.Play();
        heartBarrier.GetComponent<Animator>().Play("CosmicAttackParticle",0,0);
        yield return new WaitForSeconds(2f);
        for(int i = 0; i < 10; i++)
        {
            yield return new WaitForSeconds(0.1f);
            heartBarrier.transform.GetChild(0).GetComponent<BoxCollider2D>().enabled = true;
            yield return new WaitForSeconds(0.1f);
            heartBarrier.transform.GetChild(0).GetComponent<BoxCollider2D>().enabled = false;
        }
    }
}
