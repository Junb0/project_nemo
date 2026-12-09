/// <summary>
/// 뒤끝 게임 로그(`Backend.GameLog.InsertLogV2`) 대신 부르는 자리. 스팀판은 서버 로그를 남기지 않는다(docs/steam/PLAN.md 1-4).
/// 호출 61곳의 로그 이름과 파라미터는 그대로 두었다. 뒤끝 SDK를 지울 때(1-6) 파라미터 타입(Param)과 함께 정리한다.
/// </summary>
public static class OfflineGameLog
{
    public static void InsertLogV2(string logType, object param)
    {
    }
}
