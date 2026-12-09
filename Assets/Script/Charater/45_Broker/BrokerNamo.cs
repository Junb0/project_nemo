using System.Collections;
using System.Collections.Generic;
using BackEnd.Quobject.SocketIoClientDotNet.Client;
using Unity.VisualScripting;
using UnityEngine;
using UniRx;

public class BrokerNamo : Namo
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
    private GameObject effecthit;
    [SerializeField]
    private GameObject effecthitblack;
    [SerializeField]
    private Sprite[] icon;

    [SerializeField]
    private GameObject attackObj;
    [SerializeField]
    private Sprite attackObjSprite;

    [SerializeField]
    private GameObject coin;

    private int coinCount = 0;

    public override void Init()
    {
        coinCount = 0;
        id = 1045;
        base.Init();
        CoolSkillReducePercent(0,100);
        SetImage(whiteNamo, whiteRightHand, whiteLeftHand, blackNamo, blackRightHand, blackLeftHand);

        if (GetMyTeam() == Team.Black)
            SetHandEffect(effecthitblack, true, 525);
        else SetHandEffect(effecthit, true, 525);
        //if (Skill1()) updateOperate.Add(new SkillBase(this, this, UseSkill1, 0));
        //if (Skill2()) updateOperate.Add(new SkillBase(this, this, OnSkill2, 1));
        if (Skill3()) updateOperate.Add(new SkillBase(this, this, OnSkill3,2));

        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        updateOperate.Add(new NamoFindEnemy(this, this));
        updateOperate.Add(new NamoNormalAttack(this, this, "BrokerAttack"));
        //deadNextOperate.Add(new SkillBase(this, this, OnSkill3, -1));
        
        if(Skill1())StartCoroutine(OnSkill1());
    }    
    public IEnumerator OnSkill1()
    {
        yield return new WaitForSeconds(0.5f);
        NemoTypeInfoDatabase typeDB = DatabaseCenter.Get<NemoTypeInfoDatabase>();
        foreach(var namo in StageBinder.namoDeckCreate.DeckNamoList)
        {
            if(namo.GetId() > 1000)
            {
                NemoTypeInfoDatabase.NemoRaceType type = typeDB.GetNemoRaceType(namo.GetId());
                if(type == NemoTypeInfoDatabase.NemoRaceType.Mercenary)
                {
                    coinCount+=3;
                }
            }
        }
        if(IsState<DummyBuff>())RemoveState<DummyBuff>();
        AddState(new DummyBuff(this, 999999),icon[coinCount-1]);
        StartCoroutine(OnSkill2());
    }

    public void OnSkill3()
    {
        GameObject G = SummonAttackObj(coin);
        AttThrowObject att = G.transform.GetComponent<AttThrowObject>();

        att.SetDefault(this, 0.5f, GetMyTeam(), attackObjSprite, transform.position, speed: 3);
        att.meetDestroy = true;
        att.SetLife(3f);
        
        Transform target_ = transform;
        float damage = 0;

        List<Namo> targetList = new List<Namo>();
        NemoTypeInfoDatabase typeDB = DatabaseCenter.Get<NemoTypeInfoDatabase>();
        foreach(var namo in StageBinder.namoDeckCreate.DeckNamoList)
        {
            if(namo.GetId() > 1000)
            {
                NemoTypeInfoDatabase.NemoRaceType type = typeDB.GetNemoRaceType(namo.GetId());
                if(type == NemoTypeInfoDatabase.NemoRaceType.Mercenary)
                {
                    targetList.Add(namo);
                }
            }
        }
        if(targetList.Count == 0)
        {
            return;
        }

        for (int i = 0; i < targetList.Count; i++)
        {
            //가장 먼 아군
            if (!targetList[i].gameObject.activeSelf) continue;
            Namo namo = targetList[i];
            float temp = Vector3.Distance(transform.position, namo.transform.position);
            if (temp > damage)
            {
                damage = temp;
                target_ = namo.transform;
            }

        }

        G.transform.position = transform.position;
        Vector3 quaternionToTarget = Quaternion.Euler(0, 0, 1) * (target_.position - G.transform.position);
        Quaternion targetRotation = Quaternion.LookRotation(forward: Vector3.forward, upwards: quaternionToTarget);
        att.transform.rotation = targetRotation;
        att.GetComponent<BrokerCoin>().target = target_.GetComponent<Namo>();
        att.SetSoundEffect(506);
        att.GetComponent<TrailRenderer>().startColor = Color.yellow;
        att.GetComponent<TrailRenderer>().endColor = Color.white;
        att.transform.localScale = Vector3.one * 2 * GetSize();

        AttackObjChain(new AttObjectChainData()
        {
            myNamo = this,
            attObject = att,
            attType = AttType.Throw,
            isInjection = false,
            isCopy = false
        });
    }
    public void createAttackObj()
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
        SetHitEffect(effect, false).
        SetSoundEffect(525).
        SetRotation(transform.rotation).
        SetPosition(transform.position).
        Build();
        OnCreateAttObj.OnNext(att);


    }
    IEnumerator OnSkill2()
    {
        NemoTypeInfoDatabase typeDB = DatabaseCenter.Get<NemoTypeInfoDatabase>();
        while (true)
        {
            yield return new WaitForSeconds(0.1f);
            if(coinCount < 2)
            {
                break;
            }
            foreach(var namo in StageBinder.namoDeckCreate.DeckNamoList)
            {
                if(namo.GetId() > 1000)
                {
                    NemoTypeInfoDatabase.NemoRaceType type = typeDB.GetNemoRaceType(namo.GetId());
                    if(type == NemoTypeInfoDatabase.NemoRaceType.Mercenary)
                    {
                        if(namo.GetHp() / namo.GetHpm() < 0.2f)
                        {
                            coinCount-=2;
                                                
                            if(IsState<DummyBuff>())RemoveState<DummyBuff>();
                            AddState(new DummyBuff(this, 999999),icon[coinCount-1]);
                            namo.transform.position = transform.position;
                            namo.GetHeal(namo.GetHpm() / 100 * GetSkillFactorSkill2(0));
                        }
                    }
                }
        }
        }
    }

}
