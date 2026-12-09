using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEngine;

/// <summary>
/// 스테이지 안에서 아군 유닛의 전투 수치를 덤프한다.
/// 보유한 네모를 5마리씩 현재 스테이지 덱에 넣고 실제 덱 생성 경로(NamoDeckCreate.Resurrection)로 소환한 뒤
/// 공격력, 체력, 공속, 사거리, 스킬 배율과 쿨타임, 허수아비에게 한 대 때린 데미지를 기록한다.
/// 끝나면 원래 덱으로 되돌린다. 모든 작업이 한 프레임 안에서 끝난다.
/// </summary>
public static class GoldenMasterBattleDump
{
    // 허수아비로 쓸 네모. 스킬은 끄고 체력만 크게 준다.
    private const int DUMMY_NEMO_ID = 1001;
    private const int BATCH_SIZE = 5;

    [MenuItem("Tools/Golden Master/4. 전투 유닛 덤프 (스테이지 안에서)")]
    private static void DumpBattleUnits()
    {
        if (!Application.isPlaying || !GoldenMasterFixture.IsActive)
        {
            EditorUtility.DisplayDialog("Golden Master", "Fixture를 설정하고 플레이해서 스테이지에 들어간 뒤 실행해 주세요.", "확인");
            return;
        }

        if (FindDeckCreate() == null)
        {
            EditorUtility.DisplayDialog("Golden Master", "스테이지를 찾지 못했습니다. 스테이지에 들어간 뒤 실행해 주세요.", "확인");
            return;
        }

        string outputPath = WriteBattleDump();
        EditorUtility.RevealInFinder(outputPath);
    }

    internal static NamoDeckCreate FindDeckCreate()
    {
        return StageBinder.namoDeckCreate != null
            ? StageBinder.namoDeckCreate
            : UnityEngine.Object.FindFirstObjectByType<NamoDeckCreate>();
    }

    /// <summary>플레이 중 fixture로 스테이지에 들어간 상태에서 전투 유닛을 덤프하고 파일 경로를 돌려준다.</summary>
    internal static string WriteBattleDump()
    {
        NamoDeckCreate deckCreate = FindDeckCreate();
        if (deckCreate == null) throw new InvalidOperationException("스테이지를 찾지 못했습니다.");

        var userDeckDB = DatabaseCenter.Get<UserDeckDB>();
        var userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        var nemoInfoDatabase = DatabaseCenter.Get<NemoInfoDatabase>();

        UserDeckDB.DeckType deckType = userDeckDB.GetCurrentStageDeckType();
        UserDeckDB.DeckData deckData = userDeckDB.GetDeckData(deckType);
        Dictionary<int, Vector2Int> originalPositions = deckData.nemoPosition;

        List<Vector2Int> slotPositions = originalPositions.Values.ToList();
        for (int i = slotPositions.Count; i < BATCH_SIZE; i++)
        {
            slotPositions.Add(new Vector2Int(30 + 10 * i, 50));
        }

        List<int> ownedNemoIds = nemoInfoDatabase.NemoInfoDataDic.Keys
            .Where(id => userNemoDB.GetLevel(id) >= 1)
            .OrderBy(id => id)
            .ToList();

        var root = new JObject
        {
            ["meta"] = GoldenMasterMenu.BuildMeta(),
            ["stage"] = DumpStageContext(deckType),
        };
        var units = new JObject();
        root["units"] = units;

        float previousTimeScale = Time.timeScale;
        Time.timeScale = 0;
        try
        {
            for (int start = 0; start < ownedNemoIds.Count; start += BATCH_SIZE)
            {
                var batchPositions = new Dictionary<int, Vector2Int>();
                List<int> batch = ownedNemoIds.Skip(start).Take(BATCH_SIZE).ToList();
                for (int i = 0; i < batch.Count; i++)
                {
                    batchPositions.Add(batch[i], slotPositions[i]);
                }

                deckData.nemoPosition = batchPositions;
                deckCreate.Resurrection(deckType);

                foreach (Namo namo in deckCreate.DeckNamoList.ToList())
                {
                    int nemoId = deckCreate.NamoKeyDic[namo];
                    JObject unit;
                    try
                    {
                        unit = DumpUnit(namo);
                        unit["hitNoCritical"] = ProbeHit(deckCreate, nemoInfoDatabase, namo, 0);
                        unit["hitCritical"] = ProbeHit(deckCreate, nemoInfoDatabase, namo, 100);
                    }
                    catch (Exception e)
                    {
                        unit = new JObject { ["error"] = e.GetType().Name + ": " + e.Message };
                    }
                    units[nemoId.ToString(CultureInfo.InvariantCulture)] = unit;
                }
            }
        }
        finally
        {
            deckData.nemoPosition = originalPositions;
            deckCreate.Resurrection(deckType);
            Time.timeScale = previousTimeScale;
        }

        Time.timeScale = 0;
        try
        {
            root["enemies"] = DumpEnemies(nemoInfoDatabase);
        }
        finally
        {
            Time.timeScale = previousTimeScale;
        }

        Directory.CreateDirectory(GoldenMasterMenu.OutputDirectory);
        string fixtureName = Path.GetFileNameWithoutExtension(GoldenMasterFixture.FixturePath);
        string outputPath = Path.Combine(GoldenMasterMenu.OutputDirectory, $"battle_{fixtureName}_{DateTime.Now:yyyyMMdd_HHmmss}.json");
        File.WriteAllText(outputPath, root.ToString(Formatting.Indented), new UTF8Encoding(false));

        Debug.Log($"[GoldenMaster] 전투 유닛 덤프 완료 ({units.Count}마리): {outputPath}");
        return outputPath;
    }

    /// <summary>
    /// 적 유닛 수치. 네모 id마다 두 경로로 소환해서 기록한다.
    /// normal: 일반 웨이브 적 경로(StageEnemySpawner.SpawnEnemy → Namo.SetStatData). 체력 1.7배, 공격 1.3배, 스테이지 적 스탯 사용.
    /// summon: 보스 소환 경로(StageWaveEnemySpawn.SpawnEnemy(statData) → Namo.UpdateStatData). 고정 스탯을 넣는다.
    /// 소환한 적은 바로 비활성화한다. 웨이브 적 목록에는 남으므로 덤프 후에는 플레이를 멈춘다.
    /// </summary>
    private static JObject DumpEnemies(NemoInfoDatabase nemoInfoDatabase)
    {
        var result = new JObject();
        StageWaveEnemySpawn waveSpawn = StageBinder.stageActSystem != null ? StageBinder.stageActSystem.stageWaveEnemySpawn : null;
        if (waveSpawn == null)
        {
            result["error"] = "StageWaveEnemySpawn을 찾지 못했습니다.";
            return result;
        }
        var enemySpawner = (StageEnemySpawner)typeof(StageWaveEnemySpawn)
            .GetField("stageEnemySpawner", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            .GetValue(waveSpawn);
        var position = new Vector2(100, 100);

        foreach (int nemoId in nemoInfoDatabase.NemoInfoDataDic.Keys.OrderBy(id => id))
        {
            var entry = new JObject();
            try
            {
                var spawn = new StageFlowInfoDatabase.StageActSpawn
                {
                    spawnPreset = -1,
                    gold = 0,
                    enemyId = nemoId,
                    spawnPosition = position,
                };
                Namo normal = enemySpawner.SpawnEnemy(spawn, 1.7f, 1.3f, 1f, 1f, true, true, true);
                entry["normal"] = DumpUnit(normal);
                normal.gameObject.SetActive(false);
            }
            catch (Exception e)
            {
                entry["normal"] = "error: " + e.GetType().Name + ": " + e.Message;
            }

            try
            {
                NemoInfoDatabase.NemoStatData stat = nemoInfoDatabase.GetNemoDefaultStat(nemoId);
                stat.hp = 12345.6f;
                stat.damage = 789.1f;
                stat.finalDamage = 0.37f;
                Namo summon = waveSpawn.SpawnEnemy(nemoId, position, stat, 0, new[] { true, true, true });
                entry["summon"] = DumpUnit(summon);
                summon.gameObject.SetActive(false);
            }
            catch (Exception e)
            {
                entry["summon"] = "error: " + e.GetType().Name + ": " + e.Message;
            }
            result[nemoId.ToString(CultureInfo.InvariantCulture)] = entry;
        }
        return result;
    }

    private static JObject DumpStageContext(UserDeckDB.DeckType deckType)
    {
        return new JObject
        {
            ["stageType"] = NormalStageSystem.STAGE_TYPE.ToString(),
            ["world"] = NormalStageSystem.GetStageWorld(),
            ["level"] = NormalStageSystem.GetStageLevel(),
            ["deckType"] = deckType.ToString(),
            ["specialStat"] = StageSpecialStat.GetSpecialStatString(),
            ["stageStat"] = GoldenMasterMenu.DumpStatData(NemoStageStatGetter.nemoStatData),
        };
    }

    private static JObject DumpUnit(Namo namo)
    {
        Func<float, string> f = GoldenMasterMenu.FormatFloat;

        var stats = new JObject();
        foreach (NamoStat.StatType statType in Enum.GetValues(typeof(NamoStat.StatType)))
        {
            stats[statType.ToString()] = f(namo.GetStat(statType));
        }

        var skills = new JArray();
        for (int i = 0; i < 3; i++)
        {
            skills.Add(new JObject
            {
                ["factors"] = DumpSkillFactors(namo, i),
                ["damagePersent"] = f(namo.GetSkillDamagePersent(i)),
                ["coolDown"] = f(namo.GetSkillCoolDown(i)),
                ["coolTimePersent"] = namo.GetSkillCoolTimePersent(i),
            });
        }

        List<float> cooltimeCount = namo.GetCooltimeCount();

        return new JObject
        {
            ["grade"] = namo.GetGrade(),
            ["deckPos"] = namo.GetDeckPos(),
            ["hpm"] = f(namo.GetHpm()),
            ["attDamage"] = f(namo.GetAttDamage()),
            ["onlyAttDamage"] = f(namo.GetOnlyAttDamage()),
            ["blessPlusDamage"] = f(namo.GetBlessPlusDamage()),
            ["finalDamage"] = f(namo.GetFinalDamage()),
            ["critical"] = f(namo.GetCritical()),
            ["criticalDamage"] = f(namo.GetCriticalDamage()),
            ["def"] = f(namo.GetDef()),
            ["dis"] = f(namo.GetDis()),
            ["size"] = f(namo.GetSize()),
            ["moveSpeed"] = f(namo.GetMoveSpeed()),
            ["animationSpeed"] = f(namo.GetAnimationSpeed()),
            ["shield"] = f(namo.GetShield()),
            ["stats"] = stats,
            ["skills"] = skills,
            ["cooltimeCount"] = cooltimeCount == null ? null : new JArray(cooltimeCount.Select(f)),
            ["statData"] = GoldenMasterMenu.DumpStatData(namo.GetStatData()),
        };
    }

    private static JArray DumpSkillFactors(Namo namo, int skillIndex)
    {
        var factors = new JArray();
        for (int i = 0; i < 3; i++)
        {
            try
            {
                float value = skillIndex == 0 ? namo.GetSkillFactorSkill1(i)
                    : skillIndex == 1 ? namo.GetSkillFactorSkill2(i)
                    : namo.GetSkillFactorSkill3(i);
                factors.Add(GoldenMasterMenu.FormatFloat(value));
            }
            catch (Exception)
            {
                factors.Add(null);
            }
        }
        return factors;
    }

    /// <summary>
    /// 허수아비 적을 새로 만들어 일반 공격 1회(배율 100%)와 같은 조건으로 GetDamage를 호출한 결과.
    /// critical 0이면 치명타가 절대 안 나고, 100이면 항상 난다.
    /// </summary>
    private static string ProbeHit(NamoDeckCreate deckCreate, NemoInfoDatabase nemoInfoDatabase, Namo attacker, float critical)
    {
        NemoInfoDatabase.NemoStatData dummyStat = nemoInfoDatabase.GetNemoDefaultStat(DUMMY_NEMO_ID);
        dummyStat.hp = 1e9f;
        dummyStat.damage = 0;

        Namo dummy = deckCreate.Spawn(DUMMY_NEMO_ID, new Vector3(100, 100, 0), dummyStat, NemoStageStatGetter.GetNull(),
            false, false, false, Team.Black);
        try
        {
            float dealt = dummy.GetDamage(attacker.GetAttDamage(), critical, attacker.GetCriticalDamage(), attacker, 100f, AttType.Melee);
            return GoldenMasterMenu.FormatFloat(dealt) + " def=" + GoldenMasterMenu.FormatFloat(dummy.GetDef());
        }
        catch (Exception e)
        {
            return "error: " + e.GetType().Name + ": " + e.Message;
        }
        finally
        {
            dummy.gameObject.SetActive(false);
        }
    }
}
