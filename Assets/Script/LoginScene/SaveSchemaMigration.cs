using System.Collections.Generic;
using System.Numerics;
using Newtonsoft.Json.Linq;
using UnityEngine;

/// <summary>
/// 세이브("Player" JSON) 스키마 버전과 마이그레이션 진입점.
/// 세이브 형식을 바꿔야 할 때는 CURRENT_VERSION을 올리고 Migrate에 이전 버전 → 다음 버전 변환을 추가한다.
/// 기존 키 이름은 절대 바꾸지 않는다(docs/refactor/HANDOFF.md 4-1).
/// 버전 정보는 최상위 키 "SaveSchema" 아래 {"version": n} 객체로 저장한다. 버전이 없는 세이브는 0으로 본다.
/// </summary>
public static class SaveSchemaMigration
{
    public const string KEY = "SaveSchema";
    public const int CURRENT_VERSION = 2;

    /// <summary>로그인 후 로비에서 띄울 안내(마이그레이션이 남긴다). LobbyPrograssLoad가 보여 주고 비운다.</summary>
    public static readonly List<string> PendingNotices = new List<string>();

    // 1 → 2: 신화 장비 레벨 개편(2026-10, decisions 27). Lv80→100 골드를 줄이고 Lv101~110을 열었다.
    // 이미 레벨을 올린 장비는 예전 비용 - 새 비용만큼 골드를 돌려준다. 인덱스 i = (레벨 80 + i) → 다음 레벨 비용의 차이.
    // 값은 Assets/Table/Equipment/equipment_leveling.csv의 이전/새 equiment_upgradecost_6_1 차이(테스트가 확인).
    public static readonly long[] MythicGoldRefundPerLevel =
    {
        0, 0, 150000, 80000, 10000, 2020000, 2010000, 1990000, 5240000, 5480000,
        5700000, 9600000, 10070000, 10520000, 14830000, 17420000, 19970000, 23490000, 32970000, 42410000,
    };

    /// <summary>레벨 level인 신화 장비 하나가 돌려받을 골드.</summary>
    public static long MythicGoldRefund(int level)
    {
        long sum = 0;
        for (int l = 80; l < level && l < 100; l++) sum += MythicGoldRefundPerLevel[l - 80];
        return sum;
    }

    private static bool IsMythic(int equipmentId) => equipmentId >= 5000 && equipmentId < 6000 && equipmentId % 10 == 6;

    public static int GetVersion(JObject save)
    {
        return save?[KEY]?["version"]?.Value<int>() ?? 0;
    }

    /// <summary>클라우드에서 받은 세이브를 현재 버전으로 올린다. 게임이 키를 읽기 전에 부른다.</summary>
    public static void Migrate(JObject save)
    {
        if (save == null) return;

        int version = GetVersion(save);
        if (version > CURRENT_VERSION)
        {
            // 더 새로운 앱이 저장한 세이브. 낮추지 않고 그대로 둔다.
            Debug.LogWarning($"[SaveSchema] 세이브 버전 {version}이 앱이 아는 버전 {CURRENT_VERSION}보다 높습니다.");
            return;
        }

        // 0 → 1: 버전 필드 도입. 데이터 변환 없음.
        // 이후 변환은 여기에 순서대로 추가한다.
        if (version < 2) { RefundMythicLevelGold(save); version = 2; }

        // 변환 단계가 version 변수를 올리므로 처음 읽은 값과 비교한다.
        if (GetVersion(save) < CURRENT_VERSION) SetVersion(save, CURRENT_VERSION);
    }

    /// <summary>저장 직전에 버전 필드가 없으면 채운다(전체 삭제 후 등). 더 높은 버전은 낮추지 않는다.</summary>
    public static void EnsureVersion(JObject save)
    {
        if (save == null) return;
        if (GetVersion(save) < CURRENT_VERSION) SetVersion(save, CURRENT_VERSION);
    }

    private static void SetVersion(JObject save, int version)
    {
        save[KEY] = new JObject { ["version"] = version };
    }

    /// <summary>1 → 2: 신화 장비 레벨 개편 환급. 장비 레벨은 그대로 두고 골드(11)만 더한다.</summary>
    private static void RefundMythicLevelGold(JObject save)
    {
        if (!(save["Equipment"]?["equipmentDatas"] is JArray equipments)) return;
        long refund = 0;
        int count = 0;
        foreach (JToken equipment in equipments)
        {
            int id = equipment["equipmentId"]?.Value<int>() ?? 0;
            int level = equipment["level"]?.Value<int>() ?? 0;
            if (!IsMythic(id) || level <= 80) continue;
            long one = MythicGoldRefund(level);
            if (one <= 0) continue;
            refund += one;
            count++;
        }
        if (refund <= 0) return;

        if (!(save["ItemsDB"]?["dataDic"] is JObject items)) return;
        if (!(items["11"] is JObject gold))
        {
            gold = new JObject { ["value"] = "0" };
            items["11"] = gold;
        }
        BigInteger before = BigInteger.TryParse(gold["value"]?.ToString(), out BigInteger parsed) ? parsed : BigInteger.Zero;
        gold["value"] = (before + refund).ToString();
        PendingNotices.Add($"신화 장비 레벨 개편으로 Lv80 이후 레벨업 골드 비용이 줄었습니다.\n이미 강화한 장비 {count}개의 차액 골드 {refund:N0}을 돌려드렸습니다.");
        Debug.Log($"[SaveSchema] 신화 장비 레벨 환급: 장비 {count}개, 골드 {refund}");
    }
}
