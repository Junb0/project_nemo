using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Temp/describe_paths.txt의 로비 씬 경로(한 줄에 하나)마다 컴포넌트와 자식 이름을 Temp/describe_out.txt로 뽑는다.
/// 셸: tools/editor_cmd.sh "run SceneDescribe.Run". 이름만으로 어떤 기능인지 모를 때 쓴다.
/// </summary>
public static class SceneDescribe
{
    public static string Run()
    {
        string root = Directory.GetParent(Application.dataPath).FullName;
        string[] paths = File.ReadAllLines(Path.Combine(root, "Temp", "describe_paths.txt")).Where(l => l.Trim().Length > 0).ToArray();
        string scenePath = "Assets/Scenes/LobbyScene_Lobby_back_back.unity";
        Scene scene = SceneManager.GetSceneByPath(scenePath);
        bool opened = false;
        if (!scene.isLoaded) { scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Additive); opened = true; }
        var sb = new StringBuilder();
        foreach (string p in paths)
        {
            GameObject go = Find(scene, p.Trim());
            sb.AppendLine("## " + p + (go == null ? "  (없음)" : go.activeSelf ? "" : "  (꺼짐)"));
            if (go == null) continue;
            foreach (var c in go.GetComponents<Component>())
            {
                if (c == null) { sb.AppendLine("  - (Missing Script)"); continue; }
                sb.Append("  - ").Append(c.GetType().Name);
                var so = new SerializedObject(c);
                var it = so.GetIterator();
                int shown = 0;
                if (c is MonoBehaviour && it.NextVisible(true))
                {
                    do
                    {
                        if (it.name == "m_Script") continue;
                        string v = it.propertyType == SerializedPropertyType.ObjectReference ? (it.objectReferenceValue ? it.objectReferenceValue.name : "null")
                                 : it.propertyType == SerializedPropertyType.String ? it.stringValue
                                 : it.propertyType == SerializedPropertyType.Integer ? it.intValue.ToString()
                                 : it.propertyType == SerializedPropertyType.Enum ? it.enumDisplayNames.ElementAtOrDefault(it.enumValueIndex)
                                 : null;
                        if (v == null) continue;
                        sb.Append(shown == 0 ? " { " : ", ").Append(it.name).Append('=').Append(v);
                        if (++shown >= 8 && !(c is TMPro.TMP_Text)) break;
                    } while (it.NextVisible(false));
                    if (shown > 0) sb.Append(" }");
                }
                sb.AppendLine();
            }
            sb.Append("  children: ").AppendLine(string.Join(", ", go.transform.Cast<Transform>().Select(t => t.name)));
        }
        if (opened) EditorSceneManager.CloseScene(scene, true);
        File.WriteAllText(Path.Combine(root, "Temp", "describe_out.txt"), sb.ToString(), new UTF8Encoding(false));
        return "done " + paths.Length;
    }

    /// <summary>Temp/describe_paths.txt의 이름과 같은 오브젝트의 전체 경로를 Temp/describe_out.txt로 뽑는다.</summary>
    public static string FindByName()
    {
        string root = Directory.GetParent(Application.dataPath).FullName;
        var names = File.ReadAllLines(Path.Combine(root, "Temp", "describe_paths.txt")).Select(l => l.Trim()).Where(l => l.Length > 0).ToHashSet();
        Scene scene = SceneManager.GetSceneByPath("Assets/Scenes/LobbyScene_Lobby_back_back.unity");
        bool opened = false;
        if (!scene.isLoaded) { scene = EditorSceneManager.OpenScene("Assets/Scenes/LobbyScene_Lobby_back_back.unity", OpenSceneMode.Additive); opened = true; }
        var sb = new StringBuilder();
        foreach (var r in scene.GetRootGameObjects())
            foreach (var t in r.GetComponentsInChildren<Transform>(true))
                if (names.Contains(t.name))
                {
                    string path = t.name;
                    for (var p = t.parent; p != null; p = p.parent) path = p.name + "/" + path;
                    sb.AppendLine(path);
                }
        if (opened) EditorSceneManager.CloseScene(scene, true);
        File.WriteAllText(Path.Combine(root, "Temp", "describe_out.txt"), sb.ToString(), new UTF8Encoding(false));
        return "done";
    }

    /// <summary>전투 씬(StageTest)의 캔버스 · 카메라 · SpriteRenderer 루트를 Temp/describe_out.txt로.</summary>
    public static string StageCanvases()
    {
        const string path = "Assets/Scenes/StageTest.unity";
        string root = Directory.GetParent(Application.dataPath).FullName;
        Scene scene = SceneManager.GetSceneByPath(path);
        bool opened = false;
        if (!scene.isLoaded) { scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive); opened = true; }
        var sb = new StringBuilder();
        foreach (var r in scene.GetRootGameObjects())
        {
            foreach (var c in r.GetComponentsInChildren<Canvas>(true))
            {
                if (c.transform.parent != null && c.transform.parent.GetComponentInParent<Canvas>(true) != null) continue;
                string p = c.name; for (var t = c.transform.parent; t != null; t = t.parent) p = t.name + "/" + p;
                sb.AppendLine($"Canvas {c.renderMode} pos={c.transform.position} rot={c.transform.eulerAngles} scale={c.transform.lossyScale} active={c.gameObject.activeInHierarchy} :: {p} [{string.Join(", ", c.transform.Cast<Transform>().Select(x => x.name).Take(12))}]");
            }
            foreach (var cam in r.GetComponentsInChildren<Camera>(true))
                sb.AppendLine($"Camera {cam.name} ortho={cam.orthographicSize} pos={cam.transform.position} rot={cam.transform.eulerAngles} comps={string.Join(",", cam.GetComponents<Component>().Select(x => x.GetType().Name))}");
            sb.AppendLine($"Root {r.name} pos={r.transform.position} children=[{string.Join(", ", r.transform.Cast<Transform>().Select(x => x.name).Take(15))}]");
        }
        if (opened) EditorSceneManager.CloseScene(scene, true);
        File.WriteAllText(Path.Combine(root, "Temp", "describe_out.txt"), sb.ToString(), new UTF8Encoding(false));
        return "done";
    }

    /// <summary>Temp/describe_paths.txt 첫 줄의 프리팹 계층(이름 · 켜짐 · 스프라이트 · 글)을 Temp/describe_out.txt로.</summary>
    public static string PrefabTree()
    {
        string root = Directory.GetParent(Application.dataPath).FullName;
        string path = File.ReadAllLines(Path.Combine(root, "Temp", "describe_paths.txt"))[0].Trim();
        GameObject go = PrefabUtility.LoadPrefabContents(path);
        var sb = new StringBuilder();
        try
        {
            foreach (var t in go.GetComponentsInChildren<Transform>(true))
            {
                int depth = 0; for (var p = t.parent; p != null; p = p.parent) depth++;
                var img = t.GetComponent<UnityEngine.UI.Image>();
                var tmp = t.GetComponent<TMPro.TMP_Text>();
                var rt = t as RectTransform;
                sb.AppendLine($"{new string(' ', depth * 2)}{t.name}{(t.gameObject.activeSelf ? "" : " (off)")}{(img != null && img.sprite != null ? " img=" + img.sprite.name : "")}{(tmp != null ? " text=" + tmp.text.Replace("\n", " ") : "")}{(rt != null ? $" anchor={rt.anchorMin}-{rt.anchorMax} pos={rt.anchoredPosition} size={rt.sizeDelta}" : "")}");
            }
        }
        finally { PrefabUtility.UnloadPrefabContents(go); }
        File.WriteAllText(Path.Combine(root, "Temp", "describe_out.txt"), sb.ToString(), new UTF8Encoding(false));
        return "done";
    }

    /// <summary>StageTest 씬의 전투 UI 캔버스(StageCanvas · ArtifactCanvas · Default Canvas) 계층을 깊이 5까지 Temp/describe_out.txt로.</summary>
    public static string StageUiTree()
    {
        const string path = "Assets/Scenes/StageTest.unity";
        string root = Directory.GetParent(Application.dataPath).FullName;
        Scene scene = SceneManager.GetSceneByPath(path);
        bool opened = false;
        if (!scene.isLoaded) { scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive); opened = true; }
        var sb = new StringBuilder();
        foreach (var r in scene.GetRootGameObjects())
        {
            if (r.name != "StageCanvas" && r.name != "ArtifactCanvas" && r.name != "Default Canvas") continue;
            var scaler = r.GetComponent<UnityEngine.UI.CanvasScaler>();
            if (scaler != null) sb.AppendLine($"# {r.name} scaler mode={scaler.uiScaleMode} ref={scaler.referenceResolution} match={scaler.matchWidthOrHeight} sort={r.GetComponent<Canvas>().sortingOrder}");
            foreach (var t in r.GetComponentsInChildren<Transform>(true))
            {
                int depth = 0; for (var q = t.parent; q != null; q = q.parent) depth++;
                if (depth > 5) continue;
                var img = t.GetComponent<UnityEngine.UI.Image>();
                var tmp = t.GetComponent<TMPro.TMP_Text>();
                var rt = t as RectTransform;
                string txt = tmp != null ? " text=" + (tmp.text.Length > 20 ? tmp.text.Substring(0, 20) : tmp.text).Replace("\n", " ") : "";
                string comps = string.Join(",", t.GetComponents<MonoBehaviour>().Where(m => m != null && m.GetType().Namespace == null).Select(m => m.GetType().Name));
                sb.AppendLine($"{new string(' ', depth * 2)}{t.name}{(t.gameObject.activeSelf ? "" : " (off)")}{(comps != "" ? " [" + comps + "]" : "")}{(img != null && img.sprite != null ? " img=" + img.sprite.name : "")}{txt}{(rt != null ? $" a={rt.anchorMin}-{rt.anchorMax} p={rt.anchoredPosition} s={rt.sizeDelta} pv={rt.pivot}" : "")}");
            }
        }
        if (opened) EditorSceneManager.CloseScene(scene, true);
        File.WriteAllText(Path.Combine(root, "Temp", "describe_out.txt"), sb.ToString(), new UTF8Encoding(false));
        return "done";
    }

    public static GameObject Find(Scene scene, string path)
    {
        string[] parts = path.Split('/');
        foreach (var r in scene.GetRootGameObjects())
        {
            if (r.name != parts[0]) continue;
            Transform t = r.transform;
            for (int i = 1; i < parts.Length && t != null; i++) t = t.Find(parts[i]);
            if (t != null) return t.gameObject;
        }
        return null;
    }
}
