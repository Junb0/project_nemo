// 스팀판 메타 성장 스위치(docs/steam/PLAN.md 2-9). 켜져 있으면 아웃게임 스탯이 스팀 기준(레벨 30 고정 · 장비 없음 + 연구소 · 숙련)으로 바뀐다.
// 게임은 늘 켜져 있다. Golden Master 기본 자동 검증만 에디터에서 끄고(모바일 기준값 baseline/으로 기존 전투 코드 회귀 감시),
// 스팀 모드 자동 검증은 켠 채로 baseline_steam/과 비교한다.
public static class SteamMode
{
    public const string EDITOR_OFF_KEY = "SteamMode.Off";

    public static bool Enabled
    {
        get
        {
#if UNITY_EDITOR
            if (UnityEditor.SessionState.GetBool(EDITOR_OFF_KEY, false)) return false;
#endif
            return true;
        }
    }
}
