using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using System;
using UniRx;
using UnityEngine.SceneManagement;
using Unity.Mathematics;
using System.Linq;
// using BackEnd.Quobject.SocketIoClientDotNet.Client;

public interface IComponent
{
    void Operate();
}
public interface IComponentGet : IComponent
{
    void GetData(Type obj);
}
public enum Team{ White, Black }

public abstract class Decorator : IComponent
{
    protected IComponent _component;

    public Decorator(IComponent component)
    {
        _component = component;
    }

    public abstract void Operate();
}
public abstract class SkillDeco : Decorator
{
    public SkillDeco(IComponent component) : base(component) { }
}
public abstract class MoveDeco : Decorator
{
    public MoveDeco(IComponent component) : base(component) { }
}
public abstract class ThinkDeco : Decorator
{
    public ThinkDeco(IComponent component) : base(component) { }
}
public abstract class ActionDeco : Decorator
{
    public ActionDeco(IComponent component) : base(component) { }
}

public class namoAbilityStat
{
    public int attackCopy;
    public int skillAttackCopy;

    public namoAbilityStat()
    {
        attackCopy = 1;
        skillAttackCopy = 1;
    }
}

public abstract partial class Namo : MonoBehaviour, IComponent
{
    List<BufBase> bufList = new List<BufBase>();
    List<IDamageChain> damageChains = new List<IDamageChain>();
    List<IDamageAttackerChain> damageAttackerChains = new List<IDamageAttackerChain>();
    List<IAttObjectChain> attObjectChains = new List<IAttObjectChain>();
    List<ISummonChain> summonChains = new List<ISummonChain>();
    List<IAuraChain> auraChains = new List<IAuraChain>();
    Dictionary<Type, Sprite> bufSprite = new Dictionary<Type, Sprite>();
    Queue<Tuple<string, UnityAction>> animationQueue;

    private Namo target;

    protected int id = -1;

    protected namoAbilityStat abilityStat;

    protected Transform l_hand;
    protected Transform r_hand;
    Transform hpbar;
    Transform shieldbar;
    Transform hpbarOutline;
    Transform debuf;

    [HideInInspector]public Namo hitEnemyRecent;//날 때린 제일 최근 적

    [HideInInspector]
    public NemoInfoDatabase.NemoStatData statData;
    [HideInInspector]
    public NemoInfoDatabase.NemoStatData plusStatData;
    protected bool isSkill1;
    protected bool isSkill2;
    protected bool isSkill3;

    protected float[] skill1Factor;
    protected float[] skill2Factor;
    protected float[] skill3Factor;

    protected List<IComponent> startOperate;
    protected List<IComponent> updateOperate;
    protected List<IComponent> fixedUpdateOperate;
    protected List<IComponent> hitEnemyOperate;
    protected List<IComponent> startNormalAttackOperate;
    protected List<IComponent> takeDamageOperate;
    protected List<IComponent> badstateOperate;
    protected List<IComponent> deadOperate;
    protected List<IComponent> deadNextOperate;

    public Subject<Namo> OnDie;
    public Subject<Namo> OnDieOther;
    public Subject<Namo> OnDieCheck;
    public Subject<Namo> OnSkill1Use;
    public Subject<Namo> OnSkill2Use;
    public Subject<Namo> OnSkill3Use;
    public Subject<(Namo, float)> OnHitDamage;
    public Subject<Namo> OnAttack;
    public Subject<AttThrowObject> OnCreateAttObj;
    public Subject<AttThrowObject> OnCreateAttObjSkill;
    public Subject<int> OnDropGold;
    public Subject<float> OnChangeAttDamage;
    public Subject<List<float>> OnDebugAttackStat;
    public Subject<float> OnChangeHpm;
    public Subject<BufBase> OnGetBuff;
    public Subject<AttObject> OnCreateInjectionAttObj;
    public Subject<Namo> OnSummonNamo;

    protected Dictionary<NamoStat.StatType, Dictionary<int, modifierStat>> modifierStats = new Dictionary<NamoStat.StatType, Dictionary<int, modifierStat>>();
    protected Dictionary<NamoStat.StatType, int> modifierIndex = new Dictionary<NamoStat.StatType, int>();

    protected List<float> cooltimeCount;

    protected Vector3 targetPos;
    [SerializeField] protected float hp;
    protected float hpm;
    protected float shield;
    protected Rigidbody2D body;
    protected Animator animator;
    protected float distance;
    protected float targetDistance;

    protected int deckPos;
    protected float damageScore;

    protected float xSpeed;
    protected float ySpeed;

    protected float critical;//100�� 100��
    protected float criticalDamage;//ũ��

    protected float moveSpeed;
    protected float baseMoveSpeed;
    protected float bufMoveSpeed;

    protected bool skillBool1;
    protected bool skillBool2;
    protected bool skillBool3;

    protected bool skillBlock;

    protected float skillSetCoolTime1;
    protected float skillSetCoolTime2;
    protected float skillSetCoolTime3;

    protected Vector2 forceSetPos;

    protected float def;
    protected Dictionary<AttType, float> resistGuard = new Dictionary<AttType, float>();
    protected List<BufBase> attackBufList = new List<BufBase>();
    protected PoisonComponent poisonComponent;

    protected bool active;

    protected float namoSize;

    //공격력 공식 관련 변수들
    protected float attDamage;//공격력 게이지
    protected float finalDamage;//공격력 퍼센트
    protected float bufDamage;//버프로 인한 추가 최종뎀
    protected float blessFinalDamage;//축복 최종뎀
    protected float blessPlusDamage;//축복 추가 데미지+
    protected float blessFinalHp;//축복 최종체력
    protected float baseHpm = -1;//기본 체력
    protected float getFinalHitDamage; //받는뎀 최종 퍼센트 곱적용
    protected float getFinalHitDamagePlus;//받는뎀 최종 퍼센트 합적용

    protected float healPercent;

    protected float life; // 시간제한 수명, -1이면 무제한
    protected Namo parentNamo;//소환수의 경우 소환한 놈
    /// <summary>다른 유닛이 소환한 유닛인지(SetParent로 소환자가 정해짐). 읽기 전용, 검투사 '투기장의 법칙'에서 쓴다.</summary>
    public bool IsSummoned => parentNamo != null;
    protected List<Namo> childNamoList = new List<Namo>();//소환수 리스트
    protected List<IAura> auraList = new List<IAura>();//오라 리스트

    protected float ignoreGuard = 0;
    protected float plusDamage = 0;//메이플 데미지% 와 같은 포지션

    [HideInInspector]public bool isShadow;
    [HideInInspector]public bool isTaunt;
    [HideInInspector]public bool poisonDamageDisabled;

    protected int gold;

    protected float isEnemyHitdamage;//if you attack enemy, this value is damage
    protected Namo isHitEnemy;//if you attack enemy, this value is enemy

    protected float skill1Damage;//스킬 데미지 = 5 = 5%
    protected float skill2Damage;
    protected float skill3Damage;
    protected float skill1CoolTime; // 감소량 = 5 = 5%
    protected float skill2CoolTime;
    protected float skill3CoolTime;

    protected float animationSpeed;
    protected float bufAnimationSpeed = 1f;

    protected float knockbackGuard = 0f;
    [HideInInspector]public float KnockBackGuard => knockbackGuard;

    protected int grade;
    protected int timer;

    [SerializeField] private int objMax = 5;

    CompositeDisposable disposable = new CompositeDisposable();

    public Namo()
    {
        poisonComponent = new PoisonComponent(this);
    }
    public namoAbilityStat GetAbilityStat()
    {
        return abilityStat;
    }
    public int GetId()
    {
        return id;
    }

    public void OnOff(bool on)
    {
        if (!on)
        {
            baseMoveSpeed = 0;
        }
        else
        {
            baseMoveSpeed = 1;
        }
    }
    public float GetTimeScale()
    {
        return GetStat(NamoStat.StatType.TimeScale) * Time.deltaTime;
    }

    public NemoInfoDatabase.NemoStatData GetStatData()
    {
        return statData;
    }

    public Team GetMyTeam()
    {
        if (transform.parent.name == "White") return Team.White;
        else return Team.Black;
    }
    virtual public void Operate()
    {

    }    public void AddTimer(float cooltime, UnityAction action)
    {
        disposable.Add(Observable.Timer(System.TimeSpan.FromSeconds(cooltime)).Subscribe(_ => action()));
    }
    public void SetImage(Sprite wbody = null, Sprite wrightHand = null, Sprite wleftHand = null, Sprite bbody = null, Sprite brightHand = null, Sprite bleftHand = null)
    {
        if (GetMyTeam() == Team.White)
        {
            if (wbody != null) GetComponent<SpriteRenderer>().sprite = wbody;
            if (wleftHand != null) transform.GetChild(1).GetComponent<SpriteRenderer>().sprite = wleftHand;
            if (wrightHand != null) transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = wrightHand;
        }
        else
        {
            if (bbody != null) GetComponent<SpriteRenderer>().sprite = bbody;
            if (bleftHand != null) transform.GetChild(1).GetComponent<SpriteRenderer>().sprite = bleftHand;
            if (brightHand != null) transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = brightHand;
        }
    }

    public bool Skill1() { return skillBool1; }
    public bool Skill2() { return skillBool2; }
    public bool Skill3() { return skillBool3; }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.tag != "Namo") return;
        NamoPush(collision.transform);
    }
    public int GetGrade()
    {
        return grade;
    }
    public int GetGradeSkill()
    {
        if (grade < 2) return 0;
        return grade - 2;
    }
    public void SetGold(int gold)
    {
        this.gold = gold;
    }
    protected virtual void InitializeStat()
    {
        damageScore = 0;
        active = true;
        xSpeed = 0;
        ySpeed = 0;
        SetSize(1);
        baseMoveSpeed = 1;
        animationSpeed = 1;
        getFinalHitDamage = 1;
        getFinalHitDamagePlus = 0;
        blessFinalDamage = 1;
        blessPlusDamage = 0;
        blessFinalHp = 1;
        bufDamage = 1;
        def = 0;
        knockbackGuard = 0;
        life = -1;
        parentNamo = null;
        childNamoList = new List<Namo>();
        auraList = new List<IAura>();
        attackBufList = new List<BufBase>();
        isShadow = false;
        isTaunt = false;
        poisonDamageDisabled = false;
        SetDef(0);
        forceSetPos = Vector2.right * 1000;
        targetDistance = 99999;
        poisonComponent.Clear();
        isSkill1 = true;
        isSkill2 = true;
        isSkill3 = true;
        critical = 10;
        criticalDamage = 50;
        healPercent = 100;
        SetTargetDis(99999);
        SetTargetPos(transform.position);
        SetTargetNamo(null);
        abilityStat = new namoAbilityStat();
        modifierIndex = new Dictionary<NamoStat.StatType, int>();
        foreach (NamoStat.StatType statType in Enum.GetValues(typeof(NamoStat.StatType)))
        {
            modifierIndex.Add(statType, 0);
        }
        modifierStats = new Dictionary<NamoStat.StatType, Dictionary<int, modifierStat>>();
        foreach (NamoStat.StatType statType in Enum.GetValues(typeof(NamoStat.StatType)))
        {
            modifierStats.Add(statType, new Dictionary<int, modifierStat>());
        }
        StatAdd(new modifierStat()
        {
            statType = NamoStat.StatType.k_Poison,
            type = NamoStat.ModifierType.Additive,
            value = -1,
            layer = StatLayer.Additive,
        });
        StatAdd(new modifierStat()
        {
            statType = NamoStat.StatType.k_Shield,
            type = NamoStat.ModifierType.Additive,
            value = -1,
            layer = StatLayer.Additive,
        });
        StatAdd(new modifierStat()
        {
            statType = NamoStat.StatType.k_Grow,
            type = NamoStat.ModifierType.Additive,
            value = -1,
            layer = StatLayer.Additive,
        });
        StatAdd(new modifierStat()
        {
            statType = NamoStat.StatType.k_Fire,
            type = NamoStat.ModifierType.Additive,
            value = -1,
            layer = StatLayer.Additive,
        });
        StatAdd(new modifierStat()
        {
            statType = NamoStat.StatType.k_Electric,
            type = NamoStat.ModifierType.Additive,
            value = -1,
            layer = StatLayer.Additive,
        });

        resistGuard = new Dictionary<AttType, float>();
        foreach (AttType attType in Enum.GetValues(typeof(AttType)))
        {
            resistGuard.Add(attType, 0);
        }
        ResetStatBase();
        InitStatBase();
        skillBlock = false;
        gold = 0;
    }
    protected virtual void InitializePosition()
    {
        animationQueue = new Queue<Tuple<string, UnityAction>>();
        GetComponent<Collider2D>().enabled = false;
        Timer.AddTimer(0.1f, () =>
        {
            if (this == null || gameObject == null) return; // 객체가 파괴되었는지 체크
            if (TryGetComponent<Collider2D>(out var collider))
            {
                collider.enabled = true;
            }
        });
        if (GetMyTeam() == Team.White)
        {
            transform.rotation = Quaternion.Euler(0, 0, 0);
        }
        else
        {
            transform.rotation = Quaternion.Euler(0, 0, 180);
        }
    }
    protected virtual void InitializeReferences()
    {
        l_hand = transform.GetChild(1);
        r_hand = transform.GetChild(0);
        l_hand.GetComponent<AttHandObject>().HandInit();
        r_hand.GetComponent<AttHandObject>().HandInit();
        hpbar = transform.GetChild(2);
        shieldbar = transform.GetChild(3).GetChild(0);
        hpbarOutline = transform.GetChild(3);
        debuf = transform.GetChild(4);
        HpBarSet();
        // 스팀판 가로 전장: 체력바를 화면 기준으로 세운다(SteamLandscape).
        if (SteamLandscape.Enabled && GetComponent<SteamHpBarUpright>() == null)
            gameObject.AddComponent<SteamHpBarUpright>().Init(hpbar, hpbarOutline);
    }
    protected virtual void InitializeEventSubjects()
    {
        OnDie = new Subject<Namo>();
        OnDieOther = new Subject<Namo>();
        OnDieCheck = new Subject<Namo>();
        OnSkill1Use = new Subject<Namo>();
        OnSkill2Use = new Subject<Namo>();
        OnSkill3Use = new Subject<Namo>();
        OnHitDamage = new Subject<(Namo, float)>();
        OnAttack = new Subject<Namo>();
        OnGetBuff = new Subject<BufBase>();
        OnCreateInjectionAttObj = new Subject<AttObject>();
        OnSummonNamo = new Subject<Namo>();
        OnCreateAttObj = new Subject<AttThrowObject>();
        OnCreateAttObjSkill = new Subject<AttThrowObject>();
        OnChangeAttDamage = new Subject<float>();
        OnDebugAttackStat = new Subject<List<float>>();
        OnChangeHpm = new Subject<float>();
        OnDropGold = new Subject<int>();
    }
    protected virtual void InitializeListAndDict()
    {
        cooltimeCount = new List<float>();
        cooltimeCount.Add(0);
        cooltimeCount.Add(0);
        cooltimeCount.Add(0);
        bufList = new List<BufBase>();
        damageChains = new List<IDamageChain>();
        damageAttackerChains = new List<IDamageAttackerChain>();
        attObjectChains = new List<IAttObjectChain>();
        summonChains = new List<ISummonChain>();
        auraChains = new List<IAuraChain>();
        startOperate = new List<IComponent>();
        updateOperate = new List<IComponent>();
        fixedUpdateOperate = new List<IComponent>();
        hitEnemyOperate = new List<IComponent>();
        startNormalAttackOperate = new List<IComponent>();
        takeDamageOperate = new List<IComponent>();
        badstateOperate = new List<IComponent>();
        deadOperate = new List<IComponent>();
        deadNextOperate = new List<IComponent>();

        body = GetComponent<Rigidbody2D>();
        bufSprite = new Dictionary<Type, Sprite>();
    }
    protected virtual void InitializeCoolTime()
    {
        if (id == -1) return;
        SkillInfoDatabase skillInfoDatabase = DatabaseCenter.Get<SkillInfoDatabase>();

        skillSetCoolTime1 = skillInfoDatabase.GetSkillInfo(id).skill1_cooltime;
        skillSetCoolTime2 = skillInfoDatabase.GetSkillInfo(id).skill2_cooltime;
        skillSetCoolTime3 = skillInfoDatabase.GetSkillInfo(id).skill3_cooltime;
    }
    protected virtual void InitializeSkillFactor()
    {
        if (id == -1) return;
        int star = 0;
        SkillInfoDatabase skillInfoDatabase = DatabaseCenter.Get<SkillInfoDatabase>();
        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        grade = 0;
        if (id >= 1000 && id <= 2000)
        {
            // 스팀판: 적으로 나온 네모는 플레이어 숙련을 따르지 않고 등급 3(계수 a)으로 고정(docs/steam/PLAN.md 2-9).
            int nemoGrade = SteamMode.Enabled && transform.parent != null && GetMyTeam() == Team.Black ? SteamMeta.STAT_GRADE : userNemoDB.GetNemoGrade(id);
            star = nemoGrade;
            star -= 3;
            if (star < 0) star = 0;
            if (star > 2) star = 2;
            grade = nemoGrade - 1;
        }
        if (id != -1 && id <= 2000)
        {
            skill1Factor = new float[3]{skillInfoDatabase.GetSkillInfo(id).GetFactor(0,1,star),
        skillInfoDatabase.GetSkillInfo(id).GetFactor(0,2,star),
        skillInfoDatabase.GetSkillInfo(id).GetFactor(0,3,star)};
            skill2Factor = new float[3]{skillInfoDatabase.GetSkillInfo(id).GetFactor(1,1,star),
        skillInfoDatabase.GetSkillInfo(id).GetFactor(1,2,star),
        skillInfoDatabase.GetSkillInfo(id).GetFactor(1,3,star)};
            skill3Factor = new float[3]{skillInfoDatabase.GetSkillInfo(id).GetFactor(2,1,star),
        skillInfoDatabase.GetSkillInfo(id).GetFactor(2,2,star),
        skillInfoDatabase.GetSkillInfo(id).GetFactor(2,3,star)};

            if (GetSkillCoolDown(0) < 1000)
            {
                isSkill1 = false;
                AddSkillCool(GetSkillCoolDown(0) * (100 - skill1CoolTime) / 100f / 2, 0);
            }
            if (GetSkillCoolDown(1) < 1000)
            {
                isSkill2 = false;
                AddSkillCool(GetSkillCoolDown(1) * (100 - skill2CoolTime) / 100f / 2, 1);
            }
            if (GetSkillCoolDown(2) < 1000)
            {
                isSkill3 = false;
                AddSkillCool(GetSkillCoolDown(2) * (100 - skill3CoolTime) / 100f / 2, 2);
            }
        }
    }
    protected virtual void InitializeAnimator()
    {
        animator = GetComponent<Animator>();
        GetAnimator().speed = 1;
        GetAnimator().Play("Namo_Idle",0,0);
        ResetQueueAnimation();
    }
    protected virtual void InitializeObjectReset()
    {
        for (int i = objMax; i < transform.childCount; i++)
        {
            Destroy(transform.GetChild(i).gameObject);
        }
        for (int i = 0; i < 5; i++)
        {
            debuf.GetChild(i).gameObject.SetActive(false);
        }
    }
    public virtual void Init()
    {
        gameObject.SetActive(true);
        InitializeStat();
        InitializePosition();
        InitializeReferences();
        InitializeListAndDict();

        InitializeEventSubjects();
        InitializeAnimator();

        InitializeCoolTime();
        InitializeSkillFactor();

        AddInitUpdateOperate();

        InitializeObjectReset();
    }
    protected void HpBarSet()
    {
        if (GetMyTeam() == Team.White)
        {
            hpbar.GetComponent<SpriteRenderer>().color = Color.green;
        }
        else
        {
            hpbar.GetComponent<SpriteRenderer>().color = Color.red;
        }
        hpbar.gameObject.SetActive(false);
        hpbarOutline.gameObject.SetActive(false);
    }
    public virtual void AddInitUpdateOperate()
    {
        updateOperate.Add(new NamoKnockBackMove(this, this));
        updateOperate.Add(new NamoStateTime(this, this));
        updateOperate.Add(new NamoMapOutCheck(this, this));
        updateOperate.Add(new NamoSetForcePos(this, this));
        updateOperate.Add(new NamoRegen(this, this));
        hitEnemyOperate.Add(new NamoHpDrain(this, this));
    }
    public bool StateCheck(IComponent deco)//매 프레임마다 검사하는 구조로써 개선 필요함.(시간복잡도 손해해)
    {
        if (deco is MoveDeco)
        {
            if (IsState<DeMoveBuf>() == true) return false;
        }
        if (deco is ThinkDeco)
        {
            if (IsState<DeThinkBuf>() == true) return false;
        }
        if (deco is SkillDeco)
        {
            if (IsState<DeSkillBuf>() == true) return false;
        }
        if (deco is ActionDeco)
        {
            if (IsState<DeActionBuf>() == true) return false;
        }
        return true;
    }

    public GameObject SummonAttackObj(GameObject G, Transform trans = null)
    {
        GameObject T = BattlePullingManager.InstantiatePulling(G, trans);
        T.transform.localScale = Vector3.one * GetSize();
        return T;
    }

    public void AttackObjChain(AttObjectChainData attObj)
    {
        if(attObj.isInjection == true)
        {
            OnCreateInjectionAttObj.OnNext(attObj.attObject);
        }
        foreach (var chain in attObjectChains)
        {
            chain.OnDamageChain(attObj);
        }
    }
    public void OnInit()
    {
        foreach (var operate in startOperate)
        {
            if (StateCheck(operate))
                operate.Operate();
        }
    }
    public virtual void Update()
    {
        if (!active) return;
        //Debug.Log(hpm);
        SetTotalAnimationSpeed(GetTimeScale() * (1 / Time.deltaTime) * GetAnimationSpeed());
        DownCool();
        if(life > 0)
        {
            life -= Time.deltaTime;
            if (life <= 0)
            {
                SetDie();
            }
        }
        poisonComponent.Update(Time.deltaTime);
        foreach (var operate in updateOperate)
        {
            if (StateCheck(operate))
                operate.Operate();
        }
    }
    public void FixedUpdate()
    {
        if (!active) return;
        foreach (var operate in fixedUpdateOperate)
        {
            if (StateCheck(operate))
                operate.Operate();
        }
    }
    private void OnDisable()
    {
        disposable.Clear();
    }
}

public abstract class EnemyNamo : Namo
{
    protected override void InitializeCoolTime()
    {
        skillSetCoolTime1 = 0;
        skillSetCoolTime2 = 0;
        skillSetCoolTime3 = 0;
    }
    protected override void InitializeSkillFactor()
    {
        skill1Factor = new float[3]{0,0,0};
        skill2Factor = new float[3]{0,0,0};
        skill3Factor = new float[3]{0,0,0};
    }
}
