using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 유닛 밸런스 테스트. top_devil fixture로 로그인해 노멀 1-1에 들어간 뒤, 모든 네모를 최대 강화(메모리에서만)하고
/// BalanceArena로 실제 전투를 돌린다. 설정은 BalanceTest/config.json, 결과는 BalanceTest/results/*.jsonl(한 줄에 전투 하나).
/// mode "probe": 지정 유닛을 기본 빌드로 시나리오마다 repeat번. mode "full": 무기·잠재 탐색 후 최종 빌드로 세 시나리오.
/// 스테이지는 클리어하지 않는다(웨이브 적을 끄기만 함). 끝나면 플레이를 멈추고 fixture를 해제한다.
/// </summary>
[InitializeOnLoad]
public static class BalanceTestRunner
{
    private const string LOGIN_SCENE = "Assets/Scenes/LoginScene.unity";
    private const string LOBBY_SCENE = "LobbyScene_Lobby_back_back";
    private const string STAGE_SCENE = "StageTest";
    private const string FIXTURE = "top_devil";

    private const string KEY_PHASE = "Balance.Phase";
    private const string KEY_SETTLE = "Balance.Settle";
    private const string KEY_OUTPUT = "Balance.Output";

    private enum Phase { Idle, StartFixture, WaitLobby, WaitStage, Running, WaitExit }

    private static IEnumerator routine;
    private static Func<bool> waitUntil;
    private static JObject config;
    private static float previousTimeScale = 1;
    private static float currentFps = 60;
    private static float currentSpeed = 1;   // probeSpeeds: 인게임 배속
    private static bool currentFixedStep;    // probeSpeeds: 스팀판 고정 간격(SteamFixedStep)에 맡긴다
    private const string KEY_CONFIG = "Balance.Config";

    private static string Root => Path.Combine(Directory.GetParent(Application.dataPath).FullName, "BalanceTest");

    private static Phase CurrentPhase
    {
        get => (Phase)SessionState.GetInt(KEY_PHASE, 0);
        set => SessionState.SetInt(KEY_PHASE, (int)value);
    }

    static BalanceTestRunner()
    {
        EditorApplication.update += Tick;
    }

    [MenuItem("Tools/Balance/유닛 밸런스 테스트 실행 (BalanceTest/config.json)")]
    public static void Run()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("플레이를 멈춘 뒤 실행해 주세요.");
        Directory.CreateDirectory(Path.Combine(Root, "results"));
        SessionState.SetString(KEY_OUTPUT, Path.Combine(Root, "results", $"run_{DateTime.Now:yyyyMMdd_HHmmss}.jsonl"));
        CurrentPhase = Phase.StartFixture;
        Debug.Log("[Balance] 시작");
    }

    /// <summary>스팀판 배속별 DPS: BalanceTest/config_speed.json(고정 간격 끔 · 켬 × 배속 1 · 1.5 · 2).</summary>
    public static string RunSpeedProbe()
    {
        SessionState.SetString(KEY_CONFIG, "config_speed.json");
        Run();
        return "started";
    }

    [MenuItem("Tools/Balance/중단")]
    public static void Cancel() => Finish("사용자가 중단했습니다.");

    public static string Status => CurrentPhase + " " + (lastStatus ?? "");
    private static string lastStatus;

    private static void Tick()
    {
        Phase phase = CurrentPhase;
        if (phase == Phase.Idle) return;
        try
        {
            switch (phase)
            {
                case Phase.StartFixture: StartFixture(); break;
                case Phase.WaitLobby: WaitLobby(); break;
                case Phase.WaitStage: WaitStage(); break;
                case Phase.Running: Pump(); break;
                case Phase.WaitExit:
                    if (!EditorApplication.isPlaying) { CurrentPhase = Phase.Idle; GoldenMasterFixture.FixturePath = ""; }
                    break;
            }
        }
        catch (Exception e)
        {
            Finish(e.ToString());
        }
    }

    private static void StartFixture()
    {
        if (EditorApplication.isPlaying || EditorApplication.isCompiling) return;
        GoldenMasterFixture.FixturePath = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "GoldenMaster", "fixtures", FIXTURE + ".json").Replace('\\', '/');
        Scene active = SceneManager.GetActiveScene();
        if (active.path != LOGIN_SCENE)
        {
            if (active.isDirty) throw new InvalidOperationException($"저장 안 된 씬이 있습니다: {active.path}");
            EditorSceneManager.OpenScene(LOGIN_SCENE);
        }
        SessionState.SetFloat(KEY_SETTLE, 0);
        CurrentPhase = Phase.WaitLobby;
        EditorApplication.EnterPlaymode();
    }

    private static void WaitLobby()
    {
        if (!EditorApplication.isPlaying) return;
        Application.runInBackground = true;
        var quickWorldButton = UnityEngine.Object.FindFirstObjectByType<QuickWorldButton>();
        if (!SceneManager.GetSceneByName(LOBBY_SCENE).isLoaded || quickWorldButton == null) return;
        if (!Settled(1f)) return;

        if (quickWorldButton.IsHardMode) throw new InvalidOperationException("로비가 하드 모드라 노멀 1-1로 들어갈 수 없습니다.");
        quickWorldButton.SetStage(1, 1);
        quickWorldButton.OnClick();
        var stageInformation = UnityEngine.Object.FindFirstObjectByType<DisplayStageInformation>();
        if (stageInformation == null) throw new InvalidOperationException("스테이지 정보 팝업이 열리지 않았습니다.");
        stageInformation.OnPlayStage();
        SessionState.SetFloat(KEY_SETTLE, 0);
        CurrentPhase = Phase.WaitStage;
    }

    private static void WaitStage()
    {
        if (!EditorApplication.isPlaying) return;
        if (!SceneManager.GetSceneByName(STAGE_SCENE).isLoaded) return;
        NamoDeckCreate deckCreate = GoldenMasterBattleDump.FindDeckCreate();
        if (deckCreate == null || deckCreate.DeckNamoList == null || deckCreate.DeckNamoList.Count == 0) return;
        if (!Settled(3f)) return;

        config = JObject.Parse(File.ReadAllText(Path.Combine(Root, SessionState.GetString(KEY_CONFIG, "config.json"))));
        SessionState.EraseString(KEY_CONFIG);
        SteamFixedStep.Suspended = true; // 시간은 이 도구가 직접 다룬다
        currentSpeed = 1;
        currentFixedStep = false;
        // 아레나 모드는 계정의 실제 장비·성장을 그대로 쓴다(MaxOutAll은 장비를 모두 벗긴다). 후보 유닛만 최대로 키운다.
        if ((string)config["mode"] == "arena") BalanceArenaPvp.MaxOutUnits(config["arena"]["candidates"].Select(t => Math.Abs((int)t)));
        else if ((string)config["mode"] == "arenaRanker") { } // 업로드된 랭커 덱 스탯을 그대로 쓴다
        else if ((string)config["mode"] == "stageWave") BalanceArenaPvp.MaxOutUnits(config["stageWave"]["candidates"].Select(t => Math.Abs((int)t)));
        else BalanceArena.MaxOutAll();
        if ((bool?)config["noRender"] ?? false) MuteRendering();
        previousTimeScale = Time.timeScale;
        currentFps = (float)config["fps"];
        string mode = (string)config["mode"];
        routine = mode == "full" ? FullRoutine() : mode == "dps" ? DpsRoutine() : mode == "sens" ? SensRoutine()
            : mode == "builds" ? BuildsRoutine() : mode == "skillVariants" ? SkillVariantsRoutine()
            : mode == "arena" ? ArenaRoutine() : mode == "arenaRanker" ? ArenaRankerRoutine() : mode == "stageWave" ? StageWaveRoutine() : ProbeRoutine();
        waitUntil = null;
        CurrentPhase = Phase.Running;
    }

    /// <summary>속도를 위해 화면 그리기를 줄인다. 카메라는 끄지 않고(Camera.main을 쓰는 코드가 있음) 아무것도 안 그리게, UI 캔버스는 끈다.</summary>
    private static void MuteRendering()
    {
        foreach (Camera camera in UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsSortMode.None))
        {
            camera.cullingMask = 0;
            camera.clearFlags = CameraClearFlags.Nothing;
        }
        foreach (Canvas canvas in UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None))
        {
            if (canvas.isRootCanvas && canvas.renderMode != RenderMode.WorldSpace) canvas.enabled = false;
        }
    }

    private static bool Settled(float seconds)
    {
        float settle = SessionState.GetFloat(KEY_SETTLE, 0);
        if (settle == 0)
        {
            SessionState.SetFloat(KEY_SETTLE, (float)EditorApplication.timeSinceStartup + seconds);
            return false;
        }
        return EditorApplication.timeSinceStartup >= settle;
    }

    private static void Pump()
    {
        if (!EditorApplication.isPlaying) { Finish("플레이가 멈췄습니다."); return; }
        // 프레임마다 게임 시간을 1/fps초씩 고정으로 진행한다(실제 게임과 같은 간격, CPU가 허락하는 만큼 빠르게).
        // timeScale을 올리면 한 프레임 간격이 커져 공격이 빠지는 등 결과가 달라지므로 1로 둔다.
        Time.timeScale = currentSpeed;
        SteamFixedStep.Suspended = !currentFixedStep;
        if (!currentFixedStep) Time.captureDeltaTime = 1f / currentFps;
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = -1;
        if (waitUntil != null && !waitUntil()) return;
        waitUntil = null;
        // 전투 루틴은 프레임마다 한 번 진행한다(중첩 IEnumerator는 직접 펼친다)
        if (!Step(routine)) Finish(null);
    }

    private static readonly Stack<IEnumerator> stack = new Stack<IEnumerator>();
    private static int lastFrame = -1;

    private static bool Step(IEnumerator root)
    {
        if (Time.frameCount == lastFrame) return true;
        lastFrame = Time.frameCount;
        if (stack.Count == 0) stack.Push(root);
        while (stack.Count > 0)
        {
            IEnumerator top = stack.Peek();
            if (!top.MoveNext()) { stack.Pop(); continue; }
            if (top.Current is IEnumerator nested) { stack.Push(nested); continue; }
            if (top.Current is Func<bool> condition) waitUntil = condition;
            return true;
        }
        return false;
    }

    private static void Finish(string error)
    {
        NemoAwakening.TestAwakened.Clear();
        routine = null;
        stack.Clear();
        waitUntil = null;
        if (EditorApplication.isPlaying) { Time.timeScale = previousTimeScale; Time.captureDeltaTime = 0; }
        if (error != null) { Debug.LogError("[Balance] 중단: " + error); Append(new JObject { ["error"] = error }); }
        else Debug.Log("[Balance] 완료: " + SessionState.GetString(KEY_OUTPUT, ""));
        Append(new JObject { ["done"] = error == null });
        if (EditorApplication.isPlaying) { CurrentPhase = Phase.WaitExit; EditorApplication.ExitPlaymode(); }
        else { CurrentPhase = Phase.Idle; GoldenMasterFixture.FixturePath = ""; }
    }

    /// <summary>
    /// 전투 화면 캡처(이펙트 확인용, 선택): 설정에 captures(장 수)가 있으면 captureStart초 뒤부터 captureInterval초마다
    /// results/capture_{이름}_{n}.png를 찍는다. 렌더링을 보려면 noRender를 false로 둔다.
    /// </summary>
    private static void ArmCaptures(JObject cfg, string name)
    {
        int count = (int?)cfg["captures"] ?? 0;
        if (count <= 0) return;
        float interval = (float?)cfg["captureInterval"] ?? 0.7f;
        double next = EditorApplication.timeSinceStartup + ((float?)cfg["captureStart"] ?? 3f);
        // 선택: invokeMethod를 captureStart 시각에 아군 유닛들에게 SendMessage로 부른다(스킬 연출 확인용). invokeOffsetY만큼 먼저 옮긴다.
        string invoke = (string)cfg["invokeMethod"];
        float invokeOffsetY = (float?)cfg["invokeOffsetY"] ?? 0f;
        bool invoked = string.IsNullOrEmpty(invoke);
        int shot = 0;
        EditorApplication.CallbackFunction cb = null;
        cb = () =>
        {
            if (!EditorApplication.isPlaying || shot >= count) { EditorApplication.update -= cb; return; }
            if (EditorApplication.timeSinceStartup < next) return;
            if (!invoked)
            {
                invoked = true;
                foreach (var n in UnityEngine.Object.FindObjectsByType<Namo>(FindObjectsSortMode.None))
                {
                    if (n.GetMyTeam() != Team.White) continue;
                    n.transform.position += new Vector3(0, invokeOffsetY, 0);
                    n.SendMessage(invoke, SendMessageOptions.DontRequireReceiver);
                }
            }
            // 스테이지 시작 이벤트 창(보물의 힘 등)이 전투를 가리지 않게 캡처 동안 숨긴다.
            var eventUi = GameObject.Find("StageCanvas/Safe Area/EventUI");
            if (eventUi != null) eventUi.SetActive(false);
            ScreenCapture.CaptureScreenshot(Path.Combine(Root, "results", $"capture_{name}_{shot}.png"));
            shot++;
            next = EditorApplication.timeSinceStartup + interval;
        };
        EditorApplication.update += cb;
    }

    /// <summary>후보 번호가 음수면 그 유닛을 각성한 상태로 잰다(NemoAwakening.TestAwakened). 실제 유닛 번호를 돌려준다.</summary>
    private static int UseCandidate(int candidate)
    {
        NemoAwakening.TestAwakened.Clear();
        if (candidate < 0) NemoAwakening.TestAwakened.Add(-candidate);
        return Math.Abs(candidate);
    }

    private static void Append(JObject line)
    {
        File.AppendAllText(SessionState.GetString(KEY_OUTPUT, Path.Combine(Root, "results", "orphan.jsonl")),
            line.ToString(Newtonsoft.Json.Formatting.None) + "\n", new UTF8Encoding(false));
    }

    // ---------- 계획 ----------

    private static List<int> Units()
    {
        var ids = config["units"]?.Select(t => (int)t).ToList() ?? new List<int>();
        if (ids.Count > 0) return ids;
        return DatabaseCenter.Get<NemoInfoDatabase>().NemoInfoDataDic.Keys.OrderBy(i => i).ToList();
    }

    private static BalanceArena.Scenario ScenarioOf(string name)
    {
        JObject s = (JObject)config["scenarios"][name];
        return new BalanceArena.Scenario
        {
            name = name,
            duration = (float)s["duration"],
            enemyCount = (int)s["count"],
            enemyHp = (float)s["hp"],
            enemyDamage = (float?)s["damage"] ?? 0,
            endOnDeath = (bool?)s["endOnDeath"] ?? false,
        };
    }

    private static string RoleOf(int nemoId)
    {
        return DatabaseCenter.Get<NemoTypeInfoDatabase>().GetNemoTypeInfo(nemoId).roleType.ToString();
    }

    /// <summary>전투 하나를 돌리고 결과를 한 줄 기록한다. score는 시나리오의 목표값(생존은 버틴 시간, 그 외 DPS).</summary>
    private static IEnumerator Sim(int nemoId, BalanceArena.Build build, string scenarioName, string tag, float[] score, int repeat = 0)
    {
        BalanceArena.Scenario scenario = ScenarioOf(scenarioName);
        var result = new BalanceArena.SimResult();
        lastStatus = $"{nemoId} {tag} {scenarioName} {build}";
        double realStart = EditorApplication.timeSinceStartup;
        ArmCaptures(config, $"{nemoId}_{scenarioName}_{repeat}");
        yield return BalanceArena.Run(nemoId, build, scenario, (int)config["seed"] + repeat, result);
        double realSeconds = EditorApplication.timeSinceStartup - realStart;

        float dps = result.damage / Mathf.Max(0.01f, result.elapsed);
        float survive = result.deathTime >= 0 ? result.deathTime : scenario.duration;
        score[0] = scenario.enemyDamage > 0 ? survive + result.allyHpRatio : dps;
        Append(new JObject
        {
            ["unit"] = nemoId,
            ["role"] = RoleOf(nemoId),
            ["tag"] = tag,
            ["scenario"] = scenarioName,
            ["weaponA"] = build.weaponA,
            ["weaponB"] = build.weaponB,
            ["options"] = new JArray(build.options),
            ["repeat"] = repeat,
            ["damage"] = result.damage,
            ["elapsed"] = result.elapsed,
            ["dps"] = dps,
            ["deathTime"] = result.deathTime,
            ["hpRatio"] = result.allyHpRatio,
            ["kills"] = result.kills,
            ["summonPeak"] = result.summonPeak,
            ["score"] = score[0],
            ["att"] = result.att,
            ["hpm"] = result.hpm,
            ["crit"] = result.critical,
            ["critDmg"] = result.criticalDamage,
            ["animSpeed"] = result.animationSpeed,
            ["def"] = result.def,
            ["realSeconds"] = realSeconds,
            ["fps"] = currentFps,
            ["speed"] = currentSpeed,
            ["fixedStep"] = currentFixedStep,
            ["timeline"] = new JArray(result.timeline),
        });
    }

    /// <summary>
    /// 모의 아레나(BalanceArenaPvp): config.arena = { allyDeck, enemyDeck(덱 종류 이름, 기본 Pvp_Offense/Pvp_Defense), replace(바꿀 아군 유닛 id),
    /// candidates(그 자리에 넣어 볼 유닛들), repeat, duration }. 후보마다 repeat판, 판마다 한 줄 기록.
    /// </summary>
    private static IEnumerator ArenaRoutine()
    {
        JObject arena = (JObject)config["arena"];
        var userDeckDB = DatabaseCenter.Get<UserDeckDB>();
        var allyType = (UserDeckDB.DeckType)Enum.Parse(typeof(UserDeckDB.DeckType), (string)arena["allyDeck"] ?? "Pvp_Offense");
        var enemyType = (UserDeckDB.DeckType)Enum.Parse(typeof(UserDeckDB.DeckType), (string)arena["enemyDeck"] ?? "Pvp_Defense");
        var allyBase = userDeckDB.GetDeckData(allyType).nemoPosition.Select(kv => (kv.Key, (Vector2)kv.Value)).ToList();
        var enemyDeck = userDeckDB.GetDeckData(enemyType).nemoPosition.Select(kv => (kv.Key, (Vector2)kv.Value)).ToList();
        var replaceList = arena["replaceList"]?.Select(t => (int)t).ToList() ?? new List<int> { (int)arena["replace"] };
        int repeat = (int?)arena["repeat"] ?? 3;
        float duration = (float?)arena["duration"] ?? 90f;
        // (바꿀 자리, 넣을 유닛) 목록. baseline이면 맨 앞에 바꾸지 않은 덱(자리와 같은 유닛)을 한 번 넣는다.
        var pairs = new List<(int replace, int candidate)>();
        if ((bool?)arena["baseline"] ?? false) pairs.Add((replaceList[0], replaceList[0]));
        foreach (int r0 in replaceList) foreach (int c0 in arena["candidates"].Select(t => (int)t)) pairs.Add((r0, c0));
        foreach (var (replace, candidate) in pairs)
        {
            int unit = UseCandidate(candidate);
            var ally = allyBase.Select(u => u.Key == replace ? (unit, u.Item2) : (u.Key, u.Item2)).ToList();
            var moved = BalanceArenaPvp.MoveEquipment(replace, unit);
            try
            {
                for (int r = 0; r < repeat; r++)
                {
                    var result = new BalanceArenaPvp.Result();
                    lastStatus = $"arena {candidate} #{r}";
                    double realStart = EditorApplication.timeSinceStartup;
                    yield return BalanceArenaPvp.Run(ally, enemyDeck, duration, (int)config["seed"] + r, result);
                    Append(new JObject
                    {
                        ["mode"] = "arena",
                        ["candidate"] = candidate,
                        ["replace"] = replace,
                        ["ally"] = new JArray(ally.Select(u => u.Item1)),
                        ["enemy"] = new JArray(enemyDeck.Select(u => u.Item1)),
                        ["repeat"] = r,
                        ["win"] = result.win,
                        ["lose"] = result.lose,
                        ["elapsed"] = result.elapsed,
                        ["alliesAlive"] = result.alliesAlive,
                        ["enemiesAlive"] = result.enemiesAlive,
                        ["allyHpRatio"] = result.allyHpRatio,
                        ["enemyHpRatio"] = result.enemyHpRatio,
                        ["damageToSummons"] = result.damageToSummons,
                        ["allyHealed"] = result.allyHealed,
                        ["enemyHealed"] = result.enemyHealed,
                        ["allyMaxHpSum"] = result.allyMaxHpSum,
                        ["enemyMaxHpSum"] = result.enemyMaxHpSum,
                        ["enemyDeathTime"] = JObject.FromObject(result.enemyDeathTime.ToDictionary(kv => kv.Key.ToString(), kv => kv.Value)),
                        ["damageByUnit"] = JObject.FromObject(result.damageByUnit.ToDictionary(kv => kv.Key.ToString(), kv => kv.Value)),
                        ["realSeconds"] = EditorApplication.timeSinceStartup - realStart,
                    });
                }
            }
            finally
            {
                BalanceArenaPvp.RestoreEquipment(moved);
            }
        }
    }

    /// <summary>
    /// 랭커 덱 모의 아레나: config.arenaRanker = { decksFile(results/arena_ranker_decks.json, 리더보드+ShowUserData.PVPDeck 조회 결과),
    /// allyRank, enemyRanks, replaceList, candidates, baseline, repeat, duration }. 아군은 allyRank 유저 덱의 한 자리를 바꾸고,
    /// 상대는 enemyRanks 유저들의 실제 방어 덱(업로드 스탯 그대로).
    /// </summary>
    private static IEnumerator ArenaRankerRoutine()
    {
        JObject cfg = (JObject)config["arenaRanker"];
        var decks = JArray.Parse(File.ReadAllText(Path.Combine(Root, (string)cfg["decksFile"])));
        Func<int, JObject> byRank = r => decks.Cast<JObject>().First(d => (int)d["rank"] == r);
        int allyRank = (int)cfg["allyRank"];
        var allyBase = BalanceArenaPvp.FromPvpDeck((string)byRank(allyRank)["pvpDeck"]);
        var enemyRanks = cfg["enemyRanks"].Select(t => (int)t).ToList();
        int repeat = (int?)cfg["repeat"] ?? 1;
        float duration = (float?)cfg["duration"] ?? 90f;
        var replaceList = cfg["replaceList"].Select(t => (int)t).ToList();
        var pairs = new List<(int replace, int candidate)>();
        if ((bool?)cfg["baseline"] ?? false) pairs.Add((replaceList[0], replaceList[0]));
        foreach (int r0 in replaceList) foreach (int c0 in cfg["candidates"].Select(t => (int)t)) pairs.Add((r0, c0));
        foreach (var (replace, candidate) in pairs)
        {
            var ally = BalanceArenaPvp.Replace(allyBase, replace, UseCandidate(candidate));
            foreach (int er in enemyRanks)
            {
                var enemyDeck = BalanceArenaPvp.FromPvpDeck((string)byRank(er)["pvpDeck"]);
                for (int r = 0; r < repeat; r++)
                {
                    var result = new BalanceArenaPvp.Result();
                    lastStatus = $"arenaRanker {replace}->{candidate} vs {er} #{r}";
                    double realStart = EditorApplication.timeSinceStartup;
                    yield return BalanceArenaPvp.RunSpecs(ally, enemyDeck, duration, (int)config["seed"] + r, result);
                    Append(new JObject
                    {
                        ["mode"] = "arenaRanker",
                        ["allyRank"] = allyRank,
                        ["enemyRank"] = er,
                        ["replace"] = replace,
                        ["candidate"] = candidate,
                        ["ally"] = new JArray(ally.Select(u => u.id)),
                        ["enemy"] = new JArray(enemyDeck.Select(u => u.id)),
                        ["repeat"] = r,
                        ["win"] = result.win,
                        ["lose"] = result.lose,
                        ["elapsed"] = result.elapsed,
                        ["allyHpRatio"] = result.allyHpRatio,
                        ["enemyHpRatio"] = result.enemyHpRatio,
                        ["allyHealed"] = result.allyHealed,
                        ["allyMaxHpSum"] = result.allyMaxHpSum,
                        ["damageToSummons"] = result.damageToSummons,
                        ["enemyDeathTime"] = JObject.FromObject(result.enemyDeathTime.ToDictionary(kv => kv.Key.ToString(), kv => kv.Value)),
                        ["damageByUnit"] = JObject.FromObject(result.damageByUnit.ToDictionary(kv => kv.Key.ToString(), kv => kv.Value)),
                        ["realSeconds"] = EditorApplication.timeSinceStartup - realStart,
                    });
                }
            }
        }
    }

    /// <summary>
    /// 모의 스테이지(BalanceStageWave): config.stageWave = { deck(덱 종류), stageFile, world, startLevel, levelStep, maxWaves, waveTimeout,
    /// replaceList, candidates, baseline, repeat }. 덱 유닛 스탯은 계정 실제 값(NemoStatGetter), 바꾼 자리는 같은 투자에 유닛 계수만 교체.
    /// </summary>
    private static IEnumerator StageWaveRoutine()
    {
        JObject cfg = (JObject)config["stageWave"];
        var userDeckDB = DatabaseCenter.Get<UserDeckDB>();
        var deckType = (UserDeckDB.DeckType)Enum.Parse(typeof(UserDeckDB.DeckType), (string)cfg["deck"]);
        var baseDeck = userDeckDB.GetDeckData(deckType).nemoPosition
            .Select(kv => new BalanceArenaPvp.UnitSpec { id = kv.Key, pos = kv.Value, stat = NemoStatGetter.GetNemoStatData(kv.Key) }).ToList();
        var waves = BalanceStageWave.LoadWaves(Path.Combine(Directory.GetParent(Application.dataPath).FullName, (string)cfg["stageFile"]));
        var replaceList = cfg["replaceList"].Select(t => (int)t).ToList();
        var pairs = new List<(int replace, int candidate)>();
        if ((bool?)cfg["baseline"] ?? false) pairs.Add((replaceList[0], replaceList[0]));
        foreach (int r0 in replaceList) foreach (int c0 in cfg["candidates"].Select(t => (int)t)) pairs.Add((r0, c0));
        int repeat = (int?)cfg["repeat"] ?? 1;
        foreach (var (replace, candidate) in pairs)
        {
            var deck = BalanceArenaPvp.Replace(baseDeck, replace, UseCandidate(candidate));
            for (int r = 0; r < repeat; r++)
            {
                var result = new BalanceStageWave.Result();
                lastStatus = $"stageWave {replace}->{candidate} #{r}";
                double realStart = EditorApplication.timeSinceStartup;
                ArmCaptures(cfg, $"stage_{replace}_{candidate}_{r}");
                yield return BalanceStageWave.Run(deck, waves, (int)cfg["world"], (int)cfg["startLevel"], (int)cfg["levelStep"],
                    (int)cfg["maxWaves"], (float)cfg["waveTimeout"], (int)config["seed"] + r, result);
                Append(new JObject
                {
                    ["mode"] = "stageWave",
                    ["replace"] = replace,
                    ["candidate"] = candidate,
                    ["deck"] = new JArray(deck.Select(u => u.id)),
                    ["repeat"] = r,
                    ["wavesCleared"] = result.wavesCleared,
                    ["kills"] = result.kills,
                    ["elapsed"] = result.elapsed,
                    ["allyHealed"] = result.allyHealed,
                    ["allyMaxHpSum"] = result.allyMaxHpSum,
                    ["waveTimes"] = new JArray(result.waveTimes),
                    ["damageByUnit"] = JObject.FromObject(result.damageByUnit.ToDictionary(kv => kv.Key.ToString(), kv => kv.Value)),
                    ["realSeconds"] = EditorApplication.timeSinceStartup - realStart,
                });
            }
        }
    }

    private static IEnumerator ProbeRoutine()
    {
        int repeat = (int?)config["repeat"] ?? 1;
        var build = new BalanceArena.Build();
        var scenarios = ((JArray)config["probeScenarios"]).Select(t => (string)t).ToList();
        var score = new float[1];
        // probeFps: 프레임 간격(게임 1초당 프레임 수)마다 따로 돌린다. 인게임 배속 x2는 60fps 기기에서 30과 같은 간격이다.
        var fpsList = config["probeFps"]?.Select(t => (float)t).ToList() ?? new List<float> { (float)config["fps"] };
        // probeSpeeds: 인게임 배속마다 고정 간격 끔 · 켬(60프레임 PC 기준)
        var speeds = config["probeSpeeds"]?.Select(t => (float)t).ToList();
        if (speeds != null)
        {
            foreach (int id in Units())
                foreach (bool fixedStep in new[] { false, true })
                    foreach (float speed in speeds)
                    {
                        currentSpeed = speed;
                        currentFixedStep = fixedStep;
                        foreach (string scenario in scenarios)
                            for (int r = 0; r < repeat; r++) yield return Sim(id, build, scenario, "speed", score, r);
                    }
            currentSpeed = 1;
            currentFixedStep = false;
            yield break;
        }
        foreach (int id in Units())
        {
            foreach (float fps in fpsList)
            {
                currentFps = fps;
                foreach (string scenario in scenarios)
                {
                    for (int r = 0; r < repeat; r++) yield return Sim(id, build, scenario, "probe", score, r);
                }
            }
        }
    }

    /// <summary>
    /// 유닛마다: 무기 6종(같은 무기 두 개) → 상위 두 종 조합 → 잠재 단일 옵션 6줄(7종) → 상위 옵션 섞기 3가지 → 최종 빌드로 나머지 시나리오.
    /// 목표 시나리오: 탱커는 생존, 나머지는 단일 대상 DPS. 924가지 잠재 조합을 다 돌리기엔 전투 하나가 실제 10초 이상이라 이렇게 줄였다.
    /// </summary>
    private static IEnumerator FullRoutine()
    {
        var score = new float[1];
        foreach (int id in Units())
        {
            string objective = RoleOf(id) == "Tank" ? "survive" : "single";

            var weaponScores = new Dictionary<int, float>();
            foreach (int w in BalanceArena.MythicWeapons)
            {
                yield return Sim(id, new BalanceArena.Build { weaponA = w, weaponB = w }, objective, "weapon", score);
                weaponScores[w] = score[0];
            }
            int[] top = weaponScores.OrderByDescending(p => p.Value).Select(p => p.Key).Take(2).ToArray();
            var noPotential = new BalanceArena.Build { weaponA = top[0], weaponB = top[0] };
            float noPotentialScore = weaponScores[top[0]];
            var mix = new BalanceArena.Build { weaponA = top[0], weaponB = top[1] };
            yield return Sim(id, mix, objective, "weaponMix", score);
            if (score[0] > noPotentialScore) { noPotential = mix; noPotentialScore = score[0]; }

            var candidates = new List<KeyValuePair<BalanceArena.Build, float>>();
            var optionScores = new Dictionary<int, float>();
            for (int o = 1; o <= BalanceArena.OPTION_COUNT; o++)
            {
                var pure = noPotential.Clone();
                pure.options = Enumerable.Repeat(o, 6).ToList();
                yield return Sim(id, pure, objective, "pure", score);
                optionScores[o] = score[0];
                candidates.Add(new KeyValuePair<BalanceArena.Build, float>(pure, score[0]));
            }

            int[] rank = optionScores.OrderByDescending(p => p.Value).Select(p => p.Key).ToArray();
            int[][] mixes =
            {
                new[] { rank[0], rank[0], rank[0], rank[1], rank[1], rank[1] },
                new[] { rank[0], rank[0], rank[0], rank[0], rank[1], rank[1] },
                new[] { rank[0], rank[0], rank[1], rank[1], rank[2], rank[2] },
            };
            foreach (int[] options in mixes)
            {
                var candidate = noPotential.Clone();
                candidate.options = options.ToList();
                yield return Sim(id, candidate, objective, "mix", score);
                candidates.Add(new KeyValuePair<BalanceArena.Build, float>(candidate, score[0]));
            }
            BalanceArena.Build best = candidates.OrderByDescending(p => p.Value).First().Key;

            foreach (string scenario in new[] { "single", "multi", "survive" })
            {
                if (scenario == objective) continue;
                yield return Sim(id, noPotential, scenario, "finalNoPotential", score);
                yield return Sim(id, best, scenario, "final", score);
            }
            Append(new JObject
            {
                ["unit"] = id,
                ["tag"] = "summary",
                ["objective"] = objective,
                ["noPotential"] = noPotential.ToString(),
                ["noPotentialScore"] = noPotentialScore,
                ["best"] = best.ToString(),
                ["bestScore"] = candidates.Max(p => p.Value),
            });
        }
    }

    /// <summary>
    /// 단일 대상 DPS만 잰다. 1단계: 모든 유닛을 같은 기본 빌드(롱소드×2, 잠재 없음)로 한 번씩 → 순위를 빨리 본다.
    /// 2단계: 유닛마다 무기 6종(같은 무기 두 개, 잠재 없음) → 가장 좋은 무기로 잠재 단일 옵션 6줄(7종) → 상위 옵션 섞기 2가지.
    /// </summary>
    private static IEnumerator DpsRoutine()
    {
        var score = new float[1];
        List<int> units = Units();
        foreach (int id in units)
        {
            yield return Sim(id, new BalanceArena.Build(), "single", "base", score);
        }

        foreach (int id in units)
        {
            var weaponScores = new Dictionary<int, float>();
            foreach (int w in BalanceArena.MythicWeapons)
            {
                if (w == 5006) { weaponScores[w] = float.NaN; continue; } // 롱소드×2는 1단계에서 쟀다
                yield return Sim(id, new BalanceArena.Build { weaponA = w, weaponB = w }, "single", "weapon", score);
                weaponScores[w] = score[0];
            }
            weaponScores.Remove(5006);
            int bestWeapon = weaponScores.OrderByDescending(p => p.Value).First().Key;
            var optionScores = new Dictionary<int, float>();
            for (int o = 1; o <= BalanceArena.OPTION_COUNT; o++)
            {
                var pure = new BalanceArena.Build { weaponA = bestWeapon, weaponB = bestWeapon, options = Enumerable.Repeat(o, 6).ToList() };
                yield return Sim(id, pure, "single", "pure", score);
                optionScores[o] = score[0];
            }
            int[] rank = optionScores.OrderByDescending(p => p.Value).Select(p => p.Key).ToArray();
            foreach (int[] options in new[]
            {
                new[] { rank[0], rank[0], rank[0], rank[1], rank[1], rank[1] },
                new[] { rank[0], rank[0], rank[1], rank[1], rank[2], rank[2] },
            })
            {
                yield return Sim(id, new BalanceArena.Build { weaponA = bestWeapon, weaponB = bestWeapon, options = options.ToList() }, "single", "mix", score);
            }
        }
    }

    /// <summary>
    /// 계산 방식용 측정. 1) 유닛 × 무기 조합(21) × 잠재 한 줄(없음+7종)의 아웃게임 스탯을 기록한다(전투 없이 즉시).
    /// 2) 롱소드×2에서 공속·스킬피해·쿨감 잠재 6줄로 한 번씩 전투해 그 스탯이 DPS를 얼마나 올리는지 잰다.
    /// 공격력·치명은 공식으로 계산하므로 전투가 필요 없다. 기본 DPS(롱소드×2, 잠재 없음)는 dps 모드 1단계 값을 쓴다.
    /// </summary>
    private static IEnumerator SensRoutine()
    {
        List<int> units = Units();
        int[] weapons = BalanceArena.MythicWeapons;
        foreach (int id in units)
        {
            for (int a = 0; a < weapons.Length; a++)
            {
                for (int b = a; b < weapons.Length; b++)
                {
                    for (int o = 0; o <= BalanceArena.OPTION_COUNT; o++)
                    {
                        var build = new BalanceArena.Build { weaponA = weapons[a], weaponB = weapons[b] };
                        if (o > 0) build.options.Add(o);
                        BalanceArena.ApplyBuild(id, build);
                        NemoInfoDatabase.NemoStatData stat = NemoStatGetter.GetNemoStatData(id);
                        Append(new JObject
                        {
                            ["unit"] = id,
                            ["tag"] = "stat",
                            ["weaponA"] = build.weaponA,
                            ["weaponB"] = build.weaponB,
                            ["option"] = o,
                            ["damage"] = stat.damage,
                            ["hp"] = stat.hp,
                            ["crit"] = stat.criticalChance,
                            ["critDmg"] = stat.criticalDamage,
                            ["attackSpeed"] = stat.attackSpeed,
                            ["finalDamage"] = stat.finalDamage,
                            ["skillDamage"] = new JArray(stat.skillDamage),
                            ["skillCoolTime"] = new JArray(stat.skillCoolTime),
                        });
                    }
                }
            }
            yield return null;
        }

        var score = new float[1];
        foreach (int id in units)
        {
            foreach (int o in new[] { 0, 7, 6, 5 })
            {
                yield return Sim(id, new BalanceArena.Build { options = o == 0 ? new List<int>() : Enumerable.Repeat(o, 6).ToList() }, "single", o == 0 ? "base" : "sens", score);
            }
        }
    }

    /// <summary>config의 builds 목록([{unit, weaponA, weaponB, options}])을 그대로 전투해 계산값을 검증한다.</summary>
    private static IEnumerator BuildsRoutine()
    {
        var score = new float[1];
        foreach (JObject b in (JArray)config["builds"])
        {
            var build = new BalanceArena.Build
            {
                weaponA = (int)b["weaponA"],
                weaponB = (int)b["weaponB"],
                options = b["options"].Select(t => (int)t).ToList(),
            };
            yield return Sim((int)b["unit"], build, "single", (string)b["tag"] ?? "check", score, (int?)b["repeat"] ?? 0);
        }
    }

    /// <summary>
    /// 스킬 계수를 메모리에서만 바꿔 가며 비교한다. config: "variants": [{tag, unit, factors: {"skill1_2_factor": [..3단계..], ...}}],
    /// "probeScenarios"의 시나리오마다 기본 빌드로 전투. 변형마다 원래 값으로 되돌린 뒤 적용한다(테이블 파일은 안 바뀜).
    /// </summary>
    private static IEnumerator SkillVariantsRoutine()
    {
        var score = new float[1];
        var scenarios = ((JArray)config["probeScenarios"]).Select(t => (string)t).ToList();
        var skillInfoDatabase = DatabaseCenter.Get<SkillInfoDatabase>();
        foreach (JObject variant in (JArray)config["variants"])
        {
            int unit = (int)variant["unit"];
            SkillInfoDatabase.SkillInfo info = skillInfoDatabase.GetSkillInfo(unit);
            var originals = new Dictionary<System.Reflection.FieldInfo, float[]>();
            foreach (var field in typeof(SkillInfoDatabase.SkillInfo).GetFields().Where(f => f.FieldType == typeof(float[])))
            {
                originals[field] = (float[])((float[])field.GetValue(info)).Clone();
            }
            JObject factors = (JObject)variant["factors"] ?? new JObject();
            foreach (var pair in factors)
            {
                typeof(SkillInfoDatabase.SkillInfo).GetField(pair.Key).SetValue(info, pair.Value.Select(t => (float)t).ToArray());
            }
            foreach (string scenario in scenarios)
            {
                yield return Sim(unit, new BalanceArena.Build(), scenario, (string)variant["tag"], score);
            }
            foreach (var pair in originals) pair.Key.SetValue(info, pair.Value);
        }
    }
}
