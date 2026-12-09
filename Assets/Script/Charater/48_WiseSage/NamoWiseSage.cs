using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 보석술사(1048, 처음 이름 현자라 클래스 이름은 NamoWiseSage, 4성 원거리 서포터, 스테이지용). 기획 docs/units/new_units_2026_10.md.
/// 프리팹은 치유사(Namo_Healer) 복사본이라 애니메이션 이벤트(CreateAttObj, Heal, PlayHeal, CreateAttObjEffect)를 같은 이름으로 둔다.
/// 1 결정 파열: 적이 가장 많은 곳에 범위 피해 + 3초 둔화.
/// 2 수호 결정: 체력 40% 이하 아군 중 비율이 가장 낮은 아군에게 회복 + 받는 피해 감소(4초, 그 아군이 처치하면 +1초, 최대 6초).
/// 3 프리즘 난사: 적이 쓰러질 때마다 빛 조각(souls) 1개, 5개가 되면 프리즘탄 5발 + 아군 전체 공격속도 증가(2.5초) 후 0으로.
/// 판 안에서 무한히 쌓이는 효과는 없다(사용자 요청).
/// </summary>
public class NamoWiseSage : Namo
{
    [SerializeField] private Sprite whiteNamo;
    [SerializeField] private Sprite blackNamo;
    [SerializeField] private Sprite whiteLeftHand;
    [SerializeField] private Sprite whiteRightHand;
    [SerializeField] private Sprite blackLeftHand;
    [SerializeField] private Sprite blackRightHand;
    [SerializeField] private GameObject attackObj;
    [SerializeField] private GameObject attackObjExp;
    [SerializeField] private Sprite attackObjSprite;
    [SerializeField] private Sprite explodeObjSprite;
    [SerializeField] private Sprite prismSprite;
    [SerializeField] private GameObject healOtherEffect;
    [SerializeField] private GameObject hitEffect;

    private const float RESCUE_HP_RATIO = 0.4f;
    private const float GUARD_TIME = 4f;
    private const float GUARD_TIME_MAX = 6f;
    // 프리즘 난사: 처음엔 10개마다 10발 + 5초였다가, 자주 터지는 편이 낫다고 해서(2026-10-23 사용자) 5개마다 5발 + 2.5초로.
    // 처치 1마리당 피해와 공격속도 버프가 켜져 있는 시간 비율은 그대로다.
    private const int SOUL_MAX = 5;
    private const float SOUL_BUFF_TIME = 2.5f;

    private int souls;
    private NamoEnemyWatcher enemyWatcher;
    // 수호 결정 중인 아군과 남은 시간(처치하면 +1초).
    private readonly Dictionary<Namo, float> guarded = new Dictionary<Namo, float>();

    public int Souls => souls;

    public override void Init()
    {
        id = 1048;
        base.Init();
        SetImage(whiteNamo, whiteRightHand, whiteLeftHand, blackNamo, blackRightHand, blackLeftHand);

        souls = 0;
        guarded.Clear();
        enemyWatcher = new NamoEnemyWatcher(this, OnEnemyDie);
        if (Skill1()) updateOperate.Add(new SkillBase(this, this, OnSkill1, 0, null, addDis: 0.5f));
        if (Skill2()) updateOperate.Add(new WiseSageRescueSkill(this, this));

        updateOperate.Add(new NamoFindEnemy(this, this));
        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        updateOperate.Add(new NamoNormalAttack(this, this, "Namo_MagicAttack"));
    }

    public override void Update()
    {
        base.Update();
        enemyWatcher?.Tick();
        if (guarded.Count > 0) UpdateGuards();
    }

    // ---------- 1 결정 파열 ----------

    public void OnSkill1()
    {
        // 적이 가장 많이 모인 곳: 각 적 주변 0.8 안에 있는 적 수가 가장 많은 적의 위치
        var enemies = NamoEnemyWatcher.GetEnemies(this);
        if (enemies.Count == 0) return;
        Vector3 best = enemies[0].transform.position;
        int bestCount = -1;
        foreach (var a in enemies)
        {
            int count = 0;
            foreach (var b in enemies) if ((a.transform.position - b.transform.position).sqrMagnitude < 0.64f) count++;
            if (count > bestCount) { bestCount = count; best = a.transform.position; }
        }

        GameObject G = SummonAttackObj(attackObjExp);
        AttExplodeObject att = G.transform.GetComponent<AttExplodeObject>();
        att.SetDefault(this, 1, GetMyTeam(), explodeObjSprite, best, speed: 0, persent: GetSkillFactorSkill1(0) * GetSkillDamagePersent(0));
        att.meetDestroy = false;
        att.transform.localScale = Vector3.one * 2f;
        att.SetHitEffect(hitEffect, false, 507);
        // 판정(0.33~0.5초에 콜라이더 켜기, 반지름)은 원래 폭발 애니메이션이 맡고, 보이는 모습만 JellyMotion(Snap)이 바꾼다.
        // 이 애니메이션을 빼면 콜라이더가 꺼진 채로 남아 피해가 들어가지 않는다(2026-10-23 수정).
        att.SetAnimation("ExplodeAnimator");
        float slowTime = GetSkillFactorSkill1(1);
        att.SetAttackDebuf(() => new DebufMoveSpeedBuf(this, slowTime, -0.5f));
        AttackObjChain(new AttObjectChainData()
        {
            myNamo = this,
            attObject = att,
            attType = AttType.Explode,
            isInjection = false,
            isCopy = false
        });
    }

    // ---------- 2 수호 결정 ----------

    /// <summary>체력 40% 이하 아군 중 비율이 가장 낮은 아군. 없으면 null.</summary>
    public Namo FindRescueTarget()
    {
        Namo target = null;
        float lowest = RESCUE_HP_RATIO;
        foreach (var ally in NamoEnemyWatcher.GetAllies(this))
        {
            float ratio = ally.GetHp() / ally.GetHpm();
            if (ratio <= lowest) { lowest = ratio; target = ally; }
        }
        return target;
    }

    public void Rescue(Namo ally)
    {
        GameObject G = SummonAttackObj(healOtherEffect, ally.GetMyTransform());
        G.transform.localPosition = Vector3.zero;
        ally.GetHeal(ally.GetHpm() * GetSkillFactorSkill2(0) / 100f);
        float def = GetSkillFactorSkill2(1);
        if (!guarded.ContainsKey(ally)) ally.AddDef(def);
        guarded[ally] = GUARD_TIME;
        PlayHeal();
    }

    private readonly List<Namo> guardKeys = new List<Namo>();
    private void UpdateGuards()
    {
        guardKeys.Clear();
        guardKeys.AddRange(guarded.Keys);
        float def = GetSkillFactorSkill2(1);
        foreach (var ally in guardKeys)
        {
            float left = guarded[ally] - Time.deltaTime;
            if (left <= 0 || ally == null || !ally.gameObject.activeInHierarchy)
            {
                if (ally != null) ally.AddDef(-def);
                guarded.Remove(ally);
            }
            else guarded[ally] = left;
        }
    }

    // ---------- 3 프리즘 난사 + 수호 결정 연장 ----------

    private void OnEnemyDie(Namo enemy)
    {
        // 수호 결정: 방벽 중인 아군이 처치했는지는 알 수 없어서, 방벽 중 적이 쓰러지면 방벽 받은 아군 모두 +1초(최대 6초).
        if (guarded.Count > 0)
        {
            guardKeys.Clear();
            guardKeys.AddRange(guarded.Keys);
            foreach (var ally in guardKeys) guarded[ally] = Mathf.Min(guarded[ally] + 1f, GUARD_TIME_MAX);
        }

        if (!Skill3()) return;
        souls++;
        if (souls < SOUL_MAX) return;
        souls = 0;
        StartCoroutine(SoulRelease());
    }

    private IEnumerator SoulRelease()
    {
        float speed = GetSkillFactorSkill3(1) / 100f;
        foreach (var ally in NamoEnemyWatcher.GetAllies(this))
        {
            ally.AddState(new AnimationSpeedBuf(ally, SOUL_BUFF_TIME, speed));
        }
        for (int i = 0; i < SOUL_MAX; i++)
        {
            var enemies = NamoEnemyWatcher.GetEnemies(this);
            if (enemies.Count == 0) yield break;
            Namo target = enemies[Random.Range(0, enemies.Count)];
            GameObject G = SummonAttackObj(attackObj);
            AttThrowObject att = G.transform.GetComponent<AttThrowObject>();
            att.SetDefault(this, 1, GetMyTeam(), prismSprite != null ? prismSprite : attackObjSprite, transform.position, speed: 3, persent: GetSkillFactorSkill3(0) * GetSkillDamagePersent(2));
            att.meetDestroy = true;
            Vector3 toTarget = target.transform.position - transform.position;
            att.transform.rotation = Quaternion.LookRotation(Vector3.forward, toTarget);
            // 평타와 같은 보석이라 발동이 안 보였다(2026-10-23 사용자). 크기는 판정이 바뀌니 그대로 두고, 밝은 보석(prismSprite)에 한 발마다 무지개 색을 입힌다.
            Color prism = Color.HSVToRGB(i / (float)SOUL_MAX, 0.6f, 1f);
            G.GetComponent<SpriteRenderer>().color = prism;
            att.SetStartTrail(prism);
            att.SetEndTrail(Color.white);
            att.SetHitEffect(hitEffect, true, 504);
            AttackObjChain(new AttObjectChainData()
            {
                myNamo = this,
                attObject = att,
                attType = AttType.Throw,
                isInjection = false,
                isCopy = false
            });
            yield return new WaitForSeconds(0.05f);
        }
    }

    // ---------- 평타·애니메이션 이벤트(치유사 프리팹) ----------

    public void CreateAttObj()
    {
        GameObject G = SummonAttackObj(attackObj);
        AttThrowObject att = G.transform.GetComponent<AttThrowObject>();
        att.SetDefault(this, 1, GetMyTeam(), attackObjSprite, transform.position, speed: 3);
        att.meetDestroy = true;
        att.transform.rotation = transform.rotation;
        G.GetComponent<SpriteRenderer>().color = Color.white; // 프리즘 난사가 풀에 남긴 색을 지운다
        att.SetStartTrail(new Color(0.45f, 1f, 0.55f)); // 초록 꼬리
        att.SetEndTrail(new Color(0.85f, 1f, 0.88f));
        att.SetHitEffect(hitEffect, true, 504);
        OnCreateAttObj.OnNext(att);
        AttackObjChain(new AttObjectChainData()
        {
            myNamo = this,
            attObject = att,
            attType = AttType.Throw,
            isInjection = false,
            isCopy = false
        });
    }

    public void CreateAttObjEffect()
    {
    }

    public void Heal()
    {
    }

    public void PlayHeal()
    {
        EventBroadcaster.Broadcast(new PlaySFX(506, transform.position));
    }
}

/// <summary>보석술사 2 수호 결정: 쿨타임이 돌았고 지킬 아군이 있을 때만 발동(쿨타임은 발동했을 때만 쓴다).</summary>
public class WiseSageRescueSkill : SkillDeco
{
    private readonly NamoWiseSage sage;

    public WiseSageRescueSkill(IComponent component, NamoWiseSage sage) : base(component)
    {
        this.sage = sage;
    }

    public override void Operate()
    {
        if (!sage.IsSkill(1)) return;
        Namo target = sage.FindRescueTarget();
        if (target == null) return;
        sage.UseSkill(1);
        sage.Rescue(target);
    }
}
