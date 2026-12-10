using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 스팀판 1-5: 로비 씬에서 온라인 전용 기능의 진입 버튼에 OfflineHidden을 붙인다. 여러 번 돌려도 같다.
/// 셸: tools/editor_cmd.sh "run SteamOfflineButtons.Apply"
/// </summary>
public static class SteamOfflineButtons
{
    private const string LOBBY = "Assets/Scenes/LobbyScene_Lobby_back_back.unity";

    // 경로 : 기능
    private static readonly string[,] Targets =
    {
        { "Main Canvas/Safe Area/Group_TopBanner/Group_Top/MailButton", "우편" },
        { "Main Canvas/Safe Area/Group_TopBanner/Group_Top/FriendPopup", "친구" },
        { "Main Canvas/Safe Area/Right Side Bar/Button_Rank", "랭킹" },
        { "Main Canvas/Safe Area/Button PVP", "아레나(PVP)" },
        { "Main Canvas/Safe Area/Bottom Banner/Group/GuildButton", "길드" },
        { "Main Canvas/Safe Area/Popup Menu/Popup Menu Setting/Popup_Bound/Panel/Content Panel/Button_Logout", "로그아웃" },
        { "Main Canvas/Safe Area/Popup Menu/Popup Menu Setting/Popup_Bound/Panel/Content Panel/Button_Coupon", "쿠폰" },
        { "Main Canvas/Safe Area/Popup Menu/Popup Menu Setting/Popup_Bound/Panel/Content Panel/Button_RemoveAccount", "계정 삭제" },
        { "Main Canvas/Safe Area/Popup Menu/Popup Menu Setting/Popup_Bound/Panel/Content Panel/Button_11", "뒤끝 1:1 문의" },
        { "Main Canvas/Safe Area/Popup Menu/Popup Menu Setting/Popup_Bound/Panel/Content Panel/Image_uuid", "계정 UUID" },
        { "Main Canvas/Safe Area/Popup Menu/Popup Menu Setting/Popup_Bound/Panel/Content Panel/Image_uid", "계정 UID" },
        { "Main Canvas/Safe Area/Button_Cafe", "공식 카페(스팀 커뮤니티 주소가 생기면 바꾼다)" },
        { "Main Canvas/Safe Area/Popup Menu/Popup Menu Setting/Popup_Bound/Panel/Content Panel/Button_Cafe", "설정의 공식 카페" },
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
            if (go.GetComponent<OfflineHidden>() == null)
            {
                Undo.AddComponent<OfflineHidden>(go);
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

    // 프리팹 경로, 프리팹 안 경로(루트 이름 포함), 기능. 랭킹 팝업을 여는 진입 버튼들(1-5 2차).
    private static readonly string[,] PrefabTargets =
    {
        { "Assets/Prefab/UI/Lobby/Popup Menu.prefab", "Popup Menu/Popup Menu Setting/Popup_Bound/Panel/Content Panel/Button_Rank", "설정 랭킹" },
        { "Assets/Prefab/Interface/Popup Menu Setting Variant.prefab", "Popup Menu Setting Variant/Popup_Bound/Panel/Content Panel/Button_Rank", "설정 랭킹" },
        { "Assets/Prefab/UI/Event/AnotherWorld/AW_EventStage/Popup AnotherWorld Stage.prefab", "Popup AnotherWorld Stage/Popup_Bound/Button_Rank", "이벤트 스테이지 랭킹" },
        { "Assets/Prefab/UI/Event/ArtifactCollect/NemolansStage/Popup Noble Stage.prefab", "Popup Noble Stage/Popup_Bound/Button_Rank", "이벤트 스테이지 랭킹" },
        { "Assets/Prefab/UI/Event/NemoLand/NemolansStage/Popup Nemoland Stage.prefab", "Popup Nemoland Stage/Popup_Bound/Button_Rank", "이벤트 스테이지 랭킹" },
        { "Assets/Prefab/UI/Event/SpringPicnic/NemolansStage/Popup Spring Stage.prefab", "Popup Spring Stage/Popup_Bound/Button_Rank", "이벤트 스테이지 랭킹" },
        { "Assets/Prefab/UI/Event/SummerEvent/EventStage/Popup SummerEvent Stage.prefab", "Popup SummerEvent Stage/Popup_Bound/Button_Rank", "이벤트 스테이지 랭킹" },
        { "Assets/Prefab/UI/Event/TempleEvent/EventStage/Popup SummerEvent Stage.prefab", "Popup SummerEvent Stage/Popup_Bound/Button_Rank", "이벤트 스테이지 랭킹" },
        { "Assets/Prefab/UI/Event/ArtifactCollect/NemoQuiz/Popup NobleQuiz.prefab", "Popup NobleQuiz/Popup_Bound/Group_Bingo/Button Blue", "퀴즈 랭킹" },
        { "Assets/Prefab/UI/Event/NemoLand/NemoQuiz/Popup NemoLandQuiz.prefab", "Popup NemoLandQuiz/Popup_Bound/Group_Bingo/Button Blue", "퀴즈 랭킹" },
        { "Assets/Prefab/UI/Event/SpringPicnic/NemoQuiz/Popup NemoLandQuiz.prefab", "Popup NemoLandQuiz/Popup_Bound/Group_Bingo/Button Blue", "퀴즈 랭킹" },
        { "Assets/Prefab/UI/Event/Colosseum/Popup Colosseum_Challenge.prefab", "Popup Colosseum_Challenge/Popup_Bound/Button_Rank", "콜로세움 랭킹" },
        { "Assets/Prefab/UI/Event/Colosseum/Popup Colosseum_Main.prefab", "Popup Colosseum_Main/Popup_Bound/Group_Info/Group_EventElement/Button_Ranking", "콜로세움 랭킹" },
        { "Assets/Prefab/UI/Lobby/Adventure/InfinitieTower/Tab Infinitiy.prefab", "Tab Infinitiy/Popup Infinitie/Image_Main/Button_Ranking", "무한의 탑 랭킹" },
        { "Assets/Prefab/UI/Lobby/Adventure_V2/Popup AdventureV2.prefab", "Popup AdventureV2/Popup_Bound/Popup Adventure/Tab Infinitie/Popup Infinitie/Image_Main/Button_Ranking", "무한의 탑 랭킹" },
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
                if (t.GetComponent<OfflineHidden>() != null) { sb.AppendLine("이미 있음: " + PrefabTargets[i, 2] + " " + prefabPath); continue; }
                t.gameObject.AddComponent<OfflineHidden>();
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
