using System.Collections.Generic;

/// <summary>
/// 유닛 조각 아이템. 보상으로 받으면 아이템 수 대신 그 유닛의 조각(UserNemoDB 진급 조각)이 늘어난다.
/// 중복 유닛 지급(아이템 1000~1999)은 등급별로 정해진 조각만 주므로(nemo_piece.csv), 조각 수를 정확히 주려면 이 아이템을 쓴다.
/// 아이템 정보·아이콘은 itemdata.csv와 주소 Item/{id}에 따로 등록한다.
/// </summary>
public static class NemoPieceItem
{
    private static readonly Dictionary<int, int> itemToNemo = new Dictionary<int, int>
    {
        { 186, 1047 }, // 검투사 조각 (검투사 패스, docs/events/gladiator_pass.md)
    };

    public static bool TryGetNemoId(int itemId, out int nemoId) => itemToNemo.TryGetValue(itemId, out nemoId);
}
