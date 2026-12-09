using UnityEngine;

// 스팀판: 뒤끝 계정 정보(Backend.UserNickName · UserInDate · PlayerInDate · UID)를 대신한다.
// 계정이 없어 InDate · UID는 빈 문자열이다. 닉네임은 이 PC(PlayerPrefs)에만 저장하고, 없으면 빈 문자열이다.
public static class OfflinePlayer
{
    private const string NICKNAME_KEY = "steam_nickname";

    public static string NickName => PlayerPrefs.GetString(NICKNAME_KEY, "");
    public static string UserInDate => "";
    public static string PlayerInDate => "";
    public static string UID => "";

    public static void SetNickName(string nickname)
    {
        PlayerPrefs.SetString(NICKNAME_KEY, nickname);
        PlayerPrefs.Save();
    }
}
