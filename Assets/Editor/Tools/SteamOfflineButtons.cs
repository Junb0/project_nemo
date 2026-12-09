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
