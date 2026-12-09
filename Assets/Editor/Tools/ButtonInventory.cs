using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// 씬의 모든 Button(꺼진 것 포함)과 인스펙터에 연결된 onClick 대상을 `Temp/button_inventory_<씬>.txt`로 뽑는다.
/// 어떤 버튼이 어떤 기능을 여는지 찾을 때 쓴다(스팀판 1-5 온라인 기능 진입 끄기).
/// 셸: tools/editor_cmd.sh "run ButtonInventory.Lobby"
/// </summary>
public static class ButtonInventory
{
    [MenuItem("Tools/Docs/버튼 목록 (로비 씬)")]
    public static string Lobby() => Dump("Assets/Scenes/LobbyScene_Lobby_back_back.unity");

    public static string Dump(string scenePath)
    {
        Scene scene = SceneManager.GetSceneByPath(scenePath);
        bool opened = false;
        if (!scene.isLoaded)
        {
            scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Additive);
            opened = true;
        }

        var sb = new StringBuilder();
        int count = 0;
        foreach (var root in scene.GetRootGameObjects())
        {
            foreach (var button in root.GetComponentsInChildren<Button>(true))
            {
                count++;
                sb.Append(button.gameObject.activeInHierarchy ? "[on ] " : "[off] ");
                sb.Append(PathOf(button.transform));
                int n = button.onClick.GetPersistentEventCount();
                for (int i = 0; i < n; i++)
                {
                    var target = button.onClick.GetPersistentTarget(i);
                    string targetName = target == null ? "null" : (target is Component c ? c.GetType().Name + "@" + c.gameObject.name : target.name);
                    sb.Append("  -> ").Append(targetName).Append('.').Append(button.onClick.GetPersistentMethodName(i));
                }
                sb.AppendLine();
            }
        }

        if (opened) EditorSceneManager.CloseScene(scene, true);

        string root2 = Directory.GetParent(Application.dataPath).FullName;
        string outPath = Path.Combine(root2, "Temp", "button_inventory_" + Path.GetFileNameWithoutExtension(scenePath) + ".txt");
        File.WriteAllText(outPath, sb.ToString(), new UTF8Encoding(false));
        return $"버튼 {count}개 → {outPath}";
    }

    private static string PathOf(Transform t)
    {
        var sb = new StringBuilder(t.name);
        while ((t = t.parent) != null) sb.Insert(0, t.name + "/");
        return sb.ToString();
    }
}
