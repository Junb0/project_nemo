using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
public class NamoMira  : EnemyNamo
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
        id = 2012;
        base.Init();
        SetImage(whiteNamo, whiteRightHand, whiteLeftHand, blackNamo, blackRightHand, blackLeftHand);

        skillSetCoolTime1 = 14;
        skillSetCoolTime2 = 10;
        skillSetCoolTime3 = 10;
        
        skill1Factor = new float[3]{100,100,100};
        skill2Factor = new float[3]{100,100,100};
        skill3Factor = new float[3]{100,100,100};

        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        //updateOperate.Add(new SkillBase(this, this, null,  0, animation: "NamoAncientWeaponSkill1"));

        updateOperate.Add(new NamoFindEnemy(this, this));
        updateOperate.Add(new NamoNormalAttack(this, this,"MiraAttack"));
        //if(Skill1()) updateOperate.Add(new SkillBase(this, this, null, 0,animation:"AnubisAttack 1"));
        if(Skill2()) updateOperate.Add(new SkillBase(this, this,StartSuperAttack, 1));
    }

    public void StartSwordEffect()
    {
        foreach (ParticleSystem ps in partEffect)
        {
            ps.Play();
        }
    }
    public void CreateAttObj()
    {
        GameObject G = SummonAttackObj(attackObj);
        AttThrowObject att = G.transform.GetComponent<AttThrowObject>();
        AttObject attObject = new AttThrowObjectBuilder().
            SetMyNamo(this).
            SetMyTeam(GetMyTeam()).
            SetPersent(100).
            SetAttObject(att as AttThrowObject).
            SetSpeed(3).
            SetMeetDestroy(true).
            SetSprite(attackObjSprite).
            SetHitEffect(hitEffect, false).
            SetSoundEffect(503).
            SetRotation(transform.rotation).
            SetPosition(transform.position).
            Build();
        if(GetSize()>=2)
        att.AddEventDead(Summon);
    }
    public void Summon(Vector2 pos, float damage)
    {
        if(this.gameObject.activeSelf == false) return;
        NemoInfoDatabase.NemoStatData data = GetStatData();
            data.hp *= 0.005f;
            data.damage *= 0.02f;
            data.size = 1;
            StageBinder.stageActSystem.stageWaveEnemySpawn.SpawnEnemy(2012, (Vector3)pos + Vector3.up * Random.Range(-0.1f, 0.1f) + Vector3.right * Random.Range(-0.1f, 0.1f), data, 0,
            new bool[]{ false,false,false });
    }


    public void StartSuperAttack()
    {
        for (int i = 0; i < 5; i++)
        {
            GameObject G = SummonAttackObj(attackObj);
            AttThrowObject att = G.transform.GetComponent<AttThrowObject>();
            AttObject attObject = new AttThrowObjectBuilder().
                SetMyNamo(this).
                SetMyTeam(GetMyTeam()).
                SetPersent(100).
                SetAttObject(att as AttThrowObject).
                SetSpeed(3).
                SetMeetDestroy(true).
                SetSprite(attackObjSprite).
                SetHitEffect(hitEffect, false).
                SetSoundEffect(503).
                SetRotation(transform.rotation * Quaternion.Euler(0, 0, 22.5f * i -45)).
                SetPosition(transform.position).
                Build();
            if (GetSize() >= 2)
                att.AddEventDead(Summon);
        }
    }
    }
