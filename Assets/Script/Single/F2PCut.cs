// 스팀판 2단계: F2P 시스템(가챠 · 상점 · 패스 · 출석 · VIP · 스태미너 · 장비 · 보물 · 마을 · 공장 · 정원 · 상자 도크 ·
// 레벨업 · 등급업 · 잠재 · 승계)을 끈다. 코드와 세이브 필드는 남기고 진입만 막는다(docs/steam/PLAN.md 2단계).
public static class F2PCut
{
    public const int STAMINA_ITEM_ID = 16;

    public static bool Enabled => true;

    /// <summary>스테이지 입장 비용. 스태미너(16)는 0, 다른 재화(입장권 · 열쇠)는 그대로.</summary>
    public static int EntryCost(int costItemId, int cost)
    {
        return Enabled && costItemId == STAMINA_ITEM_ID ? 0 : cost;
    }
}
