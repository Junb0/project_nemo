using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static SteamText;
using UniRx;

// 스팀판 로비(docs/steam/PLAN.md 2-10 · 4-7). 1920×1080 메타 화면. 빌드는 스팀 전용 씬(SteamLobby.unity)에서, 에디터는 자동 검증이 쓰는 모바일 로비 위를 덮어 뜬다.
// 지역 지도(5지역 9판) → 판 선택 → 덱 편성(칸 3 · 4 · 5, 잠긴 유닛 숨김) → 입장. 연구소(기존 연구소 화면 복제), 유닛 목록(해금 · 숙련), 유물 도감, 훈장 잔액.
// 입장은 모바일 로비 물건을 쓰지 않고 바로 판 정보를 넣고 씬을 바꾼다(Enter).
public class SteamLobby : MonoBehaviour
{
    public const string LOBBY_SCENE = "LobbyScene_Lobby_back_back"; // 모바일 로비(에디터 전용)
    public const string STEAM_SCENE = "SteamLobby";                 // 빌드의 2번 씬(SteamBuildSettings.BuildScenes)
    private const string STAGE_SCENE = "StageTest";

    public static SteamLobby Instance { get; private set; }

    private RectTransform root, frame, content; // root = 화면 전체(바탕), frame = 가운데 1920×1080
    private TextMeshProUGUI medalText, gradeText;
    private int deckRun;
    private readonly Dictionary<int, Vector2Int> deckPick = new Dictionary<int, Vector2Int>(); // 유닛 id → 자리(덱 세이브 좌표)
    private List<int> deckUnlocked = new List<int>();
    public IReadOnlyDictionary<int, Vector2Int> DeckPick => deckPick;
    public string CurrentPanel { get; private set; } = "";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Hook()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (!SteamMode.Enabled || (scene.name != LOBBY_SCENE && scene.name != STEAM_SCENE) || Instance != null) return;
        var canvas = SteamUi.Canvas("SteamLobby", 200);
        SceneManager.MoveGameObjectToScene(canvas.gameObject, scene);
        canvas.gameObject.AddComponent<SteamLobby>();
    }

    private void Awake() => Instance = this;
    private void OnDestroy() { if (Instance == this) Instance = null; }

    private IEnumerator Start()
    {
        yield return null; // 로비 DB · 글꼴이 준비된 다음
        if (gameObject.scene.name == STEAM_SCENE) EventBroadcaster.Broadcast(new PlayBGM(1)); // 모바일 로비에서는 LobbySystem이 튼다
        root = SteamUi.Fill(transform, "Root");
        SteamUi.Image(root, SteamUi.Dim);
        frame = SteamUi.Frame(root);
        BuildTopBar();
        content = SteamUi.Rect(frame, "Content", Vector2.zero, Vector2.one, new Vector2(0, 0), new Vector2(0, -110));
        ShowMap();
    }

    private void Update()
    {
        // 판이 끝나 스테이지 씬이 내려가면 다시 보인다.
        if (root != null && !root.gameObject.activeSelf && !SceneManager.GetSceneByName(STAGE_SCENE).isLoaded)
        {
            root.gameObject.SetActive(true);
            ShowMap();
        }
    }

    // ---------- 위 막대 ----------
    private void BuildTopBar()
    {
        var bar = SteamUi.Box(frame, "TopBar", 0, 0, 1920, 110);
        SteamUi.Image(SteamUi.Rect(bar, "Back", Vector2.zero, Vector2.one, new Vector2(-2000, 0), new Vector2(2000, 2000)), SteamUi.Panel); // 화면 위 · 좌우 끝까지
        var title = SteamUi.Box(bar, "Title", 40, 15, 420, 80);
        SteamUi.Text(title, T("common.title"), 52, TextAlignmentOptions.Left).Fit();
        var medal = SteamUi.Box(bar, "Medals", 470, 15, 380, 80);
        medalText = SteamUi.Text(medal, "", 38, TextAlignmentOptions.Left, new Color(1f, 0.88f, 0.45f));
        var grade = SteamUi.Box(bar, "Grade", 800, 15, 300, 80);
        gradeText = SteamUi.Text(grade, "", 30, TextAlignmentOptions.Left, new Color(0.75f, 0.85f, 1f));
        SteamUi.Button(bar, T("lobby.map"), 1110, 18, 140, 74, ShowMap);
        SteamUi.Button(bar, T("lobby.lab"), 1260, 18, 150, 74, ShowLab);
        SteamUi.Button(bar, T("lobby.units"), 1420, 18, 140, 74, ShowUnits);
        SteamUi.Button(bar, T("lobby.codex"), 1570, 18, 180, 74, ShowCodex, size: 30);
        SteamUi.Button(bar, T("common.settings"), 1760, 18, 140, 74, SteamSettings.Open);
    }

    /// <summary>언어를 바꿨을 때 다시 그린다.</summary>
    public void Rebuild()
    {
        if (root == null) return;
        DestroyImmediate(frame.Find("TopBar").gameObject);
        BuildTopBar();
        ShowMap();
    }

    private void RefreshTop()
    {
        medalText.text = T("lobby.medals", DatabaseCenter.Get<SteamMetaDB>().Medals);
        // 9판 클리어 뒤: 지역 자유 선택 + 원정 등급 자리(등급 기능은 다음 묶음)
        bool allClear = DatabaseCenter.Get<SteamCampaignDB>().IsCleared(SteamCampaign.Runs.Length);
        gradeText.text = allClear ? T("lobby.grade", DatabaseCenter.Get<SteamMetaDB>().BestGrade) : "";
    }

    private void Open(string name)
    {
        CurrentPanel = name;
        SteamUi.Clear(content);
        RefreshTop();
    }

    // ---------- 이어하기 ----------
    private RectTransform resumeBox;
    public bool ResumeShown => resumeBox != null;

    /// <summary>하던 판이 있으면 로비 위에 띄운다. 이어 하거나 포기해야 닫힌다.</summary>
    private void ShowResume()
    {
        if (resumeBox != null) DestroyImmediate(resumeBox.gameObject);
        resumeBox = null;
        var s = SteamResume.Saved;
        if (s == null) return;
        resumeBox = SteamUi.Fill(root, "Resume");
        SteamUi.Image(resumeBox, new Color(0, 0, 0, 0.8f));
        var box = SteamUi.Box(SteamUi.Frame(resumeBox), "Box", 510, 250, 900, 560);
        SteamUi.Image(box, SteamUi.Panel);
        SteamUi.Text(SteamUi.Box(box, "Title", 0, 36, 900, 70), T("resume.title"), 48);
        string name = RunTitle((SteamMission.Mode)s.mode, s.runNo, s.grade);
        SteamUi.Text(SteamUi.Box(box, "Run", 30, 120, 840, 56), name, 38, color: new Color(1f, 0.88f, 0.45f)).Fit();
        SteamUi.Text(SteamUi.Box(box, "Wave", 30, 178, 840, 50), T("resume.wave", s.act + 1), 32);
        float x = (900 - s.deck.Count * 130 + 20) / 2f;
        for (int i = 0; i < s.deck.Count; i++) SteamUi.UnitIcon(box, s.deck[i].id, x + i * 130, 245, 110);
        bool sure = false;
        Button give = null;
        give = SteamUi.Button(box, T("resume.give_up"), 60, 410, 370, 100, () =>
        {
            if (sure) { GiveUpResume(); return; }
            sure = true; // 지워지면 되돌릴 수 없어서 한 번 더 묻는다
            give.GetComponentInChildren<TMP_Text>().text = T("resume.give_up_sure");
        }, size: 34);
        SteamUi.Button(box, T("resume.go"), 470, 410, 370, 100, Resume, green: true, size: 44);
    }

    /// <summary>"3판 · 사막 · 원정 등급 2"처럼 판 이름(이어하기 창 · 판 결과 창).</summary>
    public static string RunTitle(SteamMission.Mode mode, int runNo, int grade)
    {
        string name = mode == SteamMission.Mode.Endless ? T("mode.endless") : mode == SteamMission.Mode.BossRush ? T("mode.boss_rush") : mode == SteamMission.Mode.Daily ? T("mode.daily", runNo) : T("deck.title", runNo, SteamCampaign.Get(runNo).RegionName);
        return grade > 0 ? name + " · " + T("lobby.grade", grade) : name;
    }

    public void Resume()
    {
        var run = SteamCampaign.Get(SteamResume.Saved.runNo);
        SteamResume.Prepare();
        Load(run);
    }

    public void GiveUpResume()
    {
        SteamResume.Clear();
        ShowMap();
    }

    // ---------- 지역 지도 ----------
    public void ShowMap()
    {
        ShowResume();
        Open("map");
        var db = DatabaseCenter.Get<SteamCampaignDB>();
        var meta = DatabaseCenter.Get<SteamMetaDB>();
        bool free = SteamMission.IsEnding;
        SteamMission.Selected = SteamMission.Mode.Campaign;
        var regions = SteamCampaign.Runs.GroupBy(r => r.region).ToArray();
        float w = 352, gap = 18, x0 = (1920 - (regions.Length * w + (regions.Length - 1) * gap)) / 2f;
        var head = SteamUi.Box(content, "Head", 0, 20, 1920, 60);
        if (free) DrawEnding(head); else SteamUi.Text(head, T("map.head"), 34);
        for (int i = 0; i < regions.Length; i++)
        {
            var g = regions[i];
            var col = SteamUi.Box(content, "Region " + g.Key, x0 + i * (w + gap), free ? 120 : 100, w, free ? 680 : 840);
            SteamUi.Image(col, SteamUi.Panel);
            var bgBox = SteamUi.Box(col, "Bg", 8, 8, w - 16, 300);
            var bg = bgBox.gameObject.AddComponent<Image>();
            bg.sprite = AddressableLoader.Load<Sprite>("StageBackground/" + g.First().themeKey);
            bg.preserveAspect = false;
            bg.raycastTarget = false;
            var name = SteamUi.Box(col, "Name", 0, 250, w, 60);
            SteamUi.Image(name, new Color(0, 0, 0, 0.55f));
            SteamUi.Text(name, g.First().RegionName, 40);
            float y = 330;
            foreach (var run in g)
            {
                bool open = free || db.IsOpen(run.no);
                bool cleared = db.IsCleared(run.no);
                string label = T("map.run", run.no, run.waves) + "\n" + (cleared && meta.RunGrade(run.no) > 0 ? T("map.grade", meta.RunGrade(run.no)) : cleared ? T("map.cleared") : open ? T("map.deck", run.deckSlots) : T("map.locked"));
                int no = run.no;
                var b = SteamUi.Button(col, label, 24, y, w - 48, 150, () => ShowDeck(no), green: cleared, size: 32);
                if (!open) { b.interactable = false; b.GetComponent<Image>().color = SteamUi.Locked; }
                y += 170;
            }
        }
    }

    // 엔딩 뒤: 위에 원정 등급 고르기와 쌓인 규칙, 아래에 모드 3가지
    private void DrawEnding(RectTransform head)
    {
        var meta = DatabaseCenter.Get<SteamMetaDB>();
        int open = SteamMission.OpenGrade;
        int grade = SteamMission.SelectedGrade = Mathf.Clamp(SteamMission.SelectedGrade, 0, open);
        SteamUi.Text(head, grade == 0 ? T("grade.none") : T("grade.title", grade), 38);
        var prev = SteamUi.Button(content, "<", 700, 18, 80, 64, () => { SteamMission.SelectedGrade--; ShowMap(); });
        var next = SteamUi.Button(content, ">", 1140, 18, 80, 64, () => { SteamMission.SelectedGrade++; ShowMap(); });
        prev.interactable = grade > 0;
        next.interactable = grade < open;
        string rules = grade == 0 ? T("grade.hint") : string.Join(" · ", Enumerable.Range(1, grade).Where(g => !(g == 1 && grade >= 9)).Select(g => T("grade.rule." + g)));
        SteamUi.Text(SteamUi.Box(content, "Rules", 60, 82, 1800, 36), rules, 24, color: new Color(0.8f, 0.85f, 0.95f)).Fit();

        var daily = meta.GetDaily(SteamMission.Today);
        ModeButton(0, SteamMission.Mode.Endless, T("mode.endless"), meta.EndlessBest > 0 ? T("mode.endless_best", meta.EndlessBest) : T("mode.no_record"));
        ModeButton(1, SteamMission.Mode.BossRush, T("mode.boss_rush"), meta.BossRushTime > 0 ? T("mode.boss_time", Clock(meta.BossRushTime)) : meta.BossRushBest > 0 ? T("mode.boss_best", meta.BossRushBest) : T("mode.no_record"));
        ModeButton(2, SteamMission.Mode.Daily, T("mode.daily", SteamMission.DailyRun), daily == null ? T("mode.no_record") : daily.cleared ? T("mode.daily_clear", Clock(daily.sec)) : T("mode.daily_best", daily.wave));
    }

    private static string Clock(float sec) => $"{(int)sec / 60}:{(int)sec % 60:00}";

    private void ModeButton(int slot, SteamMission.Mode mode, string title, string record)
    {
        SteamUi.Button(content, title + "\n<size=70%>" + record + "</size>", 44 + slot * 618, 820, 596, 130, () => ShowMode(mode), green: true, size: 36);
    }

    /// <summary>엔딩 뒤 모드의 덱 편성 화면.</summary>
    public void ShowMode(SteamMission.Mode mode)
    {
        SteamMission.Selected = mode;
        ShowDeck(SteamMission.RunNo(mode));
    }

    // ---------- 덱 편성 ----------
    // 왼쪽 배치판: 끌어서 자리를 옮기고 판 밖에 놓으면 뺀다. 오른쪽 목록: 누르면 넣고 빼고, 배치판으로 끌면 그 자리에 넣는다.
    public void ShowDeck(int runNo)
    {
        Open("deck");
        deckRun = runNo;
        var run = SteamCampaign.Get(runNo);
        deckUnlocked = SteamCampaign.UnlockedUnits(DatabaseCenter.Get<SteamCampaignDB>());
        deckPick.Clear();
        var deckDb = DatabaseCenter.Get<UserDeckDB>();
        foreach (var d in deckDb.GetDeckData(deckDb.GetCurrentStageDeckType()).nemoPosition)
            if (d.Key != 0 && deckUnlocked.Contains(d.Key) && deckPick.Count < run.deckSlots) deckPick[d.Key] = d.Value;
        AutoPickDeck();
        DrawDeck();
    }

    private void DrawDeck()
    {
        var run = SteamCampaign.Get(deckRun);
        SteamUi.Clear(content);
        SteamUi.Text(SteamUi.Box(content, "Head", 0, 12, 1920, 60), DeckTitle(run) + " — " + T("deck.count", deckPick.Count, run.deckSlots), 40);

        const float size = 690, icon = 100;
        var field = SteamUi.Box(content, "Field", 50, 90, size, size);
        SteamUi.Image(field, SteamUi.Panel);
        // 전장 카메라와 같은 쪽으로 눕힌 배경
        var bg = SteamUi.Icon(field, AddressableLoader.Load<Sprite>("StageBackground/" + run.themeKey), 0, 0, size);
        bg.preserveAspect = false;
        bg.rectTransform.pivot = new Vector2(0.5f, 0.5f);
        bg.rectTransform.anchoredPosition = new Vector2(size / 2, -size / 2);
        bg.transform.localRotation = Quaternion.Euler(0, 0, -SteamLandscape.ROLL);
        SteamUi.Image(SteamUi.Box(field, "Front", size * 0.7f, 0, 3, size), new Color(1, 1, 1, 0.35f)).raycastTarget = false;
        SteamUi.Text(SteamUi.Box(field, "Back label", 0, 6, size * 0.7f, 36), T("deck.rear"), 26, color: new Color(1, 1, 1, 0.8f));
        SteamUi.Text(SteamUi.Box(field, "Front label", size * 0.7f, 6, size * 0.3f, 36), T("deck.front"), 26, color: new Color(1, 1, 1, 0.8f)).Fit();
        SteamUi.Text(SteamUi.Box(content, "Tip", 50, 90 + size + 4, size, 36), T("deck.tip"), 24, color: new Color(0.8f, 0.85f, 0.95f));

        foreach (var d in deckPick)
        {
            int id = d.Key;
            var v = SteamDeckField.ToView(d.Value) * size;
            var info = DatabaseCenter.Get<NemoInfoDatabase>().GetNemoInfo(id);
            var unit = SteamUi.Box(field, "Field unit " + id, v.x - icon / 2, v.y - icon / 2, icon, icon);
            SteamUi.Image(unit, new Color(0, 0, 0, 0.28f)); // 잡는 자리
            var pic = SteamUi.UnitIcon(unit, id, 14, 2, icon - 28);
            SteamUi.Text(SteamUi.Box(unit, "Name", -30, icon - 30, icon + 60, 30), info.name, 22);
            MakeDraggable(unit.gameObject, field, pic.sprite, null, p =>
            {
                if (p == null) deckPick.Remove(id);
                else MoveTo(id, SteamDeckField.ToSave(p.Value));
                DrawDeck();
            });
        }

        int cols = 8; float cw = 134, ch = 142, gap = 6, x0 = 790;
        for (int i = 0; i < deckUnlocked.Count; i++)
        {
            int id = deckUnlocked[i];
            bool on = deckPick.ContainsKey(id);
            var info = DatabaseCenter.Get<NemoInfoDatabase>().GetNemoInfo(id);
            var cell = SteamUi.Box(content, "Unit " + id, x0 + (i % cols) * (cw + gap), 90 + (i / cols) * (ch + gap), cw, ch);
            SteamUi.Image(cell, Color.white, on ? SteamUi.Green : SteamUi.Blue);
            var sprite = SteamUi.UnitIcon(cell, id, (cw - 60) / 2, 10, 60).sprite;
            SteamUi.Text(SteamUi.Box(cell, "Name", 2, 74, cw - 4, 32), info.name, 22);
            SteamUi.Text(SteamUi.Box(cell, "Mastery", 2, 106, cw - 4, 28), T("unit.mastery", SteamMeta.Mastery(id)), 19, color: new Color(1f, 0.95f, 0.75f));
            MakeDraggable(cell.gameObject, field, sprite, () => ToggleUnit(id), p =>
            {
                if (p == null) return;
                if (!deckPick.ContainsKey(id) && deckPick.Count >= run.deckSlots) return;
                MoveTo(id, SteamDeckField.ToSave(p.Value));
                DrawDeck();
            });
        }
        SteamUi.Button(content, T("common.back"), 960, 850, 340, 100, ShowMap);
        var enter = SteamUi.Button(content, T("deck.enter"), 1340, 850, 340, 100, Enter, green: true, size: 44);
        enter.interactable = deckPick.Count > 0;
    }

    private static string DeckTitle(SteamCampaign.Run run)
    {
        switch (SteamMission.Selected)
        {
            case SteamMission.Mode.Endless: return T("mode.endless");
            case SteamMission.Mode.BossRush: return T("mode.boss_rush");
            case SteamMission.Mode.Daily: return T("mode.daily", run.no) + " · " + run.RegionName;
            default: return T("deck.title", run.no, run.RegionName) + (SteamMission.SelectedGrade > 0 && SteamMission.IsEnding ? " · " + T("grade.title", SteamMission.SelectedGrade) : "");
        }
    }

    private void MakeDraggable(GameObject go, RectTransform field, Sprite sprite, System.Action onClick, System.Action<Vector2?> onDrop)
    {
        var drag = go.AddComponent<SteamDragUnit>();
        drag.field = field; drag.layer = root; drag.sprite = sprite; drag.onClick = onClick; drag.onDrop = onDrop;
    }

    private void ToggleUnit(int id)
    {
        if (!deckPick.Remove(id) && deckPick.Count < SteamCampaign.Get(deckRun).deckSlots) deckPick[id] = SteamDeckField.DefaultSpot(deckPick, id);
        DrawDeck();
    }

    /// <summary>다른 유닛과 겹치는 자리면 그 유닛과 자리를 바꾸고(새로 넣는 유닛이면 무시), 아니면 옮긴다.</summary>
    public bool MoveTo(int id, Vector2Int p)
    {
        foreach (var d in deckPick)
        {
            if (d.Key == id || Vector2.Distance(d.Value, p) >= SteamDeckField.SPACING) continue;
            if (!deckPick.TryGetValue(id, out var from)) return false;
            p = d.Value;
            deckPick[d.Key] = from;
            deckPick[id] = p;
            return true;
        }
        deckPick[id] = p;
        return true;
    }

    public void AutoPickDeck()
    {
        var run = SteamCampaign.Get(deckRun);
        if (run == null) return;
        foreach (int id in deckUnlocked)
            if (deckPick.Count < run.deckSlots && !deckPick.ContainsKey(id)) deckPick[id] = SteamDeckField.DefaultSpot(deckPick, id);
    }

    /// <summary>자동 측정용: 덱을 정해진 유닛으로 바꾼다(자리는 기본 자리).</summary>
    public void SetDeckForTest(IEnumerable<int> ids)
    {
        deckPick.Clear();
        foreach (int id in ids) deckPick[id] = SteamDeckField.DefaultSpot(deckPick, id);
    }

    public void Enter()
    {
        var run = SteamCampaign.Get(deckRun);
        if (run == null || deckPick.Count == 0) return;
        var deckDb = DatabaseCenter.Get<UserDeckDB>();
        deckDb.ApplyDeck(deckDb.GetCurrentStageDeckType(), deckPick);
        Load(run);
    }

    private void Load(SteamCampaign.Run run)
    {
        SteamDevRun.Selected = SteamCampaign.FileName(run.no);
        var loading = FindFirstObjectByType<SceneLoadingSystem>();
        if (loading == null) { Debug.LogError("[SteamLobby] 씬 전환 담당이 없습니다."); return; }
        root.gameObject.SetActive(false);
        // 모바일의 QuickWorldButton.OnClick → DisplayStageInformation.OnPlayStage가 넣던 값과 같다(노멀 모드, 입장 비용 없음).
        string key = run.enterWorld + "-1";
        NormalStageSystem.STAGE_TYPE = StageType.STAGE;
        NormalStageSystem.STAGE_KEY = key;
        NormalStageSystem.stageInfo.isHardMode = false;
        StageFlowController.SetStageKey(key, run.enterWorld, 1, key, new StageFlowData
        {
            stageInfoDatabase = DatabaseCenter.Get<StageInfoDatabase>(),
            targetStageDB = DatabaseCenter.Get<StageDB>(),
        });
        loading.StartLoad(gameObject.scene.buildIndex, 3);
    }

    // ---------- 연구소 ----------
    // 모바일 연구소 프리팹(LabAlt)은 세로 화면용 스크롤 트리라 가로 화면에 넣으면 노드가 겹치고 업그레이드 창이 잘려서,
    // 같은 표 · DB(LabTreeInfoDatabase · LabTreeDB · 효과 문구)를 쓰는 12칸 판으로 보여 준다.
    public void ShowLab()
    {
        Open("lab");
        var info = DatabaseCenter.Get<LabTreeInfoDatabase>();
        var labDb = DatabaseCenter.Get<LabTreeDB>();
        var text = DatabaseCenter.Get<OutGameValueInfoDatabase>();
        var meta = DatabaseCenter.Get<SteamMetaDB>();
        var ids = info.GetLapTreeIds().OrderBy(i => i).ToArray();
        var head = SteamUi.Box(content, "Head", 0, 10, 1920, 60);
        SteamUi.Text(head, T("lab.head", ids.Count(i => labDb.GetLabTreeLevel(i) > 0), ids.Length), 34);
        int cols = 4; float cw = 440, ch = 268, gap = 18;
        float x0 = (1920 - (cols * cw + (cols - 1) * gap)) / 2f;
        for (int k = 0; k < ids.Length; k++)
        {
            int id = ids[k];
            var node = info.GetLabTreeInfo(id);
            int lv = labDb.GetLabTreeLevel(id);
            bool max = lv >= node.labTreeMaxLevel;
            var missing = node.labTreePrerequisites.Where(p => labDb.GetLabTreeLevel(p.Key) < p.Value)
                .Select(p => $"{info.GetLabTreeInfo(p.Key).name} {p.Value}").ToArray();
            int cost = max ? 0 : node.GetLabTreeLevelData(lv + 1).labTreeCost;
            var cell = SteamUi.Box(content, "Node " + id, x0 + (k % cols) * (cw + gap), 80 + (k / cols) * (ch + gap), cw, ch);
            SteamUi.Image(cell, missing.Length > 0 ? SteamUi.Locked : SteamUi.Panel);
            SteamUi.Text(SteamUi.Box(cell, "Name", 16, 10, cw - 140, 50), node.name, 34, TextAlignmentOptions.Left).Fit();
            SteamUi.Text(SteamUi.Box(cell, "Level", 16, 10, cw - 32, 50), max ? "MAX" : $"{lv} / {node.labTreeMaxLevel}", 30, TextAlignmentOptions.Right, new Color(1f, 0.88f, 0.45f));
            string now = lv > 0 ? text.GetOutGameValueText(node.outGameValueType, node.GetLabTreeLevelData(lv).labTreeStatValue) : T("lab.locked");
            string next = max ? "" : " → " + text.GetOutGameValueText(node.outGameValueType, node.GetLabTreeLevelData(lv + 1).labTreeStatValue);
            SteamUi.Text(SteamUi.Box(cell, "Effect", 16, 66, cw - 32, 80), now + next, 28, TextAlignmentOptions.TopLeft);
            if (missing.Length > 0)
                SteamUi.Text(SteamUi.Box(cell, "Need", 16, 186, cw - 32, 64), T("lab.need", string.Join(", ", missing)), 26, TextAlignmentOptions.Left, new Color(0.9f, 0.9f, 0.9f));
            else if (!max)
            {
                var b = SteamUi.Button(cell, T("lab.upgrade", cost), 16, 176, cw - 32, 76, () =>
                {
                    if (!meta.SpendMedals(cost)) return;
                    labDb.AddLabTreeLevel(id); // 스팀 모드: SteamMeta.labLevels에 저장
                    SteamMetrics.MetaSpend(id, meta.GetLabLevel(id), cost, meta.Medals);
                    ShowLab();
                }, green: true, size: 30);
                b.interactable = meta.Medals >= cost;
            }
        }
    }

    // ---------- 유닛 목록 ----------
    public void ShowUnits()
    {
        Open("units");
        var all = SteamCampaign.StartUnits.Concat(SteamCampaign.Runs.SelectMany(r => r.unlockUnits)).Concat(SteamEnding.Units).Distinct().ToList();
        var unlockAt = new Dictionary<int, int>();
        foreach (var r in SteamCampaign.Runs) foreach (int id in r.unlockUnits) if (!unlockAt.ContainsKey(id)) unlockAt[id] = r.no;
        var head = SteamUi.Box(content, "Head", 0, 10, 1920, 60);
        int have = all.Count(SteamCampaign.IsUnlocked);
        SteamUi.Text(head, T("unit.head", have, all.Count), 32);
        int cols = 12; float cw = 148, ch = 196, gap = 8;
        float x0 = (1920 - (cols * cw + (cols - 1) * gap)) / 2f;
        for (int i = 0; i < all.Count; i++)
        {
            int id = all[i];
            bool locked = !SteamCampaign.IsUnlocked(id);
            var cell = UnitCellSmall(content, id, x0 + (i % cols) * (cw + gap), 80 + (i / cols) * (ch + gap), cw, ch, locked,
                !locked ? null : unlockAt.TryGetValue(id, out int at) ? T("unit.unlock_at", at) : SteamMission.IsEnding ? T("unit.cond." + id) : T("unit.after_ending"));
        }
    }

    private RectTransform UnitCellSmall(Transform parent, int id, float x, float y, float w, float h, bool locked, string lockText)
    {
        var cell = SteamUi.Box(parent, "Unit " + id, x, y, w, h);
        SteamUi.Image(cell, locked ? SteamUi.Locked : Color.white, locked ? null : SteamUi.Blue);
        var info = DatabaseCenter.Get<NemoInfoDatabase>().GetNemoInfo(id);
        if (locked) SteamUi.Icon(cell, null, (w - 80) / 2, 14, 80); else SteamUi.UnitIcon(cell, id, (w - 80) / 2, 14, 80);
        SteamUi.Text(SteamUi.Box(cell, "Name", 2, 102, w - 4, 40), locked ? "???" : info.name, 24);
        int m = SteamMeta.Mastery(id), runs = DatabaseCenter.Get<SteamMetaDB>().GetUnitRuns(id);
        string sub = locked ? lockText : m >= 3 ? T("unit.mastery", 3) : T("unit.mastery_next", m, runs, SteamMeta.MASTERY_RUNS[m]);
        SteamUi.Text(SteamUi.Box(cell, "Sub", 2, 144, w - 4, 46), sub, sub.Length > 12 ? 16 : 20, color: new Color(1f, 0.95f, 0.75f));
        return cell;
    }

    // ---------- 유물 도감 ----------
    public void ShowCodex()
    {
        Open("codex");
        var meta = DatabaseCenter.Get<SteamMetaDB>();
        var arts = DatabaseCenter.Get<ArtifactInfoDB>().ArtifactDic.Values.OrderBy(a => a.grade).ThenBy(a => a.id).ToList();
        int got = arts.Count(a => meta.HasCodex(a.id));
        int step = meta.CodexCount / SteamMeta.CODEX_STEP;
        int next = SteamMeta.CODEX_STEP - meta.CodexCount % SteamMeta.CODEX_STEP;
        var head = SteamUi.Box(content, "Head", 0, 10, 1920, 60);
        SteamUi.Text(head, T("codex.head", got, arts.Count, step, next), 32);
        int cols = 22; float s = 78, gap = 6;
        float x0 = (1920 - (cols * s + (cols - 1) * gap)) / 2f;
        for (int i = 0; i < arts.Count; i++)
        {
            var a = arts[i];
            var icon = SteamUi.Icon(content, SteamUi.ArtifactSprite(a.id), x0 + (i % cols) * (s + gap), 80 + (i / cols) * (s + gap), s);
            if (!meta.HasCodex(a.id)) icon.color = new Color(0, 0, 0, 0.55f);
        }
    }

    // ---------- 확인용(에디터 자동 플레이 · 스크린샷) ----------
    public bool IsReady => root != null;
    public bool IsShown => root != null && root.gameObject.activeInHierarchy;
    public void SelectRunForTest(int runNo) { ShowDeck(runNo); }
}
