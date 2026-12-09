using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 스팀판 2단계 1차: 로비 씬 · 프리팹에서 F2P 기능의 진입 버튼에 F2PHidden을 붙인다. 여러 번 돌려도 같다.
/// 셸: tools/editor_cmd.sh "run SteamF2PButtons.Apply", "run SteamF2PButtons.ApplyPrefabs"
/// </summary>
public static class SteamF2PButtons
{
    private const string LOBBY = "Assets/Scenes/LobbyScene_Lobby_back_back.unity";

    // 경로 : 기능
    private static readonly string[,] Targets =
    {
        { "Main Canvas/Safe Area/Bottom Banner/Group/FactoryButton", "장비(하단 탭)" },
        { "Main Canvas/Safe Area/Bottom Banner/Group/ShopButton", "상점 · 가챠(하단 탭)" },
        { "Main Canvas/Safe Area/Bottom Banner/Group/NemoTowerButton", "네모 타워(마을 · 정원 · 보물 · 승계 · 상자 열기)" },
        { "Main Canvas/Safe Area/Image_WorldInfo/Button_Factory", "공장" },
        { "Main Canvas/Safe Area/Left Side Bar/Guiad", "가이드 미션(유료 보상 패스)" },
        { "Main Canvas/Safe Area/Left Side Bar/PassButton", "패스" },
        { "Main Canvas/Safe Area/Left Side Bar/Membership", "멤버십(VIP)" },
        { "Main Canvas/Safe Area/Left Side Bar/Attendance", "출석" },
        { "Main Canvas/Safe Area/Left Side Bar/GladiatorPassEvent", "검투사 패스" },
        { "Main Canvas/Safe Area/Right Side Bar/BoxButton (1)", "오일맨 상점" },
        { "Main Canvas/Safe Area/Right Side Bar/Button (1)", "패스(꺼져 있던 것)" },
        { "Main Canvas/Safe Area/OpenChest", "상자 도크(상자 모두 열기)" },
        { "Main Canvas/Safe Area/Image_Packages", "패키지 배너" },
        { "Main Canvas/Safe Area/Upper Banner/StaminaUI", "스태미너 표시" },
        { "Main Canvas/Safe Area/Group_WorldQuick/Button_WorldStart/Text_Stamina", "빠른 시작의 스태미너 비용" },
        { "Main Canvas/Safe Area/Group_WorldQuick/Button_WorldStart/Image", "빠른 시작의 스태미너 아이콘" },
    };

    public static string Apply()
    {
        string previous = SceneManager.GetActiveScene().path;
        if (SceneManager.GetActiveScene().isDirty) return "error: 저장 안 된 씬이 있습니다";
        Scene scene = EditorSceneManager.OpenScene(LOBBY, OpenSceneMode.Single);

        var sb = new StringBuilder();
        int added = 0;
        for (int i = 0; i < Targets.GetLength(0); i++)
        {
            GameObject go = Find(scene, Targets[i, 0]);
            if (go == null) { sb.AppendLine("없음: " + Targets[i, 0]); continue; }
            if (go.GetComponent<F2PHidden>() == null)
            {
                Undo.AddComponent<F2PHidden>(go);
                added++;
            }
            sb.AppendLine("숨김: " + Targets[i, 1]);
        }
        if (added > 0)
        {
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }
        if (!string.IsNullOrEmpty(previous) && previous != LOBBY) EditorSceneManager.OpenScene(previous, OpenSceneMode.Single);
        return $"추가 {added}개\n" + sb;
    }

        // 프리팹 경로, 프리팹 안 경로(루트 이름 포함), 기능. 유닛 성장 · 장비 버튼.
    private static readonly string[,] PrefabTargets =
    {
        { "Assets/Prefab/UI/Unit/UnitInfo.prefab", "UnitInfo/Popup_Bound/Group_Button/Group_Level/Button_LevelUp", "유닛 레벨업" },
        { "Assets/Prefab/UI/Unit/UnitInfo.prefab", "UnitInfo/Popup_Bound/Group_Button/Group_Grade/Button_GradeUp", "유닛 등급업" },
        { "Assets/Prefab/UI/Unit/UnitInfo.prefab", "UnitInfo/Popup_Bound/Group_Button/Button_Ability", "잠재능력" },
        { "Assets/Prefab/UI/Unit/UnitInfo.prefab", "UnitInfo/Popup_Bound/Group_Equip", "유닛 장비 칸" },
        { "Assets/Prefab/Deck/Info.prefab", "Info/EquipIcon", "편성 화면 장비 아이콘" },
        { "Assets/Prefab/Deck/Info.prefab", "Info/EquipIcon (1)", "편성 화면 장비 아이콘" },
    };

    public static string ApplyPrefabs()
    {
        var sb = new StringBuilder();
        int added = 0;
        for (int i = 0; i < PrefabTargets.GetLength(0); i++)
        {
            string prefabPath = PrefabTargets[i, 0];
            GameObject root = PrefabUtility.LoadPrefabContents(prefabPath);
            try
            {
                string[] parts = PrefabTargets[i, 1].Split('/');
                Transform t = root.name == parts[0] ? root.transform : null;
                for (int k = 1; k < parts.Length && t != null; k++) t = t.Find(parts[k]);
                if (t == null) { sb.AppendLine("없음: " + prefabPath + " :: " + PrefabTargets[i, 1]); continue; }
                if (t.GetComponent<F2PHidden>() != null) { sb.AppendLine("이미 있음: " + PrefabTargets[i, 2] + " " + prefabPath); continue; }
                t.gameObject.AddComponent<F2PHidden>();
                PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
                added++;
                sb.AppendLine("숨김: " + PrefabTargets[i, 2] + " " + prefabPath);
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
        }
        return $"추가 {added}개\n" + sb;
    }

    private static GameObject Find(Scene scene, string path)
    {
        string[] parts = path.Split('/');
        foreach (var root in scene.GetRootGameObjects())
        {
            if (root.name != parts[0]) continue;
            Transform t = root.transform;
            for (int i = 1; i < parts.Length && t != null; i++) t = t.Find(parts[i]);
            if (t != null) return t.gameObject;
        }
        return null;
    }
}
