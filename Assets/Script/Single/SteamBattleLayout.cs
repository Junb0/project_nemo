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
        }
        // 원정대 공격력 · 체력 배율(덱 패널 위에 있던 줄) → 덱 격자 아래.
        if (safe.Find("SkillCanvas/Image") is RectTransform stat)
            Place(stat, Vector2.zero, new Vector2(0, 0.5f), new Vector2(MARGIN, 190));
        // 자동 버튼 → 왼쪽 아래, 격자 오른쪽.
        if (safe.Find("button_auto") is RectTransform auto)
            Place(auto, Vector2.zero, new Vector2(0.5f, 0.5f), new Vector2(620, 140));

        // 보상 · 이벤트 · 클리어 창: 영역 왼쪽을 줄여 가운데를 오른쪽으로.
        foreach (string name in new[] { "RewardUI", "EventUI", "ClearCanvas" })
            if (safe.Find(name) is RectTransform modal)
                modal.offsetMin = new Vector2(MODAL_LEFT, modal.offsetMin.y);
    }

    private static void Place(RectTransform rt, Vector2 anchor, Vector2 pivot, Vector2 pos)
    {
        Vector2 size = rt.rect.size;
        rt.anchorMin = rt.anchorMax = anchor;
        rt.pivot = pivot;
        rt.sizeDelta = size;
        rt.anchoredPosition = pos;
    }
}
