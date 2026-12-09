using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UniRx;
using UnityEngine;

/// <summary>
/// 모의 아레나: 노멀 1-1 안에서 두 덱을 맞붙인다(실제 PVP에 들어가지 않아 레이팅·랭킹 기록이 없다).
/// PVP 규칙을 재현한다(Stage/PVP/PvpSystem.cs): 양쪽 체력 ×2, 10초 뒤부터 1초마다 양쪽 피해 +5%, 상대 배치는 위아래 뒤집기.
/// 양쪽 모두 같은 방식(NemoStatGetter.GetNemoStatData + Spawn)으로 소환해 계정의 실제 성장·장비를 그대로 쓴다.
/// 덱 교체 비교: 아군 덱의 한 자리를 후보 유닛으로 바꾸고, 빠진 유닛의 장비를 들어온 유닛에게 옮겨 낀다.
/// </summary>
public static class BalanceArenaPvp
{
    private const float RATIO = 5f;           // PvpSystem.ratio
    private const float ESCALATE_AFTER = 10f; // PvpSystem.AttackUp
    private const float ESCALATE_STEP = 0.05f;

    public class Result
    {
        public bool win, lose;
        public float elapsed;
        public int alliesAlive, enemiesAlive;
        public float allyHpRatio, enemyHpRatio;
        public Dictionary<int, float> damageByUnit = new Dictionary<int, float>(); // 아군 유닛 id → 적에게 준 피해(소환수 피해는 소환자에게)
        public float damageToSummons;
        public Dictionary<int, float> enemyDeathTime = new Dictionary<int, float>(); // 상대 덱 유닛 id → 쓰러진 시각(초)
        public float allyHealed, enemyHealed; // 덱 유닛 체력이 프레임 사이에 오른 양의 합(회복)
        public float allyMaxHpSum, enemyMaxHpSum;
    }

    private static NamoDeckCreate DeckCreate => BalanceArena.DeckCreate;

    /// <summary>아직 없거나 덜 키운 유닛을 레벨·등급 최대, 잠재 5등급으로 만든다(MaxOutAll과 같은 방식, 장비는 건드리지 않는다).</summary>
    public static void MaxOutUnits(IEnumerable<int> ids)
    {
        var nemoInfoDatabase = DatabaseCenter.Get<NemoInfoDatabase>();
        var userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        var abilityInfoDatabase = DatabaseCenter.Get<NemoAbilityInfoDatabase>();
        var abilityDatabase = DatabaseCenter.Get<NemoAbilityDatabase>();
        var nemoSave = (UserNemoDB.SaveData)typeof(UserNemoDB).GetField("saveData", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(userNemoDB);
        var abilitySave = (NemoAbilityDatabase.SaveData)typeof(NemoAbilityDatabase).GetField("saveData", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(abilityDatabase);
        foreach (int id in ids)
        {
            if (!nemoSave.nemoDataDic.ContainsKey(id)) nemoSave.nemoDataDic[id] = new UserNemoDB.NemoData(id);
            userNemoDB.SetLevel(id, UserNemoDB.MAX_LEVEL);
            userNemoDB.SetAddGrade(id, UserNemoDB.MAX_GRADE - nemoInfoDatabase.GetNemoInfo(id).grade);
            if (!abilitySave.nemoAbilityData.ContainsKey(id) || abilitySave.nemoAbilityData[id].selectAbility.Count == 0)
            {
                var data = new NemoAbilityDatabase.NemoAbilityData();
                var infos = abilityInfoDatabase.GetNemoAbilityInfos(id);
                if (infos != null) foreach (var info in infos) if (info != null) data.selectAbility.Add(info.id);
                abilitySave.nemoAbilityData[id] = data;
            }
        }
    }

    /// <summary>from이 낀 장비를 to에게 옮긴다(덱 교체 비교용). 되돌릴 목록을 돌려준다.</summary>
    public static List<(EquipmentData equip, int nemo, int slot)> MoveEquipment(int from, int to)
    {
        var moved = new List<(EquipmentData, int, int)>();
        if (from == to) return moved;
        var userEquipmentDB = DatabaseCenter.Get<UserEquipmentDB>();
        foreach (EquipmentData e in userEquipmentDB.EquipmentDatas.ToList())
        {
            if (e.equipmentingNemo != from) continue;
            int slot = GetSlot(e);
            moved.Add((e, from, slot));
            e.Equip(to, slot);
        }
        return moved;
    }

    public static void RestoreEquipment(List<(EquipmentData equip, int nemo, int slot)> moved)
    {
        foreach (var m in moved) m.equip.Equip(m.nemo, m.slot);
    }

    private static int GetSlot(EquipmentData e)
    {
        return e.equipmentIndex;
    }

    private static Vector3 Center
    {
        get
        {
            var center = (Transform)typeof(NamoDeckCreate).GetField("centerPos", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(DeckCreate);
            return center.position;
        }
    }

    /// <summary>업로드된 덱 스탯으로 소환할 유닛(랭커 방어 덱, PvpDeckConvert 형식).</summary>
    public class UnitSpec
    {
        public int id;
        public Vector2 pos;
        public NemoInfoDatabase.NemoStatData stat;
        public bool skill2 = true, skill3 = true;
        public bool awakened; // 방어 덱에 올라온 각성(상대일 때 NemoAwakening.MarkEnemy)
    }

    /// <summary>PvpDeckConvert 문자열을 소환 목록으로. 덱 좌표는 0~100.</summary>
    public static List<UnitSpec> FromPvpDeck(string deckString)
    {
        PvpDeck deck = PvpDeckConvert.ConvertToPvpDeck(deckString);
        var list = new List<UnitSpec>();
        for (int i = 0; i < deck.ids.Length; i++)
            list.Add(new UnitSpec { id = deck.ids[i], pos = deck.positions[i], stat = deck.nemoList[i].nemoStatData, skill2 = deck.nemoList[i].skill2Active, skill3 = deck.nemoList[i].skill3Active, awakened = deck.nemoList[i].awakened });
        return list;
    }

    /// <summary>한 자리를 다른 유닛으로 바꾼다. 같은 투자(장비·성장)를 줬다고 보고 업로드 스탯은 그대로, 유닛 고유 계수(공격·체력 계수, 사거리, 이동)만 후보 것으로.</summary>
    public static List<UnitSpec> Replace(List<UnitSpec> deck, int from, int to)
    {
        var def = DatabaseCenter.Get<NemoInfoDatabase>().GetNemoDefaultStat(to);
        return deck.Select(u =>
        {
            if (u.id != from || from == to) return u;
            var stat = u.stat;
            stat.attFactor = def.attFactor;
            stat.hpFactor = def.hpFactor;
            stat.range = def.range;
            stat.speed = def.speed;
            return new UnitSpec { id = to, pos = u.pos, stat = stat, skill2 = true, skill3 = true };
        }).ToList();
    }

    private static Namo SpawnSpec(UnitSpec u, bool enemy)
    {
        Vector2 p = enemy ? new Vector2(u.pos.x, 100 - u.pos.y) : u.pos;
        Vector3 pos = (Vector3)((p / 100f - new Vector2(0.5f, 0.5f)) * RATIO) + Center;
        var stat = u.stat;
        stat.hp *= 2f; // PvpSystem: 양쪽 체력 ×2
        var namo = DeckCreate.Spawn(u.id, pos, stat, NemoStageStatGetter.GetNull(), true, u.skill2, u.skill3, enemy ? Team.Black : Team.White);
        if (enemy) NemoAwakening.MarkEnemy(namo, u.awakened);
        return namo;
    }

    public static IEnumerator RunSpecs(List<UnitSpec> ally, List<UnitSpec> enemy, float duration, int seed, Result result)
    {
        return Run(null, null, duration, seed, result, ally, enemy);
    }

    private static Namo SpawnUnit(int id, Vector2 deckPos, bool enemy)
    {
        Vector2 p = enemy ? new Vector2(deckPos.x, 100 - deckPos.y) : deckPos;
        Vector3 pos = (Vector3)((p / 100f - new Vector2(0.5f, 0.5f)) * RATIO) + Center;
        NemoInfoDatabase.NemoStatData stat = NemoStatGetter.GetNemoStatData(id);
        stat.hp *= 2f;
        return DeckCreate.Spawn(id, pos, stat, NemoStageStatGetter.GetNull(), true, true, true, enemy ? Team.Black : Team.White);
    }

    /// <summary>한 판. ally/enemy는 (유닛 id, 덱 좌표 0~100).</summary>
    public static IEnumerator Run(List<(int id, Vector2 pos)> ally, List<(int id, Vector2 pos)> enemy, float duration, int seed, Result result,
        List<UnitSpec> allySpecs = null, List<UnitSpec> enemySpecs = null)
    {
        BalanceArena.ClearArena();
        NemoAwakening.ClearEnemyMarks();
        float settle = Time.time + 0.5f;
        while (Time.time < settle) yield return null;

        StageType previousType = NormalStageSystem.STAGE_TYPE;
        NormalStageSystem.STAGE_TYPE = StageType.RANKPVP; // 아레나 전용 효과(검투사 관중의 열광 등) 판정용, 끝나면 되돌린다
        UnityEngine.Random.InitState(seed);
        DeckCreate.SetNotLose();
        var disposables = new CompositeDisposable();
        var allies = new List<Namo>();
        var enemies = new List<Namo>();
        try
        {
            if (allySpecs != null) foreach (var u in allySpecs) allies.Add(SpawnSpec(u, false));
            else foreach (var u in ally) allies.Add(SpawnUnit(u.id, u.pos, false));
            if (enemySpecs != null) foreach (var u in enemySpecs) enemies.Add(SpawnSpec(u, true));
            else foreach (var u in enemy) enemies.Add(SpawnUnit(u.id, u.pos, true));
        }
        finally
        {
            NormalStageSystem.STAGE_TYPE = previousType;
        }
        NormalStageSystem.STAGE_TYPE = StageType.RANKPVP;

        var allyIds = new HashSet<Namo>(allies);
        foreach (var e in enemies) SubscribeHits(e, allies, result, disposables);

        float start = Time.time;
        float nextEscalate = ESCALATE_AFTER;
        var whiteRoot = GetRoot(0);
        var blackRoot = GetRoot(1);
        var hooked = new HashSet<Namo>(enemies);
        var lastHp = new Dictionary<Namo, float>();
        foreach (var n in allies.Concat(enemies)) lastHp[n] = n.GetHp();
        result.allyMaxHpSum = allies.Sum(n => n.GetHpm());
        result.enemyMaxHpSum = enemies.Sum(n => n.GetHpm());
        while (Time.time - start < duration)
        {
            foreach (var n in allies.Concat(enemies))
            {
                float hp = n.gameObject.activeSelf ? n.GetHp() : 0;
                float up = hp - lastHp[n];
                if (up > 0 && lastHp[n] > 0)
                {
                    if (allies.Contains(n)) result.allyHealed += up; else result.enemyHealed += up;
                }
                lastHp[n] = hp;
            }
            float t = Time.time - start;
            if (t >= nextEscalate)
            {
                nextEscalate += 1f;
                foreach (var n in ActiveUnits(whiteRoot).Concat(ActiveUnits(blackRoot)))
                {
                    n.StatAdd(new modifierStat { statType = NamoStat.StatType.Damage, type = NamoStat.ModifierType.Additive, value = ESCALATE_STEP, layer = StatLayer.FinalMultiply });
                }
            }
            // 상대 소환수·분신도 피해 집계
            foreach (var n in ActiveUnits(blackRoot))
            {
                if (hooked.Add(n)) SubscribeHits(n, allies, result, disposables);
            }
            foreach (var e in enemies)
            {
                if ((!e.gameObject.activeSelf || e.GetHp() <= 0) && !result.enemyDeathTime.ContainsKey(e.GetId())) result.enemyDeathTime[e.GetId()] = t;
            }
            int a = allies.Count(n => n.gameObject.activeSelf && n.GetHp() > 0);
            int b = enemies.Count(n => n.gameObject.activeSelf && n.GetHp() > 0);
            if (b == 0) { result.win = true; break; }
            if (a == 0) { result.lose = true; break; }
            yield return null;
        }
        NormalStageSystem.STAGE_TYPE = previousType;

        result.elapsed = Time.time - start;
        result.alliesAlive = allies.Count(n => n.gameObject.activeSelf && n.GetHp() > 0);
        result.enemiesAlive = enemies.Count(n => n.gameObject.activeSelf && n.GetHp() > 0);
        result.allyHpRatio = HpRatio(allies);
        result.enemyHpRatio = HpRatio(enemies);
        disposables.Dispose();
        BalanceArena.ClearArena();
    }

    private static void SubscribeHits(Namo target, List<Namo> allies, Result result, CompositeDisposable disposables)
    {
        bool summon = target.IsSummoned || target is CopyNamoCopy;
        disposables.Add(target.OnHitDamage.Subscribe(hit =>
        {
            Namo attacker = hit.Item1;
            if (attacker == null) return;
            if (summon) result.damageToSummons += hit.Item2;
            int id = attacker.GetId();
            // 아군 소환수가 준 피해는 덱 유닛 id로 모은다(같은 id가 아니면 그대로 둔다)
            result.damageByUnit.TryGetValue(id, out float sum);
            result.damageByUnit[id] = sum + hit.Item2;
        }));
    }

    private static float HpRatio(List<Namo> units)
    {
        float hp = 0, hpm = 0;
        foreach (var n in units)
        {
            hpm += Mathf.Max(1, n.GetHpm());
            if (n.gameObject.activeSelf) hp += Mathf.Max(0, n.GetHp());
        }
        return hpm > 0 ? hp / hpm : 0;
    }

    private static Transform GetRoot(int side)
    {
        var createManager = (NamoCreateManager)typeof(NamoDeckCreate).GetField("namoCreateManager", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(DeckCreate);
        return createManager.GetWhiteTransform().parent.GetChild(side);
    }

    private static IEnumerable<Namo> ActiveUnits(Transform root)
    {
        for (int i = 0; i < root.childCount; i++)
        {
            var c = root.GetChild(i);
            if (!c.gameObject.activeSelf) continue;
            var n = c.GetComponent<Namo>();
            if (n != null && n.GetHp() > 0) yield return n;
        }
    }
}
