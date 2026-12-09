using System.Collections;
using System.Collections.Generic;
using BackEnd.Quobject.SocketIoClientDotNet.Client;
using Unity.VisualScripting;
using UnityEngine;

public class CopyNamo : Namo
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
    private Sprite icon;

    [SerializeField]
    private GameObject attackObj;
    [SerializeField]
    private Sprite attackObjSprite;
    [SerializeField]
    private GameObject attackObjExplode;

    private List<Namo> summonNamoList = new List<Namo>();

    private bool skill1 = false;
    private bool skill3used = false;

    public override void Init()
    {
        skill3used = false;
        skill1 = false;
        summonNamoList.Clear();
        id = 1044;
        base.Init();
        CoolSkillReducePercent(0,100);
        SetImage(whiteNamo, whiteRightHand, whiteLeftHand, blackNamo, blackRightHand, blackLeftHand);

        if (GetMyTeam() == Team.Black)
            SetHandEffect(effecthitblack, true, 525);
        else SetHandEffect(effecthit, true, 525);
        if (Skill1()) updateOperate.Add(new SkillBase(this, this, UseSkill1, 0));
        if (Skill2()) updateOperate.Add(new SkillBase(this, this, OnSkill2, 1));
        //if (Skill3()) updateOperate.Add(new SkillBase(this, this, OnSkill3,2));

        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        updateOperate.Add(new NamoFindEnemy(this, this));
        updateOperate.Add(new NamoNormalAttack(this, this, "CopyNamoAttack"));
        deadOperate.Add(new NamoCopySkill(this, this, summonNamoList));
        deadNextOperate.Add(new SkillBase(this, this, OnSkill3, -1));
        

    }    
    public void UseSkill1()
    {
        skill1 = true;
    }
    public void createAttackObj()
    {
        if(skill1)
        {
                skill1 = false;
                OnSkill1();
                return;
        }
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
    public void CreateExplodeObj(Vector2 attObjPos, float Damage = 100)
    {
        //if (!gameObject.activeSelf) return;

        GameObject G = SummonAttackObj(attackObjExplode);
        AttExplodeObject att = G.transform.GetComponent<AttExplodeObject>();

        att.SetDefault(this, 0, GetMyTeam(), attackObjSprite, attObjPos, speed: 0, persent: GetSkillFactorSkill2(0) * GetSkillDamagePersent(1));
        att.meetDestroy = false;
        att.transform.rotation = transform.rotation;

        att.GetComponent<TrailRenderer>().startColor = Color.magenta;
        att.GetComponent<TrailRenderer>().endColor = Color.white;
        att.SetAnimation("BigExplode");
        att.SetHitEffect(effect, true);
    }

    public void OnSkill1()
    {
        GameObject G = SummonAttackObj(attackObj);
        AttThrowObject att = G.transform.GetComponent<AttThrowObject>();
        AttObject attObject = new AttThrowObjectBuilder().
        SetMyNamo(this).
        SetMyTeam(GetMyTeam()).
        SetPersent(100).
        SetAttObject(att as AttThrowObject).
        SetSpeed(3).
        SetLife(1).
        SetMeetDestroy(false).
        SetSprite(attackObjSprite).
        SetHitEffect(effect, false).
        SetSoundEffect(525).
        SetScale(Vector2.one*2f).
        SetRotation(transform.rotation).
        SetPosition(transform.position).
        Build();
        OnCreateAttObj.OnNext(att);
        att.AddEventDead(SummonNamo);
    }
    public void OnSkill2()
    {
        int count = 0;
        foreach(var namo in summonNamoList)
        {
            if(namo != null && namo.gameObject.activeSelf)
            {
                count++;
            }
        }
        if(count <= 0)
        {
            CoolSkillReducePercent(1, 80);
            return;
        }
        CreateExplodeObj(transform.position);
        foreach(var namo in summonNamoList)
        {
            if(namo != null && namo.gameObject.activeSelf)
            {
                CreateExplodeObj(namo.transform.position);
            }
        }
    }

    public void SummonNamo(Vector2 pos, float damage)
    {
        NemoInfoDatabase.NemoStatData data = GetStatData();
        data.damage *= 0.1f;

        Namo namo = StageBinder.namoDeckCreate.Spawn("Nemo/1044!", pos
        ,data,plusStatData,false,false,false,GetMyTeam());
        summonNamoList.Add(namo);
        CopyNamoCopy copy = namo.gameObject.GetComponent<CopyNamoCopy>();
        copy.SetOriginalNamo(this);
    }
    public void OnSkill3()
    {
        if(!Skill3()) return;
        if(skill3used) return;
        skill3used = true;
        GetHeal(GetHpm() / 100f * GetSkillFactorSkill3(0));
        SummonNamo(transform.position + Vector3.right * 1f, 0);
        SummonNamo(transform.position + Vector3.left * 1f, 0);
        SummonNamo(transform.position + Vector3.up * 1f, 0);
        SummonNamo(transform.position + Vector3.down * 1f, 0);

    }
}
public class NamoCopySkill : SkillDeco
{
    private Namo namo;
    private List<Namo> summonNamoList = new List<Namo>();

    public NamoCopySkill(IComponent component, Namo namo, List<Namo> summonNamoList) : base(component)
    {
        this.namo = namo;
        this.summonNamoList = summonNamoList;
    }

    public override void Operate()
    {
        for(int i = 0; i < summonNamoList.Count; i++)
        {
            if(summonNamoList[i] != null && summonNamoList[i].gameObject.activeSelf)
            {
                namo.GetHeal(summonNamoList[i].GetHp());
                namo.transform.position = summonNamoList[i].transform.position;
                summonNamoList[i].SetDie();
                break;
            }
        }
    }
}
