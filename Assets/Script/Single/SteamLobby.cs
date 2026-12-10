using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UniRx;

// 스팀판 로비(docs/steam/PLAN.md 2-10). 스팀 모드에서 모바일 로비 위를 덮는 1920×1080 메타 화면.
// 지역 지도(5지역 9판) → 판 선택 → 덱 편성(칸 3 · 4 · 5, 잠긴 유닛 숨김) → 입장. 연구소(기존 연구소 화면 복제), 유닛 목록(해금 · 숙련), 유물 도감, 훈장 잔액.
// 입장은 모바일 로비의 빠른 입장 버튼(QuickWorldButton → DisplayStageInformation.OnPlayStage)을 그대로 거친다.
public class SteamLobby : MonoBehaviour
{
    public const string LOBBY_SCENE = "LobbyScene_Lobby_back_back";
    private const string STAGE_SCENE = "StageTest";

    public static SteamLobby Instance { get; private set; }

    private RectTransform root, content;
    private TextMeshProUGUI medalText, gradeText;
    private int deckRun;
    private readonly List<int> deckPick = new List<int>();
    public string CurrentPanel { get; private set; } = "";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Hook()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (!SteamMode.Enabled || scene.name != LOBBY_SCENE || Instance != null) return;
        var canvas = SteamUi.Canvas("SteamLobby", 200);
        SceneManager.MoveGameObjectToScene(canvas.gameObject, scene);
        canvas.gameObject.AddComponent<SteamLobby>();
    }

    private void Awake() => Instance = this;
    private void OnDestroy() { if (Instance == this) Instance = null; }

    private IEnumerator Start()
    {
        yield return null; // 로비 DB · 글꼴이 준비된 다음
        root = SteamUi.Fill(transform, "Root");
        SteamUi.Image(root, SteamUi.Dim);
        BuildTopBar();
        content = SteamUi.Rect(root, "Content", Vector2.zero, Vector2.one, new Vector2(0, 0), new Vector2(0, -110));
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
        var bar = SteamUi.Box(root, "TopBar", 0, 0, 1920, 110);
        SteamUi.Image(bar, SteamUi.Panel);
        var title = SteamUi.Box(bar, "Title", 40, 15, 420, 80);
        SteamUi.Text(title, "네모 원정대", 52, TextAlignmentOptions.Left);
        var medal = SteamUi.Box(bar, "Medals", 470, 15, 380, 80);
        medalText = SteamUi.Text(medal, "", 38, TextAlignmentOptions.Left, new Color(1f, 0.88f, 0.45f));
        var grade = SteamUi.Box(bar, "Grade", 850, 15, 330, 80);
        gradeText = SteamUi.Text(grade, "", 30, TextAlignmentOptions.Left, new Color(0.75f, 0.85f, 1f));
        SteamUi.Button(bar, "지도", 1190, 18, 160, 74, ShowMap);
        SteamUi.Button(bar, "연구소", 1360, 18, 170, 74, ShowLab);
        SteamUi.Button(bar, "유닛", 1540, 18, 160, 74, ShowUnits);
        SteamUi.Button(bar, "유물 도감", 1710, 18, 190, 74, ShowCodex, size: 30);
    }

    private void RefreshTop()
    {
        medalText.text = $"원정 훈장 {DatabaseCenter.Get<SteamMetaDB>().Medals}";
        // 9판 클리어 뒤: 지역 자유 선택 + 원정 등급 자리(등급 기능은 다음 묶음)
        bool allClear = DatabaseCenter.Get<SteamCampaignDB>().IsCleared(SteamCampaign.Runs.Length);
        gradeText.text = allClear ? "원정 등급: 준비 중" : "";
    }

    private void Open(string name)
    {
        CurrentPanel = name;
        SteamUi.Clear(content);
        RefreshTop();
    }

    // ---------- 지역 지도 ----------
    public void ShowMap()
    {
        Open("map");
        var db = DatabaseCenter.Get<SteamCampaignDB>();
        bool free = db.IsCleared(SteamCampaign.Runs.Length);
        var regions = SteamCampaign.Runs.GroupBy(r => r.region).ToArray();
        float w = 352, gap = 18, x0 = (1920 - (regions.Length * w + (regions.Length - 1) * gap)) / 2f;
        var head = SteamUi.Box(content, "Head", 0, 20, 1920, 60);
        SteamUi.Text(head, free ? "원정 완료 — 모든 판을 자유롭게 고를 수 있습니다" : "지역 지도 — 판을 고르세요", 34);
        for (int i = 0; i < regions.Length; i++)
        {
            var g = regions[i];
            var col = SteamUi.Box(content, "Region " + g.Key, x0 + i * (w + gap), 100, w, 840);
            SteamUi.Image(col, SteamUi.Panel);
            var bgBox = SteamUi.Box(col, "Bg", 8, 8, w - 16, 300);
            var bg = bgBox.gameObject.AddComponent<Image>();
            bg.sprite = AddressableLoader.Load<Sprite>("StageBackground/" + g.First().themeKey);
            bg.preserveAspect = false;
            bg.raycastTarget = false;
            var name = SteamUi.Box(col, "Name", 0, 250, w, 60);
            SteamUi.Image(name, new Color(0, 0, 0, 0.55f));
            SteamUi.Text(name, g.Key, 40);
            float y = 330;
            foreach (var run in g)
            {
                bool open = free || db.IsOpen(run.no);
                bool cleared = db.IsCleared(run.no);
                string label = $"{run.no}판  ·  웨이브 {run.waves}\n" + (cleared ? "클리어" : open ? $"덱 {run.deckSlots}명" : "잠김");
                int no = run.no;
                var b = SteamUi.Button(col, label, 24, y, w - 48, 150, () => ShowDeck(no), green: cleared, size: 32);
                if (!open) { b.interactable = false; b.GetComponent<Image>().color = SteamUi.Locked; }
                y += 170;
            }
        }
    }

    // ---------- 덱 편성 ----------
    public void ShowDeck(int runNo)
    {
        Open("deck");
        deckRun = runNo;
        var run = SteamCampaign.Get(runNo);
        var unlocked = SteamCampaign.UnlockedUnits(DatabaseCenter.Get<SteamCampaignDB>());
        deckPick.Clear();
        var deckDb = DatabaseCenter.Get<UserDeckDB>();
        foreach (int id in deckDb.GetDeckData(deckDb.GetCurrentStageDeckType()).nemoPosition.Keys)
            if (id != 0 && unlocked.Contains(id) && deckPick.Count < run.deckSlots) deckPick.Add(id);
        foreach (int id in unlocked) if (deckPick.Count < run.deckSlots && !deckPick.Contains(id)) deckPick.Add(id);
        DrawDeck(run, unlocked);
    }

    private void DrawDeck(SteamCampaign.Run run, List<int> unlocked)
    {
        SteamUi.Clear(content);
        var head = SteamUi.Box(content, "Head", 0, 20, 1920, 70);
        SteamUi.Text(head, $"{run.no}판 · {run.region} — 덱 편성 {deckPick.Count} / {run.deckSlots}명", 40);
        int cols = 8; float cw = 210, ch = 260, gap = 14;
        float x0 = (1920 - (cols * cw + (cols - 1) * gap)) / 2f;
        for (int i = 0; i < unlocked.Count; i++)
        {
            int id = unlocked[i];
            bool on = deckPick.Contains(id);
            var cell = UnitCell(content, id, x0 + (i % cols) * (cw + gap), 110 + (i / cols) * (ch + gap), cw, ch, on);
            var b = cell.gameObject.AddComponent<Button>();
            b.targetGraphic = cell.GetComponent<Image>();
            b.onClick.AddListener(() =>
            {
                if (deckPick.Contains(id)) deckPick.Remove(id);
                else if (deckPick.Count < run.deckSlots) deckPick.Add(id);
                DrawDeck(run, unlocked);
            });
        }
        SteamUi.Button(content, "뒤로", 560, 830, 360, 110, ShowMap);
        var enter = SteamUi.Button(content, "입장", 1000, 830, 360, 110, Enter, green: true, size: 44);
        enter.interactable = deckPick.Count > 0;
    }

    private RectTransform UnitCell(Transform parent, int id, float x, float y, float w, float h, bool selected, bool locked = false, string lockText = null)
    {
        var cell = SteamUi.Box(parent, "Unit " + id, x, y, w, h);
        SteamUi.Image(cell, locked ? SteamUi.Locked : Color.white, locked ? null : (selected ? SteamUi.Green : SteamUi.Blue));
        var info = DatabaseCenter.Get<NemoInfoDatabase>().GetNemoInfo(id);
        var icon = SteamUi.Icon(cell, locked ? null : AddressableLoader.GetSprite(info.image), (w - 130) / 2, 14, 130);
        var nm = SteamUi.Box(cell, "Name", 4, 148, w - 8, 44); SteamUi.Text(nm, locked ? "???" : info.name, 30);
        int runs = DatabaseCenter.Get<SteamMetaDB>().GetUnitRuns(id);
        int m = SteamMeta.Mastery(id);
        string sub = locked ? lockText : m >= 3 ? $"숙련 3 (최대)" : $"숙련 {m} · {runs}/{SteamMeta.MASTERY_RUNS[m]}판";
        var st = SteamUi.Box(cell, "Mastery", 4, 196, w - 8, 56); SteamUi.Text(st, sub, 24, color: new Color(1f, 0.95f, 0.75f));
        return cell;
    }

    public void AutoPickDeck()
    {
        var run = SteamCampaign.Get(deckRun);
        if (run == null) return;
        var unlocked = SteamCampaign.UnlockedUnits(DatabaseCenter.Get<SteamCampaignDB>());
        foreach (int id in unlocked) if (deckPick.Count < run.deckSlots && !deckPick.Contains(id)) deckPick.Add(id);
    }

    public void Enter()
    {
        var run = SteamCampaign.Get(deckRun);
        if (run == null || deckPick.Count == 0) return;
        var deckDb = DatabaseCenter.Get<UserDeckDB>();
        deckDb.ApplyDeck(deckDb.GetCurrentStageDeckType(), new List<int>(deckPick));
        SteamDevRun.Selected = SteamCampaign.FileName(run.no);
        var quick = FindFirstObjectByType<QuickWorldButton>(FindObjectsInactive.Include);
        if (quick == null) { Debug.LogError("[SteamLobby] 빠른 입장 버튼이 없습니다."); return; }
        root.gameObject.SetActive(false);
        quick.SetStage(run.enterWorld, 1);
        quick.OnClick();
        var info = FindFirstObjectByType<DisplayStageInformation>();
        if (info == null) { Debug.LogError("[SteamLobby] 스테이지 정보 창이 안 열렸습니다."); root.gameObject.SetActive(true); return; }
        info.OnPlayStage();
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
        SteamUi.Text(head, $"연구소 — 원정 훈장으로 노드를 올립니다 (노드 {ids.Count(i => labDb.GetLabTreeLevel(i) > 0)} / {ids.Length})", 34);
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
            SteamUi.Text(SteamUi.Box(cell, "Name", 16, 10, cw - 32, 50), node.name, 34, TextAlignmentOptions.Left);
            SteamUi.Text(SteamUi.Box(cell, "Level", 16, 10, cw - 32, 50), max ? "MAX" : $"{lv} / {node.labTreeMaxLevel}", 30, TextAlignmentOptions.Right, new Color(1f, 0.88f, 0.45f));
            string now = lv > 0 ? text.GetOutGameValueText(node.outGameValueType, node.GetLabTreeLevelData(lv).labTreeStatValue) : "미해금";
            string next = max ? "" : " → " + text.GetOutGameValueText(node.outGameValueType, node.GetLabTreeLevelData(lv + 1).labTreeStatValue);
            SteamUi.Text(SteamUi.Box(cell, "Effect", 16, 66, cw - 32, 80), now + next, 28, TextAlignmentOptions.TopLeft);
            if (missing.Length > 0)
                SteamUi.Text(SteamUi.Box(cell, "Need", 16, 186, cw - 32, 64), "필요: " + string.Join(", ", missing), 26, TextAlignmentOptions.Left, new Color(0.9f, 0.9f, 0.9f));
            else if (!max)
            {
                var b = SteamUi.Button(cell, $"올리기  훈장 {cost}", 16, 176, cw - 32, 76, () =>
                {
                    if (!meta.SpendMedals(cost)) return;
                    labDb.AddLabTreeLevel(id); // 스팀 모드: SteamMeta.labLevels에 저장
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
        var all = SteamCampaign.StartUnits.Concat(SteamCampaign.Runs.SelectMany(r => r.unlockUnits)).Distinct().ToList();
        var unlockAt = new Dictionary<int, int>();
        foreach (var r in SteamCampaign.Runs) foreach (int id in r.unlockUnits) if (!unlockAt.ContainsKey(id)) unlockAt[id] = r.no;
        var head = SteamUi.Box(content, "Head", 0, 10, 1920, 60);
        int have = all.Count(SteamCampaign.IsUnlocked);
        SteamUi.Text(head, $"유닛 {have} / {all.Count} — 덱에 넣고 끝낸 판 2판이면 숙련 2, 5판이면 숙련 3", 32);
        int cols = 12; float cw = 148, ch = 196, gap = 8;
        float x0 = (1920 - (cols * cw + (cols - 1) * gap)) / 2f;
        for (int i = 0; i < all.Count; i++)
        {
            int id = all[i];
            bool locked = !SteamCampaign.IsUnlocked(id);
            var cell = UnitCellSmall(content, id, x0 + (i % cols) * (cw + gap), 80 + (i / cols) * (ch + gap), cw, ch, locked,
                locked ? $"{unlockAt[id]}판 클리어" : null);
        }
    }

    private RectTransform UnitCellSmall(Transform parent, int id, float x, float y, float w, float h, bool locked, string lockText)
    {
        var cell = SteamUi.Box(parent, "Unit " + id, x, y, w, h);
        SteamUi.Image(cell, locked ? SteamUi.Locked : Color.white, locked ? null : SteamUi.Blue);
        var info = DatabaseCenter.Get<NemoInfoDatabase>().GetNemoInfo(id);
        SteamUi.Icon(cell, locked ? null : AddressableLoader.GetSprite(info.image), (w - 90) / 2, 10, 90);
        SteamUi.Text(SteamUi.Box(cell, "Name", 2, 102, w - 4, 40), locked ? "???" : info.name, 24);
        int m = SteamMeta.Mastery(id), runs = DatabaseCenter.Get<SteamMetaDB>().GetUnitRuns(id);
        string sub = locked ? lockText : m >= 3 ? "숙련 3" : $"숙련 {m} ({runs}/{SteamMeta.MASTERY_RUNS[m]})";
        SteamUi.Text(SteamUi.Box(cell, "Sub", 2, 144, w - 4, 46), sub, 20, color: new Color(1f, 0.95f, 0.75f));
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
        SteamUi.Text(head, $"유물 도감 {got} / {arts.Count} — 10종마다 원정 훈장 10 · 공 · 체 +1% (지금 +{step}%, 다음까지 {next}종)", 32);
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
    public void SelectRunForTest(int runNo) { ShowDeck(runNo); }
}
