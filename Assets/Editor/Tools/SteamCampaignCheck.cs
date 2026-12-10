using Newtonsoft.Json;
using UnityEditor;

/// <summary>
/// 스팀판 2-7: 캠페인 진행 세이브(SteamCampaignDB.SaveData)가 JSON으로 왕복하는지 본다. fixture에는 이 키가 없어 GM 세이브 왕복이 다루지 않는다.
/// 셸: tools/editor_cmd.sh "run SteamCampaignCheck.RoundTrip"
/// </summary>
public static class SteamCampaignCheck
{
    public static string RoundTrip()
    {
        var data = new SteamCampaignDB.SaveData();
        data.runs.Add(new SteamCampaignDB.RunRecord { run = 1, tries = 3, clears = 1, bestWave = 12, firstClearUnix = 1797000000 });
        data.runs.Add(new SteamCampaignDB.RunRecord { run = 2, tries = 1, clears = 0, bestWave = 7 });
        string json = JsonConvert.SerializeObject(data);
        var back = JsonConvert.DeserializeObject<SteamCampaignDB.SaveData>(json);
        string again = JsonConvert.SerializeObject(back);
        var empty = JsonConvert.DeserializeObject<SteamCampaignDB.SaveData>("{}");
        bool ok = json == again && empty.runs != null && empty.version == 1;
        return (ok ? "ok " : "FAIL ") + json;
    }

    /// <summary>스팀 연구소 표를 Addressables에 "Table/steam_lab_tree_info"로 등록한다(한 번).</summary>
    public static string RegisterSteamLabTable()
    {
        var settings = UnityEditor.AddressableAssets.AddressableAssetSettingsDefaultObject.Settings;
        string guid = AssetDatabase.AssetPathToGUID("Assets/Table/Lab/steam_lab_tree_info.csv");
        var lab = settings.FindAssetEntry(AssetDatabase.AssetPathToGUID("Assets/Table/Lab/lab_tree_info.csv"));
        var entry = settings.CreateOrMoveEntry(guid, lab.parentGroup);
        entry.address = SteamLab.TABLE;
        settings.SetDirty(UnityEditor.AddressableAssets.Settings.AddressableAssetSettings.ModificationEvent.EntryMoved, entry, true);
        AssetDatabase.SaveAssets();
        return "ok " + entry.address + " in " + lab.parentGroup.Name;
    }

    /// <summary>연구소 12노드 표 합계와 노드를 모두 올렸을 때 파이터(1001) 능력치. 세이브는 바꾸지 않고 되돌린다(플레이 중에만).</summary>
    public static string PlayLabMaxStat()
    {
        try { return LabMaxStatCore(); } catch (System.Exception e) { return e.ToString().Split('\n')[0] + " @ " + e.StackTrace?.Split('\n')[0]; }
    }

    private static string LabMaxStatCore()
    {
        if (!UnityEngine.Application.isPlaying) return "play mode needed";
        var info = DatabaseCenter.Get<LabTreeInfoDatabase>();
        var meta = DatabaseCenter.Get<SteamMetaDB>();
        int cost = 0; var before = new System.Collections.Generic.Dictionary<int, int>();
        var s0 = NemoStatGetter.GetNemoHapStat(1001);
        foreach (int id in info.GetLapTreeIds())
        {
            var n = info.GetLabTreeInfo(id);
            for (int l = 1; l <= n.labTreeMaxLevel; l++) cost += n.GetLabTreeLevelData(l).labTreeCost;
            before[id] = meta.GetLabLevel(id);
            meta.SetLabLevel(id, n.labTreeMaxLevel);
        }
        var s1 = NemoStatGetter.GetNemoHapStat(1001);
        string r = $"nodes {info.GetLapTreeIds().Length} cost {cost} | 1001 att {s0.damage:F1}->{s1.damage:F1} hp {s0.hp:F0}->{s1.hp:F0} crit {s0.criticalChance}->{s1.criticalChance} critDmg {s0.criticalDamage}->{s1.criticalDamage} skill {s0.skillDamage[0]}->{s1.skillDamage[0]}"
            + $" | medal% {SteamLab.Value(OutGameValueDatabase.OutGameValueType.AddGold)} bless+{SteamLab.Value(OutGameValueDatabase.OutGameValueType.BlessingCountUp)} reroll+{SteamLab.Value(OutGameValueDatabase.OutGameValueType.ShopRefreshCount)} gift+{SteamLab.Value(OutGameValueDatabase.OutGameValueType.DockBoxRarityUp)}";
        foreach (var kv in before) meta.SetLabLevel(kv.Key, kv.Value);
        return r;
    }

    public static string UpdateDbCatalog()
    {
        return EditorApplication.ExecuteMenuItem("Tools/Docs/DB 목록 갱신 (docs/DB_CATALOG.md)") ? "ok" : "fail";
    }
}
