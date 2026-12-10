using System;
using System.Collections.Generic;

// 스팀판 캠페인 진행(세이브 키 "SteamCampaign"). 판마다 시도 · 클리어 횟수와 최고 도달 웨이브.
// 해금 유닛은 저장하지 않고 클리어 기록과 SteamCampaign.Runs 표로 계산한다(SteamCampaign.UnlockedUnits).
// 화면은 아직 없다. docs/steam/PLAN.md 2-7.
public class SteamCampaignDB : Database
{
    public const string SAVE_KEY = "SteamCampaign";

    [Serializable]
    public class RunRecord
    {
        public int run;
        public int tries;
        public int clears;
        public int bestWave;
        public long firstClearUnix;
    }

    [Serializable]
    public class SaveData
    {
        public int version = 1;
        public List<RunRecord> runs = new List<RunRecord>();
    }

    private readonly SaveData saveData;

    public SteamCampaignDB()
    {
        saveData = SaveDataManager.Instance.Get<SaveData>(SAVE_KEY);
        if (saveData.runs == null) saveData.runs = new List<RunRecord>();
    }

    public IReadOnlyList<RunRecord> Runs => saveData.runs;

    public RunRecord GetRecord(int run) => saveData.runs.Find(r => r.run == run);

    public bool IsCleared(int run)
    {
        RunRecord r = GetRecord(run);
        return r != null && r.clears > 0;
    }

    /// <summary>1판은 늘 열려 있고, 그 뒤는 앞 판을 깨면 열린다.</summary>
    public bool IsOpen(int run) => run <= 1 || IsCleared(run - 1);

    public void Record(int run, bool cleared, int waveReached)
    {
        RunRecord r = GetRecord(run);
        if (r == null)
        {
            r = new RunRecord { run = run };
            saveData.runs.Add(r);
        }
        r.tries++;
        if (waveReached > r.bestWave) r.bestWave = waveReached;
        if (cleared)
        {
            if (r.clears == 0) r.firstClearUnix = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            r.clears++;
        }
        SaveDataManager.Instance.Save();
    }
}
