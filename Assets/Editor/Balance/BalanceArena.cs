using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UniRx;
using UnityEngine;

/// <summary>
/// 밸런스 테스트용 전투장. fixture로 들어간 스테이지 안에서 아군 한 마리와 허수아비/공격 적을 실제 전투 코드로 싸우게 한다.
/// 모든 변경은 메모리에서만 한다(fixture 모드라 저장·업로드가 막혀 있음). 끝나면 플레이를 멈춘다.
/// </summary>
public static class BalanceArena
{
    public static readonly int[] MythicWeapons = { 5006, 5016, 5026, 5036, 5046, 5056 };
    public const int OPTION_COUNT = 7;
    public const int OPTION_GRADE = 5;
    public const int EQUIP_LEVEL = 100;
    public const int SMELTING_LEVEL = 9;

    private const int DUMMY_NEMO_ID = 1001;
    private static readonly Vector2Int AllyDeckPos = new Vector2Int(50, 30);

    public class Build
    {
        public int weaponA = 5006;
        public int weaponB = 5006;
        public List<int> options = new List<int>(); // 옵션 id(1~7), 최대 6줄, 모두 5등급

        public Build Clone() { return new Build { weaponA = weaponA, weaponB = weaponB, options = new List<int>(options) }; }

        public override string ToString()
        {
            return weaponA + "+" + weaponB + " [" + string.Join(",", options.Select(o => o.ToString()).ToArray()) + "]";
        }
    }

    public class Scenario
    {
        public string name;
        public float duration;
        public int enemyCount;
        public float enemyHp;
        public float enemyDamage;   // 0이면 가만히 있는 허수아비
        public bool endOnDeath;
    }

    public class SimResult
    {
        public float damage;
        public float elapsed;
        public float deathTime = -1;
        public int kills;
        public float allyHpRatio;
        public int summonPeak;
        public float att, hpm, critical, criticalDamage, animationSpeed, def;
        public List<float> timeline = new List<float>(); // 5초 구간마다 그 구간에 넣은 피해
    }

    private static EquipmentData equipA, equipB;
    private static readonly HashSet<Namo> ownEnemies = new HashSet<Namo>();

    public static NamoDeckCreate DeckCreate => GoldenMasterBattleDump.FindDeckCreate();

    /// <summary>모든 네모를 레벨 100, 등급 10, 잠재능력 5개로 만든다. 테스트용 신화 장비 두 개를 준비한다.</summary>
    public static void MaxOutAll()
    {
        var nemoInfoDatabase = DatabaseCenter.Get<NemoInfoDatabase>();
        var userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        var abilityInfoDatabase = DatabaseCenter.Get<NemoAbilityInfoDatabase>();
        var abilityDatabase = DatabaseCenter.Get<NemoAbilityDatabase>();

        var nemoSave = (UserNemoDB.SaveData)typeof(UserNemoDB).GetField("saveData", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(userNemoDB);
        var abilitySave = (NemoAbilityDatabase.SaveData)typeof(NemoAbilityDatabase).GetField("saveData", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(abilityDatabase);

        foreach (int id in nemoInfoDatabase.NemoInfoDataDic.Keys)
        {
            if (!nemoSave.nemoDataDic.ContainsKey(id)) nemoSave.nemoDataDic[id] = new UserNemoDB.NemoData(id);
            userNemoDB.SetLevel(id, UserNemoDB.MAX_LEVEL);
            userNemoDB.SetAddGrade(id, UserNemoDB.MAX_GRADE - nemoInfoDatabase.GetNemoInfo(id).grade);

            var data = new NemoAbilityDatabase.NemoAbilityData();
            NemoAbilityInfoDatabase.NemoAbilityInfo[] infos = abilityInfoDatabase.GetNemoAbilityInfos(id);
            if (infos != null)
            {
                foreach (var info in infos)
                {
                    if (info != null) data.selectAbility.Add(info.id);
                }
            }
            abilitySave.nemoAbilityData[id] = data;
        }

        var userEquipmentDB = DatabaseCenter.Get<UserEquipmentDB>();
        foreach (EquipmentData e in userEquipmentDB.EquipmentDatas) e.equipmentingNemo = 0;
        equipA = new EquipmentData(5006, 5) { level = EQUIP_LEVEL, smeltingLevel = SMELTING_LEVEL };
        equipB = new EquipmentData(5006, 5) { level = EQUIP_LEVEL, smeltingLevel = SMELTING_LEVEL };
        userEquipmentDB.EquipmentDatas.Add(equipA);
        userEquipmentDB.EquipmentDatas.Add(equipB);
    }

    public static void ApplyBuild(int nemoId, Build build)
    {
        equipA.equipmentId = build.weaponA;
        equipB.equipmentId = build.weaponB;
        var a = new EquipmentOptionInfo[3];
        var b = new EquipmentOptionInfo[3];
        for (int i = 0; i < 6; i++)
        {
            int id = i < build.options.Count ? build.options[i] : 0;
            var info = new EquipmentOptionInfo(id, id == 0 ? 0 : OPTION_GRADE);
            if (i < 3) a[i] = info; else b[i - 3] = info;
        }
        equipA.optionInfos = a;
        equipB.optionInfos = b;
        equipA.Equip(nemoId, 0);
        equipB.Equip(nemoId, 1);
    }

    /// <summary>아군·적 오브젝트를 모두 끈다. 스테이지 웨이브 적도 꺼서 웨이브가 끝나지 않게(클리어 처리 없음) 한다.</summary>
    public static void ClearArena()
    {
        NamoDeckCreate deckCreate = DeckCreate;
        deckCreate.ClearNamo();
        Transform root = GetUnitRoot();
        for (int side = 0; side < 2; side++)
        {
            Transform parent = root.GetChild(side);
            for (int i = 0; i < parent.childCount; i++) parent.GetChild(i).gameObject.SetActive(false);
        }
        ownEnemies.Clear();
    }

    private static Transform GetUnitRoot()
    {
        var createManager = (NamoCreateManager)typeof(NamoDeckCreate).GetField("namoCreateManager", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(DeckCreate);
        return createManager.GetWhiteTransform().parent;
    }

    private static Vector3 Center
    {
        get
        {
            var center = (Transform)typeof(NamoDeckCreate).GetField("centerPos", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(DeckCreate);
            return center.position;
        }
    }

    public static Namo SpawnAlly(int nemoId)
    {
        var userDeckDB = DatabaseCenter.Get<UserDeckDB>();
        UserDeckDB.DeckType deckType = userDeckDB.GetCurrentStageDeckType();
        UserDeckDB.DeckData deckData = userDeckDB.GetDeckData(deckType);
        Dictionary<int, Vector2Int> original = deckData.nemoPosition;
        deckData.nemoPosition = new Dictionary<int, Vector2Int> { { nemoId, AllyDeckPos } };
        try
        {
            DeckCreate.Resurrection(deckType);
        }
        finally
        {
            deckData.nemoPosition = original;
        }
        DeckCreate.SetNotLose();
        return DeckCreate.DeckNamoList[0];
    }

    private static Vector3 EnemySlot(Scenario scenario, int index)
    {
        Vector3 c = Center + new Vector3(0, 1.6f, 0);
        if (scenario.enemyCount == 1) return c;
        int perRow = 4;
        float x = (index % perRow - (perRow - 1) / 2f) * 0.3f;
        float y = (index / perRow) * 0.3f;
        return c + new Vector3(x, y, 0);
    }

    private static Namo SpawnEnemy(Scenario scenario, int index, Action<float> onHit)
    {
        var nemoInfoDatabase = DatabaseCenter.Get<NemoInfoDatabase>();
        bool attacker = scenario.enemyDamage > 0;
        int enemyId = attacker && index % 3 == 2 ? 1002 : DUMMY_NEMO_ID;
        NemoInfoDatabase.NemoStatData stat = nemoInfoDatabase.GetNemoDefaultStat(enemyId);
        stat.hp = scenario.enemyHp;
        stat.damage = scenario.enemyDamage;
        if (!attacker)
        {
            stat.speed = 0;
            stat.range = 0;
        }
        Namo enemy = DeckCreate.Spawn(enemyId, EnemySlot(scenario, index), stat, NemoStageStatGetter.GetNull(), false, false, false, Team.Black);
        enemy.OnHitDamage.Subscribe(hit => onHit(hit.Item2));
        ownEnemies.Add(enemy);
        return enemy;
    }

    /// <summary>
    /// 한 번의 전투. 적이 죽으면 같은 자리에 다시 만든다. 적이 받은 피해(OnHitDamage 합계, 소환수·도트 포함)를 잰다.
    /// </summary>
    public static IEnumerator Run(int nemoId, Build build, Scenario scenario, int seed, SimResult result)
    {
        ClearArena();
        float settle = Time.time + 0.5f;
        while (Time.time < settle) yield return null;

        ApplyBuild(nemoId, build);
        Namo ally = SpawnAlly(nemoId);
        result.att = ally.GetAttDamage();
        result.hpm = ally.GetHpm();
        result.critical = ally.GetCritical();
        result.criticalDamage = ally.GetCriticalDamage();
        result.animationSpeed = ally.GetAnimationSpeed();
        result.def = ally.GetDef();
        float start = Time.time;
        float damage = 0;
        Action<float> onHit = d => damage += d;
        var disposables = new CompositeDisposable();
        disposables.Add(ally.OnDie.Subscribe(_ => { if (result.deathTime < 0) result.deathTime = Time.time - start; }));

        var enemies = new Namo[scenario.enemyCount];
        for (int i = 0; i < enemies.Length; i++) enemies[i] = SpawnEnemy(scenario, i, onHit);
        UnityEngine.Random.InitState(seed);

        float nextMark = 5f, lastMarkDamage = 0;
        Transform blackRoot = GetUnitRoot().GetChild(1);
        Transform whiteRoot = GetUnitRoot().GetChild(0);
        while (Time.time - start < scenario.duration)
        {
            for (int i = 0; i < enemies.Length; i++)
            {
                if (!enemies[i].gameObject.activeSelf || enemies[i].GetHp() <= 0)
                {
                    result.kills++;
                    enemies[i] = SpawnEnemy(scenario, i, onHit);
                }
            }
            // 스테이지가 늦게 만든 웨이브 적은 끈다
            for (int i = 0; i < blackRoot.childCount; i++)
            {
                GameObject g = blackRoot.GetChild(i).gameObject;
                if (g.activeSelf && !ownEnemies.Contains(g.GetComponent<Namo>())) g.SetActive(false);
            }
            int whiteActive = 0;
            for (int i = 0; i < whiteRoot.childCount; i++) if (whiteRoot.GetChild(i).gameObject.activeSelf) whiteActive++;
            result.summonPeak = Math.Max(result.summonPeak, whiteActive - 1);

            if (Time.time - start >= nextMark)
            {
                result.timeline.Add(damage - lastMarkDamage);
                lastMarkDamage = damage;
                nextMark += 5f;
            }
            if (result.deathTime >= 0 && scenario.endOnDeath) break;
            yield return null;
        }

        result.elapsed = Time.time - start;
        result.damage = damage;
        result.allyHpRatio = ally.gameObject.activeSelf ? ally.GetHp() / Mathf.Max(1, ally.GetHpm()) : 0;
        disposables.Dispose();
        ClearArena();
    }
}
