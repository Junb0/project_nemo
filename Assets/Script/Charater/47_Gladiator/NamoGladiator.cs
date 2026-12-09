using System.Collections;
using UnityEngine;

/// <summary>
/// 검투사(1047, 3성 근접 딜러, PVP용). 기획 docs/units/new_units_2026_10.md.
/// 프리팹은 신성검사(Namo_ShineSword) 복사본에서 시작했지만, 평타는 검투사 전용 애니메이터(Animation/Unit/47_Gladiator)의
/// 평범한 한 번 베기 "Gladiator_Attack"(0.55초, 이벤트 BaseHandAttack·PlaySoundEffect)를 쓴다(2026-10-22 사용자: 신성검사 3연타·빛나는 휘두르기 제거).
/// 0.55초에 한 번은 예전 1.65초에 세 번과 초당 피해가 같다.
/// 1 결투 선언: 공격력이 가장 높은 적에게 0.2초 동안 달려가(순간이동 아님, 잔상) 큰 베기 한 번 + 4초간 받는 피해 증가.
///   한 번 베기 피해 = 예전 3연타 합과 같게(받는 피해 증가를 먼저 걸고 계수 × (3+2d)/(1+d)). 연출은 GladiatorFx(잔상·초승달 베기 궤적).
/// 2 투기장의 법칙: 소환수·분신에게 주는 피해 증가, 맞은 적의 회복량 감소(GladiatorArenaLawChain).
/// 3 관중의 열광: 아레나에서 적이 쓰러질 때마다 공격력 증가·체력 회복(최대 4중첩).
/// </summary>
public class NamoGladiator : Namo
{
    [SerializeField] private Sprite whiteNamo;
    [SerializeField] private Sprite blackNamo;
    [SerializeField] private Sprite whiteLeftHand;
    [SerializeField] private Sprite whiteRightHand;
    [SerializeField] private Sprite blackLeftHand;
    [SerializeField] private Sprite blackRightHand;
    [SerializeField] private Sprite whiteRightSwing;
    [SerializeField] private Sprite blackRightSwing;
    [SerializeField] private GameObject effect;
    [SerializeField] private GameObject attackObj;
    [SerializeField] private Sprite slashSprite;

    private const int MAX_CHEER_STACK = 4;
    private const float DASH_TIME = 0.2f;
    private int cheerStack;
    private NamoEnemyWatcher enemyWatcher;

    public override void Init()
    {
        id = 1047;
        base.Init();
        SetImage(whiteNamo, whiteRightHand, whiteLeftHand, blackNamo, blackRightHand, blackLeftHand);

        cheerStack = 0;
        enemyWatcher = null;
        if (Skill1()) updateOperate.Add(new SkillBase(this, this, OnSkill1, 0, null, addDis: 2.5f));
        if (Skill2()) AddDamageAttackerChain(new GladiatorArenaLawChain(this));
        if (Skill3() && IsArena()) enemyWatcher = new NamoEnemyWatcher(this, OnEnemyDie);

        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        updateOperate.Add(new NamoFindEnemy(this, this));
        updateOperate.Add(new NamoNormalAttack(this, this, "Gladiator_Attack"));
    }

    private static bool IsArena()
    {
        return NormalStageSystem.STAGE_TYPE == StageType.RANKPVP || NormalStageSystem.STAGE_TYPE == StageType.PVP;
    }

    public override void Update()
    {
        base.Update();
        enemyWatcher?.Tick();
    }

    // ---------- 1 결투 선언 ----------

    public void OnSkill1()
    {
        Namo target = null;
        foreach (var enemy in NamoEnemyWatcher.GetEnemies(this))
        {
            if (target == null || enemy.GetOnlyAttDamage() > target.GetOnlyAttDamage()) target = enemy;
        }
        if (target == null) return;
        StartCoroutine(DuelCoroutine(target));
    }

    private IEnumerator DuelCoroutine(Namo target)
    {
        // 대상 바로 앞까지 DASH_TIME 동안 달려간다(움직이는 대상을 따라간다).
        EventBroadcaster.Broadcast(new PlaySFX(508, transform.position));
        Vector3 start = transform.position;
        var body = GetComponent<SpriteRenderer>();
        float t = 0f, nextGhost = 0f;
        while (t < DASH_TIME)
        {
            if (target == null || !target.gameObject.activeInHierarchy || target.GetHp() <= 0) yield break;
            t += Time.deltaTime;
            Vector3 dir = (start - target.transform.position).normalized;
            if (dir == Vector3.zero) dir = Vector3.down;
            Vector3 end = target.transform.position + dir * 0.3f;
            transform.position = Vector3.Lerp(start, end, Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / DASH_TIME)));
            if (t >= nextGhost) { GladiatorFx.SpawnGhost(body); nextGhost = t + 0.035f; }
            yield return null;
        }

        if (target == null || !target.gameObject.activeInHierarchy || target.GetHp() <= 0) yield break;
        // 큰 베기 한 번: 예전 3연타 합(계수 × 3)을 한 번에
        Vector3 slashDir = target.transform.position - start;
        if (slashDir == Vector3.zero) slashDir = Vector3.up;
        GladiatorFx.SpawnSlash(slashSprite, body, target.transform.position, slashDir, 1.1f * GetSize());
        PlaySoundEffect();
        EventBroadcaster.Broadcast(new PlaySFX(524, transform.position));
        // 예전: 1타 h + (받는 피해 증가 d가 걸린) 2·3타 → h(3 + 2d). 지금은 증가를 먼저 걸고 한 방이라 h(3 + 2d)/(1 + d)로 맞춘다.
        float d = GetSkillFactorSkill1(1) / 100f;
        target.AddState(new DebufHitDamageUpBuf(target, 4f, d));
        HitAt(target.transform.position, GetSkillFactorSkill1(0) * GetSkillDamagePersent(0) * (3f + 2f * d) / (1f + d), 0.6f);
    }

    private void HitAt(Vector3 position, float persent, float size)
    {
        GameObject G = BattlePullingManager.InstantiatePulling(AddressableLoader.Load<GameObject>("Nemo/AttackObj/AttackObj"));
        AttObject att = G.GetComponent<AttObject>();
        AttObject attObject = new AttThrowObjectBuilder().
            SetMyNamo(this).
            SetMyTeam(GetMyTeam()).
            SetAttType(AttType.Melee).
            SetPersent(persent).
            SetAttObject(att).
            SetSpeed(0).
            SetMeetDestroy(false).
            SetSize(Vector2.one * size * GetSize()).
            SetHitEffect(effect, false).
            SetSoundEffect(508).
            SetPosition(position).
            SetLife(0.1f).
            Build();

        AttackObjChain(new AttObjectChainData()
        {
            myNamo = this,
            attObject = attObject,
            attType = AttType.Melee,
            isInjection = false,
            isCopy = false
        });
    }

    // ---------- 3 관중의 열광 ----------

    private void OnEnemyDie(Namo enemy)
    {
        if (cheerStack >= MAX_CHEER_STACK || GetHp() <= 0) return;
        cheerStack++;
        StatAdd(new modifierStat()
        {
            statType = NamoStat.StatType.Damage,
            type = NamoStat.ModifierType.Additive,
            value = GetSkillFactorSkill3(0) / 100f,
            layer = StatLayer.FinalMultiply,
        });
        GetHeal(GetHpm() * GetSkillFactorSkill3(1) / 100f);
    }

    // ---------- 평타(애니메이션 이벤트) ----------

    public void PlaySoundEffect()
    {
        EventBroadcaster.Broadcast(new PlaySFX(508, transform.position));
    }

    public void BaseHandAttack()
    {
        GameObject G = SummonAttackObj(attackObj);
        AttObject att = G.GetComponent<AttObject>();
        AttObject attObject = new AttThrowObjectBuilder().
            SetMyNamo(this).
            SetMyTeam(GetMyTeam()).
            SetAttType(AttType.Melee).
            SetPersent(100).
            SetAttObject(att).
            SetSpeed(0).
            SetMeetDestroy(false).
            SetSize(Vector2.one * 0.5f * GetSize()).
            SetHitEffect(effect, false).
            SetSoundEffect(508).
            SetPosition(GetMyRightHand().position).
            SetLife(0.1f).
            Build();

        AttackObjChain(new AttObjectChainData()
        {
            myNamo = this,
            attObject = attObject,
            attType = AttType.Melee,
            isInjection = false,
            isCopy = false
        });
    }

    public void BaseHandAttackBig()
    {
        BaseHandAttack();
    }

    public void CreateAttObj()
    {
    }

    public void SetSwing(int t)
    {
        bool white = GetMyTeam() == Team.White;
        var hand = GetMyRightHand().GetComponent<SpriteRenderer>();
        if (t == 1)
        {
            PlaySoundEffect();
            hand.sprite = white ? whiteRightSwing : blackRightSwing;
        }
        else
        {
            hand.sprite = white ? whiteRightHand : blackRightHand;
        }
    }
}

/// <summary>검투사 2 투기장의 법칙: 소환수·분신에게 주는 피해 증가, 맞은 적의 회복량 감소(3초).</summary>
public class GladiatorArenaLawChain : IDamageAttackerChain
{
    private readonly Namo owner;

    public GladiatorArenaLawChain(Namo owner)
    {
        this.owner = owner;
    }

    public DamageChainData OnDamageChain(DamageChainData damageData)
    {
        Namo target = damageData.myNamo;
        if (target == null) return damageData;
        if (target.IsSummoned || target is CopyNamoCopy)
        {
            damageData.damage *= 1f + owner.GetSkillFactorSkill2(0) / 100f;
        }
        target.AddState(new HealBlockBuf(target, 3f, owner.GetSkillFactorSkill2(1)));
        return damageData;
    }
}
