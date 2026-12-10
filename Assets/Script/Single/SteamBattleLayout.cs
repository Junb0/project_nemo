using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 스팀판 가로 전장의 전투 UI 배치(docs/steam/PLAN.md 2-4). 씬 · 프리팹은 그대로 두고 시작할 때 위치만 옮긴다.
/// 전투 캔버스(StageCanvas)는 높이 1920 기준이라 16:9에서 3413×1920 단위다. 전장은 화면 전체, 왼쪽 약 780단위는 아군 뒤쪽 판넬.
/// - 덱 패널(SkillCanvas/Group, 5칸 가로 줄) → 왼쪽 판넬 위 2열 격자
/// - 원정대 배율 표시 · 자동 버튼 → 왼쪽 아래
/// - 보상 선택 · 이벤트 · 클리어 창 → 왼쪽(덱 · 아군)을 비우고 오른쪽으로(영역 왼쪽 끝을 MODAL_LEFT만큼 민다)
/// 웨이브 · 보스 체력 · 배속 · 일시정지 · 유물 버튼은 원래 자리(위쪽 벽 · 오른쪽 끝)라 그대로 둔다.
/// </summary>
public static class SteamBattleLayout
{
    private const float MARGIN = 40f;
    private const float MODAL_LEFT = 1120f;

    public static void Apply()
    {
        if (!SteamLandscape.Enabled) return;
        GameObject canvas = GameObject.Find("StageCanvas");
        if (canvas == null) return;
        Transform safe = canvas.transform.Find("Safe Area");
        if (safe == null) return;

        // 덱 패널: 2열 격자(1 2 / 3 4 / 5), 왼쪽 가운데.
        if (safe.Find("SkillCanvas/Group") is RectTransform group)
        {
            foreach (var lg in group.GetComponents<HorizontalOrVerticalLayoutGroup>()) Object.DestroyImmediate(lg);
            var grid = group.GetComponent<GridLayoutGroup>() ?? group.gameObject.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(216, 430);
            grid.spacing = new Vector2(8, 8);
            grid.startCorner = GridLayoutGroup.Corner.UpperLeft;
            grid.startAxis = GridLayoutGroup.Axis.Horizontal;
            grid.childAlignment = TextAnchor.UpperLeft;
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 2;
            Place(group, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(MARGIN, -20));
            group.sizeDelta = new Vector2(216 * 2 + 8, 430 * 3 + 8 * 2);
            LayoutRebuilder.ForceRebuildLayoutImmediate(group);
            foreach (Transform card in group) EnlargeCard(card);
        }
        // 원정대 공격력 · 체력 배율(덱 패널 위에 있던 줄) → 덱 격자 아래.
        if (safe.Find("SkillCanvas/Image") is RectTransform stat)
            Place(stat, Vector2.zero, new Vector2(0, 0.5f), new Vector2(MARGIN, 190), 1.4f);
        // 자동 버튼 → 왼쪽 아래, 격자 오른쪽.
        if (safe.Find("button_auto") is RectTransform auto)
            Place(auto, Vector2.zero, new Vector2(0.5f, 0.5f), new Vector2(620, 140));

        // 유물 단추가 화면 끝에 붙지 않게
        foreach (var b in safe.GetComponentsInChildren<Button>(true))
            if (b.image != null && b.image.sprite != null && b.image.sprite.name.StartsWith("button_artifact"))
                ((RectTransform)b.transform).anchoredPosition += new Vector2(-30, 0);

        // 보상 · 이벤트 · 클리어 창: 영역 왼쪽을 줄여 가운데를 오른쪽으로.
        foreach (string name in new[] { "RewardUI", "EventUI", "ClearCanvas" })
            if (safe.Find(name) is RectTransform modal)
                modal.offsetMin = new Vector2(MODAL_LEFT, modal.offsetMin.y);
    }

    // 유닛 칸의 공격력 · 체력 · 유물 수 · 피해량 글자를 키운다. 1280×800에서도 읽히게(docs/steam/PLAN.md 4-9).
    private static void EnlargeCard(Transform card)
    {
        Stat("Attack", 157);
        Stat("Hp", 120);
        Text("Artifact/ArtifactCount", 34);
        Text("DealGraph/Deal", 28);

        void Stat(string name, float y)
        {
            if (!(card.Find(name) is RectTransform row)) return;
            row.anchoredPosition = new Vector2(38, y);
            row.sizeDelta = new Vector2(136, 40);
            if (row.Find("Attack") is RectTransform icon) icon.anchoredPosition = new Vector2(-52, 0);
            var text = Text(name + "/Text (TMP)", 36);
            if (text == null) return;
            text.enableWordWrapping = false;
            text.rectTransform.offsetMin = new Vector2(32, 0);
            text.rectTransform.offsetMax = Vector2.zero;
        }
        TMP_Text Text(string path, float size)
        {
            var t = card.Find(path)?.GetComponent<TMP_Text>();
            if (t == null) return null;
            t.fontSize = t.fontSizeMax = size;
            return t;
        }
    }

    /// <summary>일시정지 창: 가로 화면에 맞춰 넓히고, 속성 이름 · 단계 설명을 크게(밝은 칸 위에 테두리 없는 어두운 글자로).</summary>
    public static void EnlargePauseTraits(Transform list, TraitSlot[] slots, TMP_Text[] descs)
    {
        const float WIDER = 640;
        for (Transform t = list; t != null; t = t.parent)
            if (t.name == "Panel Bound") { Widen(t); if (t.Find("Panel/Content Panel/Scroll ViewBless") is Transform bless) Widen(bless); break; }
        foreach (var slot in slots)
        {
            var rt = (RectTransform)slot.transform;
            rt.anchoredPosition = new Vector2(rt.anchoredPosition.x * 1.75f, rt.anchoredPosition.y);
            rt.localScale = Vector3.one * 1.2f;
            foreach (var t in slot.GetComponentsInChildren<TMP_Text>(true))
            {
                t.enableWordWrapping = false;
                t.enableAutoSizing = true; t.fontSizeMax = 34; t.fontSizeMin = 20;
                t.rectTransform.sizeDelta = new Vector2(220, 44);
                t.rectTransform.anchoredPosition = new Vector2(0, -26);
            }
        }
        if (descs.Length > 0) Widen(descs[0].transform.parent.parent);
        foreach (var t in descs)
        {
            t.fontSharedMaterial = t.font.material;
            t.fontSizeMax = 44;
            t.fontSizeMin = 24;
            Widen(t.transform.parent);
            t.rectTransform.offsetMin = new Vector2(24, 10); t.rectTransform.offsetMax = new Vector2(-24, -10);
        }

        void Widen(Transform t) => ((RectTransform)t).sizeDelta += new Vector2(WIDER, 0);
    }

    private static void Place(RectTransform rt, Vector2 anchor, Vector2 pivot, Vector2 pos, float scale = 1f)
    {
        rt.localScale = Vector3.one * scale;
        Vector2 size = rt.rect.size;
        rt.anchorMin = rt.anchorMax = anchor;
        rt.pivot = pivot;
        rt.sizeDelta = size;
        rt.anchoredPosition = pos;
    }
}
