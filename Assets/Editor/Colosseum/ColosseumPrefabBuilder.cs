using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 차원 콜로세움 하위 판넬 프리팹을 기존 이벤트 프리팹에서 복사해 만들고, 허브(Popup Colosseum_Main)에 연결한다.
/// 이미 있는 프리팹은 다시 복사하지 않고(GUID 유지) 꾸미기·연결만 다시 적용한다. 여러 번 실행해도 결과가 같다.
/// 그림은 기존 리소스만 쓴다: 판넬 틀 panel_aw_square, 안쪽 판 panel_colosseum_in(9-slice), 이름판·띠는 보라 틴트, 마스코트는 흰/검은 네모.
/// </summary>
public static class ColosseumPrefabBuilder
{
    private const string Dir = "Assets/Prefab/UI/Event/Colosseum/";
    private const string HubPath = Dir + "Popup Colosseum_Main.prefab";
    private const string ChallengePath = Dir + "Popup Colosseum_Challenge.prefab";
    private const string RankingPath = Dir + "Popup Colosseum_Ranking.prefab";
    private const string QuestPath = Dir + "Popup Colosseum_Quest.prefab";
    private const string ShopPath = Dir + "Popup Colosseum_Shop.prefab";
    private const string PassPath = Dir + "Popup Colosseum_Pass.prefab";

    private static readonly Color Purple = new Color(0.66f, 0.56f, 1f);
    private static readonly Color PurpleDark = new Color(0.55f, 0.45f, 0.95f);

    private static StringBuilder log;

    [MenuItem("Tools/Colosseum/판넬 프리팹 만들기")]
    public static void BuildAll()
    {
        log = new StringBuilder();
        Copy("Assets/Prefab/UI/Event/ArtifactCollect/NemolansStage/Popup EventRanking.prefab", RankingPath);
        Copy("Assets/Prefab/UI/Event/ArtifactCollect/NemolansStage/Popup Noble Stage.prefab", ChallengePath);
        Copy("Assets/Prefab/UI/Event/ArtifactCollect/HarAYearQuest/Popup Bingo Quest NemoLand.prefab", QuestPath);
        Copy("Assets/Prefab/UI/Event/ArtifactCollect/SpringCoinShop/Popup Noble Coin.prefab", ShopPath);
        Copy("Assets/Prefab/UI/NewPass/Group_Pass_ArtifactCollect.prefab", PassPath);

        Edit(RankingPath, BuildRanking);
        Edit(ChallengePath, BuildChallenge);
        Edit(QuestPath, BuildQuest);
        Edit(ShopPath, BuildShop);
        Edit(PassPath, BuildPass);
        Edit(HubPath, BuildHub);
        AssetDatabase.SaveAssets();
        Debug.Log("[Colosseum] 판넬 프리팹 만들기 완료\n" + log);
    }

    public static string LastLog => log != null ? log.ToString() : "";

    /// <summary>
    /// 콜로세움 코인을 어나더 월드 '차원의 코인'(124)으로 바꾼 뒤 아이콘 주소 정리: Item/124를 원래 차원의 코인 그림(겨울 이벤트 때 눈꽃 그림으로 바뀌어 있었음)으로,
    /// 쓰지 않게 된 Item/167(콜로세움 코인) 주소는 지운다.
    /// </summary>
    [MenuItem("Tools/Colosseum/코인 아이콘 주소 정리 (차원의 코인)")]
    public static void UseDimensionCoinIcon()
    {
        var settings = UnityEditor.AddressableAssets.AddressableAssetSettingsDefaultObject.Settings;
        var group = settings.FindGroup("Default Local Group");
        string coinGuid = AssetDatabase.AssetPathToGUID("Assets/Sprite/Interface/event_aw/icon_dcoin.png");
        foreach (var e in new List<UnityEditor.AddressableAssets.Settings.AddressableAssetEntry>(group.entries))
        {
            if (e.address == "Item/124" && e.guid != coinGuid) settings.RemoveAssetEntry(e.guid);
            if (e.address == "Item/167") settings.RemoveAssetEntry(e.guid);
        }
        settings.CreateOrMoveEntry(coinGuid, group, false, false).address = "Item/124";
        settings.SetDirty(UnityEditor.AddressableAssets.Settings.AddressableAssetSettings.ModificationEvent.EntryModified, null, true, true);
        AssetDatabase.SaveAssets();
        Debug.Log("[Colosseum] Item/124 = icon_dcoin.png, Item/167 주소 삭제");
    }

    private static void Copy(string src, string dst)
    {
        if (AssetDatabase.LoadAssetAtPath<GameObject>(dst) != null) return;
        if (!AssetDatabase.CopyAsset(src, dst)) log.AppendLine("복사 실패 " + dst);
    }

    private static void Edit(string path, System.Action<GameObject> build)
    {
        var root = PrefabUtility.LoadPrefabContents(path);
        try
        {
            build(root);
            CheckCalls(root);
            PrefabUtility.SaveAsPrefabAsset(root, path);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    // ---------- 공통 ----------

    private static Sprite Sprite(string name)
    {
        foreach (var guid in AssetDatabase.FindAssets(name + " t:Sprite"))
        {
            string p = AssetDatabase.GUIDToAssetPath(guid);
            if (System.IO.Path.GetFileNameWithoutExtension(p) == name) return AssetDatabase.LoadAssetAtPath<Sprite>(p);
        }
        log.AppendLine("스프라이트 없음 " + name);
        return null;
    }

    private static Transform Find(GameObject root, string path)
    {
        var t = root.transform.Find(path);
        if (t == null) log.AppendLine(root.name + ": 노드 없음 " + path);
        return t;
    }

    private static void SetText(GameObject root, string path, string text)
    {
        var t = Find(root, path);
        if (t != null) t.GetComponent<TMP_Text>().text = text;
    }

    private static void SetActive(GameObject root, string path, bool active)
    {
        var t = root.transform.Find(path);
        if (t != null) t.gameObject.SetActive(active);
    }

    /// <summary>노블·네모랜드 그림을 콜로세움 색으로 바꾸고 제목을 넣는다.</summary>
    private static void Reskin(GameObject root, string title)
    {
        Sprite frame = Sprite("panel_aw_square");
        Sprite inner = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprite/Interface/event_colosseum/panel_colosseum_in.png");
        Sprite white = Sprite("quiz_namo_white");
        Sprite black = Sprite("quiz_namo_black");
        foreach (var img in root.GetComponentsInChildren<Image>(true))
        {
            if (img.sprite == null) continue;
            switch (img.sprite.name)
            {
                case "noble_panel":
                case "land_panel":
                    img.sprite = frame; img.type = Image.Type.Simple; img.preserveAspect = false; break;
                case "noble_panel_in":
                    img.sprite = inner; img.type = Image.Type.Sliced; img.preserveAspect = false; break;
                case "noble_panel_name":
                case "land_plate":
                    img.color = Purple; break;
                case "noble_panel_red":
                    img.color = PurpleDark; break;
                case "noble_noble":
                    img.sprite = white; img.preserveAspect = true; break;
                case "noble_racoon":
                    img.sprite = black; img.preserveAspect = true; break;
            }
        }
        foreach (var t in root.GetComponentsInChildren<Transform>(true))
        {
            if (t.name == "Group_Particle_Spring") t.gameObject.SetActive(false);
            if (t.name == "Image_TitleBanner")
            {
                var text = t.Find("Text (TMP)");
                if (text != null) text.GetComponent<TMP_Text>().text = title;
            }
        }
    }

    private static void ClearCalls(Button button)
    {
        while (button.onClick.GetPersistentEventCount() > 0) UnityEventTools.RemovePersistentListener(button.onClick, 0);
    }

    private static void Wire(Transform t, UnityEngine.Events.UnityAction action)
    {
        if (t == null) return;
        var button = t.GetComponent<Button>();
        if (button == null) { log.AppendLine("버튼 없음 " + t.name); return; }
        ClearCalls(button);
        UnityEventTools.AddPersistentListener(button.onClick, action);
    }

    private static void SetField(Object target, string field, Object value)
    {
        var so = new SerializedObject(target);
        var prop = so.FindProperty(field);
        if (prop == null) { log.AppendLine(target.GetType().Name + ": 필드 없음 " + field); return; }
        prop.objectReferenceValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void SetInt(Object target, string field, int value)
    {
        var so = new SerializedObject(target);
        var prop = so.FindProperty(field);
        if (prop == null) { log.AppendLine(target.GetType().Name + ": 필드 없음 " + field); return; }
        prop.intValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void SetArray(Object target, string field, IList<Object> values)
    {
        var so = new SerializedObject(target);
        var prop = so.FindProperty(field);
        if (prop == null) { log.AppendLine(target.GetType().Name + ": 필드 없음 " + field); return; }
        prop.arraySize = values.Count;
        for (int i = 0; i < values.Count; i++) prop.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static T Ensure<T>(GameObject go) where T : Component
    {
        var c = go.GetComponent<T>();
        return c != null ? c : go.AddComponent<T>();
    }

    private static void CheckCalls(GameObject root)
    {
        foreach (var b in root.GetComponentsInChildren<Button>(true))
            for (int i = 0; i < b.onClick.GetPersistentEventCount(); i++)
                if (b.onClick.GetPersistentTarget(i) == null) log.AppendLine(root.name + ": 빈 버튼 호출 " + b.name + "." + b.onClick.GetPersistentMethodName(i));
        foreach (var t in root.GetComponentsInChildren<Transform>(true))
            if (GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject) > 0) log.AppendLine(root.name + ": 누락 스크립트 " + t.name);
    }

    // ---------- 명예의 전당 ----------

    private static void BuildRanking(GameObject root)
    {
        root.name = "Popup Colosseum_Ranking";
        Reskin(root, "명예의 전당");
        var popup = Ensure<ColosseumRankPopup>(root);
        SetField(popup, "rankPopup", root.GetComponent<EventRankPopup>());
        SetField(popup, "rewardPopup", root.GetComponent<SMEventRankRewardPopup>());
        var reward = Find(root, "Panel Bound/Panel/Content Panel/Group_RankReward/Text");
        if (reward != null) SetField(popup, "infoText", reward.GetComponent<TextMeshProUGUI>());

        // 이번 주 / 최종 전환 버튼: 아래쪽 탭 버튼(Button_Tag)을 복제해 제목 아래에 둔다.
        var content = Find(root, "Panel Bound/Panel/Content Panel");
        var tagSource = Find(root, "Panel Bound/Panel/Content Panel/Group_button/Button_Tag");
        var group = content.Find("Group_WeekFinal");
        if (group == null)
        {
            group = new GameObject("Group_WeekFinal", typeof(RectTransform)).transform;
            group.SetParent(content, false);
            var gr = (RectTransform)group;
            gr.anchorMin = gr.anchorMax = new Vector2(0.5f, 1f);
            gr.pivot = new Vector2(0.5f, 1f);
            gr.sizeDelta = new Vector2(600, 100);
            var weekly = Object.Instantiate(tagSource.gameObject, group); weekly.name = "Button_Weekly";
            var final = Object.Instantiate(tagSource.gameObject, group); final.name = "Button_Final";
        }
        // 닫기 버튼과 같은 줄, 양옆에 둔다(목록 틀은 탭마다 높이가 달라 위쪽에 두면 겹친다).
        var groupRect = (RectTransform)group;
        var close = Find(root, "Panel Bound/Button_Close");
        float closeY = content.InverseTransformPoint(close.position).y;
        groupRect.pivot = new Vector2(0.5f, 0.5f);
        groupRect.anchorMin = groupRect.anchorMax = new Vector2(0.5f, 0.5f);
        groupRect.anchoredPosition = new Vector2(0, closeY);
        groupRect.localScale = Vector3.one * 0.75f;
        var weeklyT = group.Find("Button_Weekly");
        var finalT = group.Find("Button_Final");
        foreach (var (t, x, label) in new[] { (weeklyT, -340f, "이번 주"), (finalT, 340f, "최종") })
        {
            var r = (RectTransform)t;
            r.anchorMin = r.anchorMax = new Vector2(0.5f, 0.5f);
            r.anchoredPosition = new Vector2(x, 0f);
            ClearCalls(t.GetComponent<Button>());
            foreach (var text in t.GetComponentsInChildren<TMP_Text>(true)) text.text = label;
        }
        SetField(popup, "weeklyButton", weeklyT.GetComponent<Button>());
        SetField(popup, "finalButton", finalT.GetComponent<Button>());

        // 리더보드 UUID가 없을 때 안내 문구(보상 안내 글자를 복제).
        // 랭킹 탭(Group_Rank) 안에 둬야 보상 탭에서 겹치지 않는다.
        var rankTab = Find(root, "Panel Bound/Panel/Content Panel/Group_Rank");
        var empty = content.Find("Text_Empty") ?? rankTab.Find("Text_Empty");
        if (empty == null && reward != null)
        {
            empty = Object.Instantiate(reward.gameObject, rankTab).transform;
            empty.name = "Text_Empty";
        }
        if (empty != null && empty.parent != rankTab) empty.SetParent(rankTab, false);
        if (empty != null)
        {
            var er = (RectTransform)empty;
            er.anchorMin = er.anchorMax = new Vector2(0.5f, 0.5f);
            er.pivot = new Vector2(0.5f, 0.5f);
            er.sizeDelta = new Vector2(800f, 200f);
            er.anchoredPosition = Vector2.zero;
            empty.GetComponent<TMP_Text>().text = "랭킹 준비 중입니다.";
            empty.GetComponent<TMP_Text>().alignment = TextAlignmentOptions.Center;
            empty.gameObject.SetActive(false);
            SetField(popup, "emptyText", empty.GetComponent<TextMeshProUGUI>());
        }
        var myRank = new SerializedObject(root.GetComponent<EventRankPopup>()).FindProperty("myRankUI").objectReferenceValue as Component;
        if (myRank != null) SetField(popup, "myRankObject", myRank.gameObject);
        var so = new SerializedObject(root.GetComponent<SMEventRankRewardPopup>());
        var boxes = so.FindProperty("rewardBoxes");
        int[] weeklyBoxes = { 168, 169, 170, 171, 172, 173, 174, 175, 176 };
        boxes.arraySize = weeklyBoxes.Length;
        for (int i = 0; i < weeklyBoxes.Length; i++) boxes.GetArrayElementAtIndex(i).intValue = weeklyBoxes[i];
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    // ---------- 도전 ----------

    private static void BuildChallenge(GameObject root)
    {
        root.name = "Popup Colosseum_Challenge";
        Reskin(root, "콜로세움 도전");
        var info = root.GetComponent<EventStageInformation>();
        if (info != null) Object.DestroyImmediate(info);
        var popup = Ensure<ColosseumChallengePopup>(root);
        SetField(popup, "rewardGroup", Find(root, "Popup_Bound/Group_ScroeReward").GetComponent<EventStageRewardGroup>());
        var start = Find(root, "Popup_Bound/Image_Index/Button_Start");
        var rank = Find(root, "Popup_Bound/Button_Rank");
        ClearCalls(start.GetComponent<Button>());
        ClearCalls(rank.GetComponent<Button>());
        SetField(popup, "startButton", start.GetComponent<Button>());
        SetField(popup, "rankButton", rank.GetComponent<Button>());
        SetField(popup, "rankPopupPrefab", AssetDatabase.LoadAssetAtPath<GameObject>(RankingPath));
        SetField(popup, "scoreText", Find(root, "Popup_Bound/Image_Info/Text_Scroe").GetComponent<TextMeshProUGUI>());
        SetField(popup, "rankText", Find(root, "Popup_Bound/Image_Info/Text_Rank").GetComponent<TextMeshProUGUI>());
        // 현재 편성 칸의 자동 장착 버튼은 원래 EventStageInformation을 불렀다(지운 뒤 비어 있음).
        foreach (var b in root.GetComponentsInChildren<Button>(true))
            for (int i = 0; i < b.onClick.GetPersistentEventCount(); i++)
                if (b.onClick.GetPersistentTarget(i) == null && b.onClick.GetPersistentMethodName(i) == "OnClickAutoEquipment")
                {
                    ClearCalls(b);
                    UnityEventTools.AddPersistentListener(b.onClick, popup.OnClickAutoEquipment);
                    break;
                }
        SetText(root, "Popup_Bound/Text_Descroip", "2분 동안 보스를 최대한 많이 쓰러뜨리세요!\n15마리를 모두 쓰러뜨리면 더 강해진 보스들이 다시 나옵니다.");
        SetText(root, "Popup_Bound/Image_Index/Button_Start/Text_Try", "도전");
        SetText(root, "Popup_Bound/Button_Rank/Text (TMP)", "명예의 전당");
        SetActive(root, "Popup_Bound/Group_EventCurrency", false);
    }

    // ---------- 도전 미션 ----------

    private static void BuildQuest(GameObject root)
    {
        root.name = "Popup Colosseum_Quest";
        Reskin(root, "차원 콜로세움");
        SetText(root, "Popup_Bound/Image_TitleBanner/Text (TMP) (1)", "도전 미션");
        var quest = root.GetComponent<SMEventQuestPopup>();
        // 일일 보너스(일일 5개 달성)는 콜로세움에 없다. 필드를 비우면 팝업이 보너스 칸을 쓰지 않는다.
        SetField(quest, "dailyProgressGauge", null);
        SetField(quest, "dailyRewardButton", null);
        SetField(quest, "dailyRewardButtonText", null);
        SetField(quest, "haloEffect", null);
        SetArray(quest, "dailyRewardItemIcon", new Object[0]);
        SetActive(root, "Popup_Bound/Image_DailyReward", false);
        foreach (var rd in root.GetComponentsInChildren<RedDot>(true))
        {
            var so = new SerializedObject(rd);
            string path = so.FindProperty("path").stringValue;
            so.FindProperty("path").stringValue = path.Contains("Daily") || rd.transform.parent.name == "Button_Tag" ? "Colosseum/Quest/Daily" : "Colosseum/Quest/Mission";
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }

    // ---------- 상점 ----------

    private static void BuildShop(GameObject root)
    {
        root.name = "Popup Colosseum_Shop";
        Reskin(root, "콜로세움 상점");
        var shopSo = new SerializedObject(root.GetComponent<EventCoinShopPopup_V2>());
        var pages = shopSo.FindProperty("coinShopPages");
        pages.arraySize = 1;
        pages.GetArrayElementAtIndex(0).FindPropertyRelative("coinShopGroupId").intValue = ColosseumEventSystem.COIN_SHOP_GROUP_ID;
        pages.GetArrayElementAtIndex(0).FindPropertyRelative("pageName").stringValue = "콜로세움";
        shopSo.ApplyModifiedPropertiesWithoutUndo();
        var coin = Find(root, "Popup_Bound/Group_AWcurrency/DiaUI");
        if (coin != null)
        {
            SetInt(coin.GetComponent<ItemCountText>(), "targetItemID", ColosseumEventSystem.COIN_ID);
            var icon = coin.Find("Image");
            if (icon != null) icon.GetComponent<Image>().sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprite/Interface/event_colosseum/item/icon_colosseum_coin.png");
        }
    }

    // ---------- 패스 ----------

    private static void BuildPass(GameObject root)
    {
        root.name = "Popup Colosseum_Pass";
        Reskin(root, "콜로세움 패스");
        // 노블 패스 포인트 표시 칸은 콜로세움에 해당이 없다(레벨 = 플레이한 날 수).
        SetActive(root, "Popup_Bound/Item_count_ui", false);
    }

    // ---------- 허브 ----------

    private static void BuildHub(GameObject root)
    {
        var popup = root.GetComponent<ColosseumMainPopup>();
        string gi = "Popup_Bound/Group_Info/";
        string ge = gi + "Group_EventElement/";
        SetField(popup, "challengePopupPrefab", AssetDatabase.LoadAssetAtPath<GameObject>(ChallengePath));
        SetField(popup, "rankPopupPrefab", AssetDatabase.LoadAssetAtPath<GameObject>(RankingPath));
        SetField(popup, "questPopupPrefab", AssetDatabase.LoadAssetAtPath<GameObject>(QuestPath).GetComponent<SMEventQuestPopup>());
        SetField(popup, "shopPopupPrefab", AssetDatabase.LoadAssetAtPath<GameObject>(ShopPath));
        SetField(popup, "passPopupPrefab", AssetDatabase.LoadAssetAtPath<GameObject>(PassPath).GetComponent<PassPopup_Ruby>());

        Wire(Find(root, ge + "Button_Challenge"), popup.OnChallenge);
        Wire(Find(root, ge + "Button_Shop"), popup.OnShop);
        Wire(Find(root, ge + "Button_Ranking"), popup.OnRanking);
        Wire(Find(root, ge + "Button_Mission"), popup.OnMission);
        Wire(Find(root, gi + "Group_Pass"), popup.OnPass);
        Wire(Find(root, gi + "Image_Attendance/Button_Claim"), popup.OnClaimAttendance);

        // 출석
        SetArray(popup, "attendanceRewardIcons", new Object[]
        {
            Find(root, gi + "Image_Attendance/Item Panel").GetComponent<ItemIconUI>(),
            Find(root, gi + "Image_Attendance/Item Panel (1)").GetComponent<ItemIconUI>(),
        });
        SetField(popup, "attendanceButton", Find(root, gi + "Image_Attendance/Button_Claim").GetComponent<Button>());
        SetField(popup, "attendanceButtonText", Find(root, gi + "Image_Attendance/Button_Claim/Text (TMP)").GetComponent<TextMeshProUGUI>());
        // 출석 빨간 점
        var claimDot = Find(root, gi + "Image_Attendance/Button_Claim").Find("RedDot");
        if (claimDot == null)
        {
            var src = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefab/UI/Event/ArtifactCollect/Popup ArtifactCollect_Main.prefab")
                .transform.Find(gi + "Image_Attendance/Button_Claim/RedDot");
            if (src != null) { claimDot = Object.Instantiate(src.gameObject, Find(root, gi + "Image_Attendance/Button_Claim")).transform; claimDot.name = "RedDot"; }
        }
        if (claimDot != null)
        {
            var so = new SerializedObject(claimDot.GetComponent<RedDot>());
            so.FindProperty("path").stringValue = ColosseumEventSystem.ATTENDANCE_RED_DOT;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // 패스 진행도: Group_Pass 아래 [진행 바 Image(GameObject=SlicedFilledImage, Text)], [레벨 Image(Text)]
        var pass = Find(root, gi + "Group_Pass");
        Transform bar = null, level = null;
        foreach (Transform c in pass)
        {
            var img = c.GetComponent<Image>();
            if (img == null || img.sprite == null) continue;
            if (img.sprite.name == "event_progressbar_base") bar = c;
            if (img.sprite.name == "panel_pause_inside") level = c;
        }
        if (bar != null)
        {
            SetField(popup, "passProgressBar", bar.GetComponentInChildren<SlicedFilledImage>(true));
            SetField(popup, "passProgressText", bar.GetComponentInChildren<TextMeshProUGUI>(true));
        }
        if (level != null) SetField(popup, "passLevelText", level.GetComponentInChildren<TextMeshProUGUI>(true));

        // 재화 칸: 콜로세움 코인
        var countUi = Find(root, gi + "Item_count_ui");
        var count = Ensure<ItemCountText>(countUi.gameObject);
        SetField(count, "itemCountText", countUi.Find("Text (TMP)").GetComponent<TextMeshProUGUI>());
        SetInt(count, "targetItemID", ColosseumEventSystem.COIN_ID);
        SetField(count, "itemIconUI", countUi.Find("Item Panel").GetComponent<ItemIconUI>());
    }
}
