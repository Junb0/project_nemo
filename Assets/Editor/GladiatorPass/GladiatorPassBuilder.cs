using System.Text;
using TMPro;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// 검투사 패스(docs/events/gladiator_pass.md)의 주소·아이콘·프리팹·로비 버튼을 만든다. 여러 번 실행해도 결과가 같다.
/// - 프리팹: 콜로세움 패스 판넬(Popup Colosseum_Pass)을 복사해 제목·색·마스코트를 바꾸고 GladiatorPassPopup을 붙인다.
/// - 로비 버튼: LobbyScene_Lobby_back_back 왼쪽 사이드바의 ColosseumEvent 버튼을 복제해 이벤트 id·그림·글자·빨간 점·띄울 프리팹을 바꾼다.
/// </summary>
public static class GladiatorPassBuilder
{
    private const string Dir = "Assets/Prefab/UI/Event/GladiatorPass/";
    private const string PopupPath = Dir + "Popup GladiatorPass.prefab";
    private const string SourcePopup = "Assets/Prefab/UI/Event/Colosseum/Popup Colosseum_Pass.prefab";
    private const string TablePath = "Assets/Table/GameEvent/GladiatorPass/gladiator_pass.csv";
    private const string PieceIconPath = "Assets/Sprite/Interface/event_gladiator/item/icon_gladiator_piece.png";
    private const string LobbyIconPath = "Assets/Sprite/Interface/event_gladiator/icon_gladiator.png";
    private const string WhiteSprite = "Assets/Sprite/namo/47_Gladiator/namo_white_Gladiator.png";
    private const string BlackSprite = "Assets/Sprite/namo/47_Gladiator/namo_black_Gladiator.png";
    private const string LobbyScene = "Assets/Scenes/LobbyScene_Lobby_back_back.unity";
    private const string LobbyButtonName = "GladiatorPassEvent";

    // 콜로세움 보라(ColosseumPrefabBuilder) → 검투사 적동색
    private static readonly Color Purple = new Color(0.66f, 0.56f, 1f);
    private static readonly Color PurpleDark = new Color(0.55f, 0.45f, 0.95f);
    private static readonly Color Bronze = new Color(1f, 0.62f, 0.45f);
    private static readonly Color BronzeDark = new Color(0.9f, 0.45f, 0.35f);

    private static StringBuilder log;

    [MenuItem("Tools/GladiatorPass/패스 프리팹·로비 버튼 만들기")]
    public static void BuildAll()
    {
        log = new StringBuilder();
        ImportIcon();
        RegisterAddresses();
        BuildPopup();
        BuildLobbyButton();
        AssetDatabase.SaveAssets();
        Debug.Log("[GladiatorPass] 완료\n" + log);
    }

    /// <summary>유닛 몸통 그림은 여백이 커서 아이콘으로 쓰면 작다. 투명 여백을 잘라 정사각형 아이콘으로 저장한다.</summary>
    private static void MakeCroppedIcon(string src, string dst)
    {
        var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        tex.LoadImage(System.IO.File.ReadAllBytes(src));
        int minX = tex.width, minY = tex.height, maxX = -1, maxY = -1;
        var px = tex.GetPixels32();
        for (int y = 0; y < tex.height; y++)
            for (int x = 0; x < tex.width; x++)
                if (px[y * tex.width + x].a > 8)
                {
                    if (x < minX) minX = x; if (x > maxX) maxX = x;
                    if (y < minY) minY = y; if (y > maxY) maxY = y;
                }
        if (maxX < 0) { log.AppendLine("빈 그림 " + src); return; }
        int w = maxX - minX + 1, h = maxY - minY + 1, size = Mathf.Max(w, h), pad = Mathf.CeilToInt(size * 0.06f);
        int s = size + pad * 2;
        var outTex = new Texture2D(s, s, TextureFormat.RGBA32, false);
        var clear = new Color32[s * s];
        outTex.SetPixels32(clear);
        outTex.SetPixels(pad + (size - w) / 2, pad + (size - h) / 2, w, h, tex.GetPixels(minX, minY, w, h));
        outTex.Apply();
        System.IO.File.WriteAllBytes(dst, outTex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        Object.DestroyImmediate(outTex);
        AssetDatabase.ImportAsset(dst);
    }

    private static void ImportIcon()
    {
        MakeCroppedIcon(WhiteSprite, PieceIconPath);
        MakeCroppedIcon(WhiteSprite, LobbyIconPath);
        CopyImporter(PieceIconPath);
        CopyImporter(LobbyIconPath);
    }

    private static void CopyImporter(string path)
    {
        var imp = AssetImporter.GetAtPath(path) as TextureImporter;
        var refImp = AssetImporter.GetAtPath(WhiteSprite) as TextureImporter; // 유닛 그림과 같은 설정(픽셀 그림)
        if (imp == null || refImp == null) { log.AppendLine("아이콘 가져오기 실패 " + path); return; }
        var s = new TextureImporterSettings();
        refImp.ReadTextureSettings(s);
        imp.SetTextureSettings(s);
        imp.textureType = TextureImporterType.Sprite;
        imp.spriteImportMode = SpriteImportMode.Single;
        imp.SetPlatformTextureSettings(refImp.GetDefaultPlatformTextureSettings());
        imp.SaveAndReimport();
    }

    private static void RegisterAddresses()
    {
        var settings = AddressableAssetSettingsDefaultObject.Settings;
        var group = settings.FindGroup("Default Local Group");
        Register(settings, group, TablePath, "Table/gladiator_pass");
        Register(settings, group, PieceIconPath, "Item/186");
        settings.SetDirty(AddressableAssetSettings.ModificationEvent.EntryModified, null, true, true);
    }

    private static void Register(AddressableAssetSettings settings, AddressableAssetGroup group, string path, string address)
    {
        string guid = AssetDatabase.AssetPathToGUID(path);
        if (string.IsNullOrEmpty(guid)) { log.AppendLine("주소 등록 실패(파일 없음) " + path); return; }
        foreach (var e in group.entries)
            if (e.address == address && e.guid != guid) log.AppendLine("주소 충돌 " + address);
        settings.CreateOrMoveEntry(guid, group, false, false).address = address;
    }

    // ---------- 패스 판넬 ----------

    private static bool Near(Color a, Color b) => Mathf.Abs(a.r - b.r) < 0.02f && Mathf.Abs(a.g - b.g) < 0.02f && Mathf.Abs(a.b - b.b) < 0.02f;

    private static void BuildPopup()
    {
        if (!AssetDatabase.IsValidFolder(Dir.TrimEnd('/'))) AssetDatabase.CreateFolder("Assets/Prefab/UI/Event", "GladiatorPass");
        if (AssetDatabase.LoadAssetAtPath<GameObject>(PopupPath) == null && !AssetDatabase.CopyAsset(SourcePopup, PopupPath))
        {
            log.AppendLine("프리팹 복사 실패 " + PopupPath);
            return;
        }

        var root = PrefabUtility.LoadPrefabContents(PopupPath);
        try
        {
            root.name = "Popup GladiatorPass";
            var white = AssetDatabase.LoadAssetAtPath<Sprite>(WhiteSprite);
            var black = AssetDatabase.LoadAssetAtPath<Sprite>(BlackSprite);
            foreach (var img in root.GetComponentsInChildren<Image>(true))
            {
                if (Near(img.color, Purple)) img.color = Bronze;
                else if (Near(img.color, PurpleDark)) img.color = BronzeDark;
                if (img.sprite == null) continue;
                if (img.sprite.name == "quiz_namo_white" && white != null) img.sprite = white;
                if (img.sprite.name == "quiz_namo_black" && black != null) img.sprite = black;
            }
            foreach (var t in root.GetComponentsInChildren<Transform>(true))
            {
                if (t.name != "Image_TitleBanner") continue;
                var title = t.Find("Text (TMP)");
                if (title != null) title.GetComponent<TMP_Text>().text = "검투사 패스";
            }

            var popup = root.GetComponent<GladiatorPassPopup>();
            if (popup == null) popup = root.AddComponent<GladiatorPassPopup>();
            var so = new SerializedObject(popup);
            so.FindProperty("passPopup").objectReferenceValue = root.GetComponentInChildren<PassPopup_Ruby>(true);

            // 위쪽 재화 칸(콜로세움 패스에선 숨김)을 접속일 진행 칸으로 쓴다: 검투사 그림 + "접속 n / 18일".
            var countUi = root.transform.Find("Popup_Bound/Item_count_ui");
            if (countUi == null) log.AppendLine("Item_count_ui 없음");
            else
            {
                countUi.gameObject.SetActive(true);
                var itemCount = countUi.GetComponent<ItemCountText>();
                if (itemCount != null) Object.DestroyImmediate(itemCount);
                var text = countUi.Find("Text (TMP)");
                var icon = countUi.Find("Item Panel");
                so.FindProperty("daysText").objectReferenceValue = text != null ? text.GetComponent<TextMeshProUGUI>() : null;
                so.FindProperty("nemoIcon").objectReferenceValue = icon != null ? icon.GetComponent<ItemIconUI>() : null;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
            if (popup.GetComponent<PassPopup_Ruby>() == null && root.GetComponentInChildren<PassPopup_Ruby>(true) == null) log.AppendLine("PassPopup_Ruby 없음");

            foreach (var t in root.GetComponentsInChildren<Transform>(true))
                if (GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject) > 0) log.AppendLine("누락 스크립트 " + t.name);
            PrefabUtility.SaveAsPrefabAsset(root, PopupPath);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    // ---------- 로비 버튼 ----------

    private static void BuildLobbyButton()
    {
        Scene scene = SceneManager.GetSceneByPath(LobbyScene);
        bool opened = false;
        if (!scene.isLoaded)
        {
            scene = EditorSceneManager.OpenScene(LobbyScene, OpenSceneMode.Additive);
            opened = true;
        }
        try
        {
            Transform source = null, existing = null;
            foreach (var rootGo in scene.GetRootGameObjects())
                foreach (var t in rootGo.GetComponentsInChildren<Transform>(true))
                {
                    if (t.name == "ColosseumEvent" && t.parent != null && t.parent.name == "Left Side Bar") source = t;
                    if (t.name == LobbyButtonName) existing = t;
                }
            if (source == null) { log.AppendLine("로비 ColosseumEvent 버튼 없음"); return; }

            Transform button = existing;
            if (button == null)
            {
                button = Object.Instantiate(source.gameObject, source.parent).transform;
                button.name = LobbyButtonName;
                button.SetSiblingIndex(source.GetSiblingIndex() + 1);
            }

            var active = button.GetComponent<LobbyEventActiveObject>();
            var activeSo = new SerializedObject(active);
            activeSo.FindProperty("eventId").intValue = GladiatorPassEvent.EVENT_ID;
            activeSo.ApplyModifiedPropertiesWithoutUndo();

            var btn = button.GetComponent<Button>();
            var btnSo = new SerializedObject(btn);
            var call = btnSo.FindProperty("m_OnClick.m_PersistentCalls.m_Calls.Array.data[0]");
            if (call == null || call.FindPropertyRelative("m_MethodName").stringValue != "PushPopupPrefabButton") log.AppendLine("로비 버튼 호출이 예상과 다름");
            else call.FindPropertyRelative("m_Arguments.m_ObjectArgument").objectReferenceValue = AssetDatabase.LoadAssetAtPath<GameObject>(PopupPath);
            btnSo.ApplyModifiedPropertiesWithoutUndo();

            // 가운데 큰 그림 = 검투사, 아래 글자 = 이름, 빨간 점 = 패스 받을 보상
            var white = AssetDatabase.LoadAssetAtPath<Sprite>(LobbyIconPath);
            foreach (Transform c in button)
            {
                var img = c.GetComponent<Image>();
                if (c.name == "Image" && img != null && Mathf.Abs(c.GetComponent<RectTransform>().anchoredPosition.x) < 1f)
                {
                    img.sprite = white;
                    img.preserveAspect = true;
                }
                if (c.name == "Text (TMP) (1)") c.GetComponent<TMP_Text>().text = "검투사 패스";
                if (c.name == "RedDot")
                {
                    var dotSo = new SerializedObject(c.GetComponent<RedDot>());
                    dotSo.FindProperty("path").stringValue = GladiatorPass.RED_DOT;
                    dotSo.ApplyModifiedPropertiesWithoutUndo();
                }
            }
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }
        finally
        {
            if (opened) EditorSceneManager.CloseScene(scene, true);
        }
    }
}
