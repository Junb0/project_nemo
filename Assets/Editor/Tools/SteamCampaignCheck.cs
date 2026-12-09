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

    public static string UpdateDbCatalog()
    {
        return EditorApplication.ExecuteMenuItem("Tools/Docs/DB 목록 갱신 (docs/DB_CATALOG.md)") ? "ok" : "fail";
    }
}
