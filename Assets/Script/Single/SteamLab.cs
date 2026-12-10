using System.Collections.Generic;
using OutGameValueType = OutGameValueDatabase.OutGameValueType;

// 스팀판 연구소(docs/steam/PLAN.md 2-9, 설계 "연구소 12노드"). 표는 Assets/Table/Lab/steam_lab_tree_info.csv,
// 레벨은 SteamMetaDB.labLevels, 비용은 원정 훈장. 화면은 기존 연구소(LabTree · LabTreeNode · LabTreeUpgradeUI)를 그대로 쓴다.
// 라이브 연구소는 OutGameValueDatabase로 값을 넣었지만, 스팀 모드는 그 DB를 막아 두었으므로 여기서 직접 합한다.
// 노드 타입의 스팀 뜻: AddGold = 원정 훈장 +%, BlessingCountUp = 축복 선택지 +1, ShopRefreshCount = 판당 보상 재설정 +1,
// DockBoxRarityUp = 출발 선물 선택지 +1(새 enum 값을 넣으면 GM 덤프 줄이 늘어서 남는 타입을 빌려 씀).
public static class SteamLab
{
    public const string TABLE = "Table/steam_lab_tree_info";

    /// <summary>그 타입 노드들의 현재 레벨 값 합(값은 누적값이라 레벨의 값만 더한다).</summary>
    public static float Value(OutGameValueType type)
    {
        if (!SteamMode.Enabled || !DatabaseCenter.IsRegistered(typeof(SteamMetaDB)) || !DatabaseCenter.IsRegistered(typeof(LabTreeInfoDatabase))) return 0;
        var info = DatabaseCenter.Get<LabTreeInfoDatabase>();
        var meta = DatabaseCenter.Get<SteamMetaDB>();
        float sum = 0;
        foreach (int id in info.GetLapTreeIds())
        {
            var node = info.GetLabTreeInfo(id);
            if (node.outGameValueType != type) continue;
            int level = meta.GetLabLevel(id);
            if (level > 0) sum += node.GetLabTreeLevelData(level).labTreeStatValue;
        }
        return sum;
    }

    public static int IntValue(OutGameValueType type) => (int)(Value(type) + 0.001f);

    /// <summary>축복 보상 카드 id. 기본 3장, 연구소 "여러 신 믿기"면 한 장 더(목록이 모자라면 있는 만큼).</summary>
    public static int[] BlessingChoices(StageBlessing[] shuffled)
    {
        int n = System.Math.Min(shuffled.Length, 3 + IntValue(OutGameValueType.BlessingCountUp));
        if (n < 3) n = System.Math.Min(3, shuffled.Length);
        var ids = new int[n];
        for (int i = 0; i < n; i++) ids[i] = shuffled[i].Id;
        return ids;
    }

    /// <summary>유닛 능력치에 더할 %(NemoStatGetter.GetSteamHapStat).</summary>
    public static Dictionary<OutGameValueType, float> StatBonus()
    {
        var d = new Dictionary<OutGameValueType, float>();
        foreach (var t in new[] { OutGameValueType.AttackPower, OutGameValueType.MaxHp, OutGameValueType.CriticalRate,
                                  OutGameValueType.CriticalDamage, OutGameValueType.SkillDamage, OutGameValueType.AttackPowerAndMaxHP })
        {
            float v = Value(t);
            if (v != 0) d[t] = v;
        }
        return d;
    }

    /// <summary>스팀 모드에서 연구소 효과 문구(OutGameValueInfoDatabase.GetOutGameValueText). 없으면 null.</summary>
    public static string Text(OutGameValueType type, float value)
    {
        switch (type)
        {
            case OutGameValueType.AddGold: return SteamText.T("lab.medal", value);
            case OutGameValueType.BlessingCountUp: return SteamText.T("lab.blessing", value);
            case OutGameValueType.ShopRefreshCount: return SteamText.T("lab.reroll", value);
            case OutGameValueType.DockBoxRarityUp: return SteamText.T("lab.gift", value);
            default: return SteamText.Has("lab.stat." + type) ? SteamText.T("lab.stat." + type, value) : null;
        }
    }
}
