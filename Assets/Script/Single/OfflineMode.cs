/// <summary>
/// 스팀판(오프라인 PC 패키지) 스위치. 서버(뒤끝)를 부르던 곳은 이 값을 보고 건너뛴다(docs/steam/PLAN.md 1단계).
/// 온라인 기능 코드를 지우는 1-5, SDK를 지우는 1-6이 끝나면 이 검사와 클래스도 같이 지운다.
/// </summary>
public static class OfflineMode
{
    // const로 두면 그 뒤 코드가 '도달할 수 없는 코드' 경고를 내서 속성으로 둔다.
    public static bool Enabled => true;
}
