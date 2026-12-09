using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class NamoMagicGirl  : EnemyNamo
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
        id = 2007;
        base.Init();
        SetImage(whiteNamo, whiteRightHand, whiteLeftHand, blackNamo, blackRightHand, blackLeftHand);

        skillSetCoolTime1 = 16;
        skillSetCoolTime2 = 12333;
        skillSetCoolTime3 = 10;
        
        skill1Factor = new float[3]{100,100,100};
        skill2Factor = new float[3]{100,100,100};
        skill3Factor = new float[3]{100,100,100};

        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        //updateOperate.Add(new SkillBase(this, this, null,  0, animation: "NamoAncientWeaponSkill1"));

        updateOperate.Add(new NamoFindEnemy(this, this));
        updateOperate.Add(new NamoNormalAttack(this, this, "MagicGirlAttack"));
        if(Skill1()) updateOperate.Add(new SkillBase(this, this, Skill1Start, 0));
        if(Skill2()) updateOperate.Add(new SkillBase(this, this, Skill2S, 1,addDis:1f));
    }
    public void CreateAttackObj(int isBig)
    {
        GameObject G = SummonAttackObj(attackObj);

        G.transform.position = transform.position;
        
        AttThrowObject att = G.transform.GetComponent<AttThrowObject>();
        att.SetDefault(this, 0, GetMyTeam(),  100, critical, criticalDamage,  statData.ignoreGuard);

        att.SetSpeed(3);
        att.meetDestroy = false;
        G.transform.rotation = transform.rotation;
        //180도 회전
        att.SetSprite(null);
    }
    public void Skill2S()
    {
        for(int i=0;i<StageBinder.namoDeckCreate.DeckNamoList.Count;i++)
        {
            NemoInfoDatabase.NemoStatData statDataT = StageBinder.namoDeckCreate.DeckNamoList[i].statData;
            statDataT.hp = statDataT.hp/5f;
            statDataT.damage = statDataT.damage/5f; 
            Namo namo = StageBinder.stageActSystem.stageWaveEnemySpawn.SpawnEnemy(StageBinder.namoDeckCreate.DeckNamoList[i].GetId(),transform.position + Vector3.up*Random.Range(-0.3f,-0.1f) + Vector3.right * Random.Range(-0.1f, 0.1f)
            ,statDataT,0);
        }
    }
    public void Skill1Start()
    {
        heartBarrier.transform.GetChild(0).GetComponent<AttThrowObject>().SetDefault(this, 0, GetMyTeam(),  20, critical, criticalDamage,  statData.ignoreGuard);
        heartBarrier.transform.GetChild(0).GetComponent<AttThrowObject>().meetDestroy = false;
        heartBarrier.transform.GetChild(0).GetComponent<AttThrowObject>().SetLife(10);
        heartBarrier.transform.GetChild(0).GetComponent<AttThrowObject>().SetAttackDebuf(()=>new FinalDamageBuff(null, 2, -0.9f),heartIcon);

        heartBarrier.transform.GetChild(0).gameObject.SetActive(true);
        StartCoroutine(Skill1Coroutine());
    }
    IEnumerator Skill1Coroutine()
    {
        heartBarrier.Play();
        for(int i = 0; i < 6; i++)
        {
            yield return new WaitForSeconds(0.1f);
            heartBarrier.transform.GetChild(0).GetComponent<BoxCollider2D>().enabled = true;
            yield return new WaitForSeconds(0.9f);
            heartBarrier.transform.GetChild(0).GetComponent<BoxCollider2D>().enabled = false;
        }
    }
}
