using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// 스팀 로비 덱 편성의 드래그 배치판(docs/steam/PLAN.md 2-11). 좌표는 덱 세이브(UserDeckDB.nemoPosition, 0~100)를 그대로 쓴다.
// 전장 카메라가 90도 돌아가 있어(SteamLandscape) 세이브의 y(앞뒤, 80이 앞줄)가 화면 오른쪽, x가 화면 아래쪽이다.
public static class SteamDeckField
{
    public const int MIN = 6, MAX = 94, SNAP = 4, SPACING = 12;

    /// <summary>세이브 좌표 → 배치판 왼쪽 위 기준 비율(0~1).</summary>
    public static Vector2 ToView(Vector2Int p) => new Vector2(p.y / 100f, p.x / 100f);

    /// <summary>배치판 왼쪽 위 기준 비율(0~1) → 세이브 좌표(격자에 맞추고 판 안으로).</summary>
    public static Vector2Int ToSave(Vector2 v) => new Vector2Int(Snap(v.y), Snap(v.x));

    private static int Snap(float f) => Mathf.Clamp(Mathf.RoundToInt(f * 100f / SNAP) * SNAP, MIN, MAX);

    public static bool IsFree(Dictionary<int, Vector2Int> deck, int self, Vector2Int p) =>
        deck.All(d => d.Key == self || Vector2.Distance(d.Value, p) >= SPACING);

    /// <summary>처음 넣는 자리: 근접 · 탱커는 앞줄, 나머지는 뒷줄, 가운데부터.</summary>
    public static Vector2Int DefaultSpot(Dictionary<int, Vector2Int> deck, int id)
    {
        var role = DatabaseCenter.Get<NemoTypeInfoDatabase>().GetNemoTypeInfo(id).roleType;
        bool front = role == NemoTypeInfoDatabase.NemoType.Melee || role == NemoTypeInfoDatabase.NemoType.Tank;
        foreach (int y in front ? new[] { 80, 60 } : new[] { 20, 40 })
            foreach (int x in new[] { 50, 30, 70, 10, 90 })
            {
                var p = new Vector2Int(x, y);
                if (IsFree(deck, id, p)) return p;
            }
        return new Vector2Int(50, 50);
    }
}

/// <summary>유닛 하나를 끈다. 놓은 자리(배치판 비율, 밖이면 null)를 알린다. 안 끌고 누르기만 하면 onClick.</summary>
public class SteamDragUnit : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler
{
    public RectTransform field, layer;
    public Sprite sprite;
    public System.Action onClick;
    public System.Action<Vector2?> onDrop;

    private RectTransform ghost;
    private bool dragging;

    public void OnPointerClick(PointerEventData e) { if (!dragging) onClick?.Invoke(); }

    public void OnBeginDrag(PointerEventData e)
    {
        dragging = true;
        ghost = (RectTransform)SteamUi.Icon(layer, sprite, 0, 0, 200).transform;
        ghost.anchorMin = ghost.anchorMax = ghost.pivot = new Vector2(0.5f, 0.5f);
        OnDrag(e);
    }

    public void OnDrag(PointerEventData e)
    {
        if (ghost != null && RectTransformUtility.ScreenPointToLocalPointInRectangle(layer, e.position, e.pressEventCamera, out var p))
            ghost.localPosition = p;
    }

    public void OnEndDrag(PointerEventData e)
    {
        dragging = false;
        if (ghost != null) Destroy(ghost.gameObject);
        onDrop?.Invoke(FieldPoint(e));
    }

    private void OnDestroy() { if (ghost != null) Destroy(ghost.gameObject); }

    private Vector2? FieldPoint(PointerEventData e)
    {
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(field, e.position, e.pressEventCamera, out var p)) return null;
        var r = field.rect;
        var v = new Vector2((p.x - r.xMin) / r.width, (r.yMax - p.y) / r.height);
        return v.x < 0 || v.x > 1 || v.y < 0 || v.y > 1 ? (Vector2?)null : v;
    }
}
