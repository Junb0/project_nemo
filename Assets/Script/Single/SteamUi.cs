using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// 스팀판 화면을 코드로 짜는 도우미(docs/steam/PLAN.md 2-10). 새 그림은 만들지 않고 기존 버튼 스프라이트 · 글꼴만 쓴다.
public static class SteamUi
{
    public static readonly Color Dim = new Color(0.08f, 0.1f, 0.16f, 0.96f);
    public static readonly Color Panel = new Color(0.16f, 0.19f, 0.27f, 0.97f);
    public static readonly Color Locked = new Color(0.35f, 0.35f, 0.38f, 1f);

    private static TMP_FontAsset font;
    public static TMP_FontAsset Font
    {
        get
        {
            if (font == null)
            {
                font = Resources.Load<TMP_FontAsset>("Fonts & Materials/ONE Mobile POP SDF"); // 한글이 있는 게임 글꼴
                if (font == null) font = TMP_Settings.defaultFontAsset;
            }
            return font;
        }
    }

    private static Sprite blue, green;
    public static Sprite Blue => blue != null ? blue : (blue = AddressableLoader.Load<Sprite>("Sprite/Button/Blue"));
    public static Sprite Green => green != null ? green : (green = AddressableLoader.Load<Sprite>("Sprite/Button/Green"));

    /// <summary>1920×1080 이상인 화면 위 캔버스. 16:10이면 위아래, 21:9면 좌우가 남는다(Frame에 놓으면 잘리지 않는다).</summary>
    public static Canvas Canvas(string name, int order)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = order;
        var scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        if (UnityEngine.Object.FindFirstObjectByType<EventSystem>() == null)
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        return canvas;
    }

    /// <summary>화면 가운데 1920×1080 칸. Box로 놓는 물건은 이 안에 둔다. 바탕색은 Fill(화면 전체)에 깐다.</summary>
    public static RectTransform Frame(Transform parent)
    {
        var half = new Vector2(0.5f, 0.5f);
        return Rect(parent, "Frame", half, half, new Vector2(-960, -540), new Vector2(960, 540));
    }

    public static RectTransform Rect(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
    {
        var go = new GameObject(name, typeof(RectTransform));
        var rt = (RectTransform)go.transform;
        rt.SetParent(parent, false);
        rt.anchorMin = anchorMin; rt.anchorMax = anchorMax;
        rt.offsetMin = offsetMin; rt.offsetMax = offsetMax;
        return rt;
    }

    /// <summary>부모 왼쪽 위 기준 (x, y, w, h) 상자.</summary>
    public static RectTransform Box(Transform parent, string name, float x, float y, float w, float h)
    {
        var rt = Rect(parent, name, new Vector2(0, 1), new Vector2(0, 1), Vector2.zero, Vector2.zero);
        rt.pivot = new Vector2(0, 1);
        rt.anchoredPosition = new Vector2(x, -y);
        rt.sizeDelta = new Vector2(w, h);
        return rt;
    }

    public static RectTransform Fill(Transform parent, string name) => Rect(parent, name, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

    public static Image Image(RectTransform rt, Color color, Sprite sprite = null)
    {
        var img = rt.gameObject.AddComponent<Image>();
        img.color = color;
        if (sprite != null) { img.sprite = sprite; img.type = UnityEngine.UI.Image.Type.Sliced; }
        return img;
    }

    public static TextMeshProUGUI Text(Transform parent, string text, float size, TextAlignmentOptions align = TextAlignmentOptions.Center, Color? color = null)
    {
        var rt = Fill(parent, "Text");
        var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
        t.font = Font;
        t.fontSize = size;
        t.alignment = align;
        t.color = color ?? Color.white;
        t.text = text;
        t.raycastTarget = false;
        t.enableWordWrapping = true;
        return t;
    }

    /// <summary>한 줄로 두고 칸보다 길면 글자를 줄인다(영어처럼 긴 번역).</summary>
    public static TextMeshProUGUI Fit(this TextMeshProUGUI t)
    {
        t.enableWordWrapping = false;
        t.enableAutoSizing = true;
        t.fontSizeMax = t.fontSize;
        t.fontSizeMin = 14;
        return t;
    }

    public static Button Button(Transform parent, string label, float x, float y, float w, float h, Action onClick, bool green = false, float size = 34)
    {
        var rt = Box(parent, "Button " + label, x, y, w, h);
        var img = Image(rt, Color.white, green ? Green : Blue);
        var b = rt.gameObject.AddComponent<Button>();
        b.targetGraphic = img;
        var t = Text(rt, label, size);
        if (label.IndexOf((char)10) < 0) t.Fit();
        t.rectTransform.offsetMin = new Vector2(8, 4); t.rectTransform.offsetMax = new Vector2(-8, -4);
        if (onClick != null) b.onClick.AddListener(() => onClick());
        return b;
    }

    public static Image Icon(Transform parent, Sprite sprite, float x, float y, float size)
    {
        var rt = Box(parent, "Icon", x, y, size, size);
        var img = rt.gameObject.AddComponent<Image>();
        img.sprite = sprite;
        img.preserveAspect = true;
        img.raycastTarget = false;
        if (sprite == null) img.color = new Color(1, 1, 1, 0.15f);
        return img;
    }

    /// <summary>유물 · 축복 설명의 [번호] · [번호,글] 표기를 키워드 이름 · 색 · 아이콘으로 바꾼다(ArtifactPopupText.SetDescription과 같은 규칙).</summary>
    public static string Keywords(string desc)
    {
        var db = DatabaseCenter.Get<KeywordInfoDB>();
        return System.Text.RegularExpressions.Regex.Replace(desc, @"\[(\d+)(?:,([^\]]+))?\]", m =>
        {
            int id = int.Parse(m.Groups[1].Value);
            bool named = m.Groups[2].Success;
            if (id < 1000 && !named) return "<sprite=" + (id - 1) + ">";
            var key = db.GetKeyword(id);
            if (string.IsNullOrEmpty(key.HEX)) return m.Value;
            return "<color=" + key.HEX + ">" + (named ? m.Groups[2].Value : key.name) + "</color>";
        });
    }

    public static Sprite ArtifactSprite(int id) => AddressableLoader.GetSprite("Artifact/Sprite" + id);

    /// <summary>유닛 그림. 원본 그림에 빈 곳이 넓어 상자보다 크게 그린다.</summary>
    public static Image UnitIcon(Transform parent, int unitId, float x, float y, float size)
    {
        const float zoom = 2.6f;
        var info = DatabaseCenter.Get<NemoInfoDatabase>().GetNemoInfo(unitId);
        return Icon(parent, AddressableLoader.GetSprite(info.image), x - size * (zoom - 1) / 2, y - size * (zoom - 1) / 2, size * zoom);
    }

    public static void Clear(Transform t)
    {
        for (int i = t.childCount - 1; i >= 0; i--) UnityEngine.Object.Destroy(t.GetChild(i).gameObject);
    }
}
