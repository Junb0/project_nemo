using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UniRx;

public class NamoSpaceMagician  : EnemyNamo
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
    private GameObject redBloodObj;

    public float radius;   // 현재 원 반지름

    public override void Init()
    {
        id = 2009;
        base.Init();
        SetImage(whiteNamo, whiteRightHand, whiteLeftHand, blackNamo, blackRightHand, blackLeftHand);

        skillSetCoolTime1 = 16;
        skillSetCoolTime2 = 20;
        skillSetCoolTime3 = 10;
        
        skill1Factor = new float[3]{100,100,100};
        skill2Factor = new float[3]{100,100,100};
        skill3Factor = new float[3]{100,100,100};

        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        //updateOperate.Add(new SkillBase(this, this, null,  0, animation: "NamoAncientWeaponSkill1"));

        updateOperate.Add(new NamoFindEnemy(this, this));
        updateOperate.Add(new NamoNormalAttack(this, this,"SpaceMagicianAttack"));
        if(Skill2()) updateOperate.Add(new SkillBase(this, this, Skill2Start, 1,addDis:1f));
        if(Skill1()) updateOperate.Add(new SkillBase(this, this, Skill1Start, 0));
    }
    public void CreateAttackObj()
    {
        GameObject G = SummonAttackObj(attackObj);

        G.transform.position = transform.position;
        
        AttThrowObject att = G.transform.GetComponent<AttThrowObject>();
        att.SetDefault(this, 0, GetMyTeam(),  100, critical, criticalDamage,  statData.ignoreGuard);

        att.SetSpeed(3);
        att.meetDestroy = true;
        G.transform.rotation = transform.rotation;
        //180도 회전
        att.SetSprite(null);
    }
    public List<Namo> namoList = new List<Namo>();
    private System.IDisposable idisposable;
    public void Skill2Start()
    {
        NemoInfoDatabase.NemoStatData statDataT = statData;
        //구조체 복사
        statDataT.hp = statData.hp/5f;
        statDataT.damage = statData.damage/5f; 
        statDataT.range = 0.45f;
        statDataT.size = 1;
        for(int i=0;i<36;i++)
        {
            Namo namo = StageBinder.stageActSystem.stageWaveEnemySpawn.SpawnEnemy(3001,transform.position,statDataT,0);
            namoList.Add(namo);
            //네모를 원형으로 배치
            float angle = i * (360f / 36f) * Mathf.Deg2Rad;
            float x = Mathf.Cos(angle) * 4f;
            float y = Mathf.Sin(angle) * 4f;
            Vector2 vec = new Vector2(x, y);
            vec += (Vector2)transform.position;
            namo.transform.position = vec;
        }
        redBloodObj.gameObject.SetActive(true);
        idisposable = OnDieCheck.Subscribe(_ =>
        {
            redBloodObj.gameObject.SetActive(false);
            for(int i=0;i<namoList.Count;i++)
            {
                namoList[i].SetDie();
            }
        });
        StartCoroutine(RadiusCoroutine());
    }
    IEnumerator RadiusCoroutine()
    {
        redBloodObj.transform.localScale = new Vector3(0.5f,0.5f,1);
        radius = 0.5f;
        while(radius < 10f)
        {
            radius += Time.deltaTime * 10f;
            redBloodObj.transform.localScale = new Vector3(radius,radius,1);
            yield return new WaitForEndOfFrame();
        }
        radius = 10f;
        yield return new WaitForSeconds(5f);
        while(radius > 0.5f)
        {
            radius -= Time.deltaTime * 10;
            redBloodObj.transform.localScale = new Vector3(radius,radius,1);
            yield return new WaitForEndOfFrame();
        }
        radius = 0.5f;
        redBloodObj.gameObject.SetActive(false);
        for(int i=0;i<namoList.Count;i++)
        {
            namoList[i].SetDie();
        }
        idisposable?.Dispose();
    }
    public void CreateAttackObj(Vector2 vec)
    {
        GameObject G = SummonAttackObj(attackObj);

        G.transform.position = vec;
        
        AttThrowObject att = G.transform.GetComponent<AttThrowObject>();
        att.SetDefault(this, 0, GetMyTeam(),  30, critical, criticalDamage,  statData.ignoreGuard);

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

    [SerializeField]
    private GameObject backUnitObj;
    [SerializeField] private GameObject portalEffect;
    public void Skill1Start()
    {
        if(radius > 0.5f)
        {
            AddSkillCool(1,0);
            return;
        }
        int p =Random.Range(0,NemoStageStatGetter.GetNemoCount());
        for(int i=0 ;i<NemoStageStatGetter.GetNemoCount();i++)
        {
            if(i == p) continue;
            if (StageBinder.namoDeckCreate.DeckNamoList[i].transform.position.y > 1000) continue;
            GameObject G = BattlePullingManager.InstantiatePulling(portalEffect);
            G.transform.position = StageBinder.namoDeckCreate.DeckNamoList[i].transform.position;

            GameObject g = BattlePullingManager.InstantiatePulling(backUnitObj);
            g.GetComponent<BackUnitObj>().Init(StageBinder.namoDeckCreate.DeckNamoList[i].transform.position, 2, StageBinder.namoDeckCreate.DeckNamoList[i].gameObject,effect:portalEffect);
            StageBinder.namoDeckCreate.DeckNamoList[i].transform.position = StageBinder.namoDeckCreate.DeckNamoList[i].transform.position + new Vector3(0, 10000,0);
        }
    }

}
