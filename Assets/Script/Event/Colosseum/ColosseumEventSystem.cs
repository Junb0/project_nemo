using System;
using System.Collections.Generic;
using System.Linq;
using BackEnd;
using UniRx;
using UnityEngine;

/// <summary>
/// 차원 콜로세움 이벤트의 로비 쪽 기능 묶음(SystemSceneInstaller.BindGameEvent에서 한 번 만든다). 기획은 docs/events/boss_rush.md 보상 장.
/// - 점수 달성 보상: SMEventRankScoreRewardSystem(표 Table/sm_rank_reward1200 = colosseum_score_reward.csv), 점수는 ColosseumRecord 최고 기록.
/// - 일일 퀘스트·도전 미션: SMEventQuestSystem(event_daily_quest_colosseum / event_mission_colosseum, 미션 종류 Colosseum_*).
/// - 출석 21일: 이벤트 기간 중 날짜가 바뀌어 허브를 열거나 로그인하면 하루가 오른다(기간 밖 날짜는 세지 않음).
/// - 패스 18단계: 레벨 = 플레이한 날 수(그날 첫 판을 끝내면 +1). ColosseumPass.
/// 상점은 공용 상점 표(shop_item_data.csv 그룹 COIN_SHOP_GROUP_ID)를 쓰므로 여기 없다.
/// </summary>
public class ColosseumEventSystem
{
    public const int COIN_ID = 124; // 차원의 코인(어나더 월드 코인 재사용, 이벤트 시작 때 이전 잔액을 0으로)
    public const int COIN_SHOP_GROUP_ID = 1200;
    private const int SCORE_REWARD_ID = 1200;
    private const int SAVE_VERSION = 1;
    private const string SAVE_KEY = "ColosseumEvent";
    public const string ATTENDANCE_RED_DOT = "Colosseum/Attendance";

    [Serializable]
    public class SaveData
    {
        public string lastAttendDate = "";
        public int attendDay;
        public int claimedAttendDay;
        public string lastPlayDate = "";
        public int playDays;
        public bool coinReset; // 차원의 코인 이전 잔액을 비웠는지(EnsureCoinReset)
    }

    [Serializable]
    public class AttendanceReward
    {
        [CSVColumn] public int day;
        [CSVColumn] public int reward_id;
        [CSVColumn] public int reward_amount;
        [CSVColumn] public int reward_2_id = 0;
        [CSVColumn] public int reward_2_amount;
    }

    public SMEventRankScoreRewardSystem ScoreReward { get; }
    public SMEventQuestSystem Quest { get; }
    public ColosseumPass Pass { get; }
    public IReadOnlyList<AttendanceReward> AttendanceRewards => attendanceRewards;
    public SaveData Data => saveData;
    public Subject<Unit> OnChanged { get; } = new Subject<Unit>();

    private readonly SaveData saveData;
    private readonly List<AttendanceReward> attendanceRewards;

    public ColosseumEventSystem(MissionFactory missionFactory, PeriodicResetHandler periodicResetHandler, Pass.Factory passFactory)
    {
        saveData = SaveDataManager.Instance.Get<SaveData>(SAVE_KEY + SAVE_VERSION);
        EnsureCoinReset();
        attendanceRewards = TableManager.Get<AttendanceReward>("Table/colosseum_attendance").OrderBy(x => x.day).ToList();

        ScoreReward = new SMEventRankScoreRewardSystem(SCORE_REWARD_ID, SAVE_VERSION);
        ScoreReward.SetScore(ColosseumRecord.Data.bestScore);
        ColosseumRecord.OnBestChanged.Subscribe(score => ScoreReward.SetScore(score));

        Quest = new SMEventQuestSystem(ColosseumConfig.EVENT_ID, COIN_ID, missionFactory, periodicResetHandler,
            "Table/event_daily_quest_colosseum", "Table/event_mission_colosseum",
            "ColosseumQuest" + SAVE_VERSION + "_", "ColosseumDailyQuest" + SAVE_VERSION, "Colosseum/Quest/");

        Pass = new ColosseumPass(passFactory, SAVE_VERSION);
        Pass.SetPlayDays(saveData.playDays);

        ColosseumRecord.OnPlayFinished.Subscribe(OnPlayFinished);
        // 기간 중이면 로그인만으로도 그날 출석을 센다(허브를 열 때도 다시 확인).
        CheckAttendance();
    }

    /// <summary>
    /// 코인은 끝난 어나더 월드 이벤트의 '차원의 코인'(124)을 다시 쓴다. 이벤트 기간에 처음 들어올 때 예전 잔액을 0으로 만든다(유저당 한 번).
    /// 로그인과 허브 열기에서 부른다(로그인 뒤 자정에 기간이 시작돼도 허브를 열 때 비운다).
    /// </summary>
    public void EnsureCoinReset()
    {
        if (saveData.coinReset || !ColosseumRecord.IsEventActive) return;
        DatabaseCenter.Get<ItemsDB>().SetItem(COIN_ID, 0);
        saveData.coinReset = true;
        SaveDataManager.Instance.Save();
    }

    private static string Today => BackEndManager.Instance.GetCurrentServerTime().ToString("yyyyMMdd");

    /// <summary>기간 중이고 오늘 처음이면 출석 일수를 올린다. 로그인과 허브 열기에서 부른다.</summary>
    public void CheckAttendance()
    {
        if (!ColosseumRecord.IsEventActive) return;
        string today = Today;
        if (saveData.lastAttendDate == today) return;
        saveData.lastAttendDate = today;
        saveData.attendDay = Mathf.Min(saveData.attendDay + 1, attendanceRewards.Count);
        SaveDataManager.Instance.Save();
        RefreshRedDot();
        OnChanged.OnNext(Unit.Default);
    }

    public bool IsAttendanceClaimable(int day) => day <= saveData.attendDay && day > saveData.claimedAttendDay;
    public bool IsAttendanceClaimed(int day) => day <= saveData.claimedAttendDay;

    /// <summary>받을 수 있는 출석 보상을 모두 받는다.</summary>
    public List<ItemArgs> ClaimAttendance()
    {
        var items = new List<ItemArgs>();
        var days = new List<int>();
        foreach (var reward in attendanceRewards)
        {
            if (!IsAttendanceClaimable(reward.day)) continue;
            items.Add(new ItemArgs(reward.reward_id, reward.reward_amount));
            if (reward.reward_2_id != 0) items.Add(new ItemArgs(reward.reward_2_id, reward.reward_2_amount));
            days.Add(reward.day);
        }
        if (items.Count == 0) return items;
        DatabaseCenter.Get<ItemsDB>().AddItem(items);
        saveData.claimedAttendDay = saveData.attendDay;
        SaveDataManager.Instance.Save();
        RefreshRedDot();
        OnChanged.OnNext(Unit.Default);

        Param param = new Param();
        foreach (var day in days) param.Add("day_" + day, true);
        Backend.GameLog.InsertLogV2("ColosseumAttendance", param);
        return items;
    }

    private void RefreshRedDot()
    {
        if (saveData.attendDay > saveData.claimedAttendDay) RedDotController.ActiveRedDot(ATTENDANCE_RED_DOT);
        else RedDotController.DisableRedDot(ATTENDANCE_RED_DOT);
    }

    /// <summary>허브를 열 때: 출석 확인과 '방문' 퀘스트.</summary>
    public void OnHubOpened()
    {
        EnsureCoinReset();
        CheckAttendance();
        if (ColosseumRecord.IsEventActive)
        {
            EventBroadcaster.Broadcast(new FlowDot.Events.MissionEvent(MissionType.Colosseum_visit, 1));
        }
    }

    private void OnPlayFinished((int score, int kills, int lap) result)
    {
        EventBroadcaster.Broadcast(new FlowDot.Events.MissionEvent(MissionType.Colosseum_play, 1));
        EventBroadcaster.Broadcast(new FlowDot.Events.MissionEvent(MissionType.Colosseum_kills_one_run, result.kills));
        EventBroadcaster.Broadcast(new FlowDot.Events.MissionEvent(MissionType.Colosseum_lap, result.lap + 1));

        string today = Today;
        if (saveData.lastPlayDate != today)
        {
            saveData.lastPlayDate = today;
            saveData.playDays++;
            SaveDataManager.Instance.Save();
            Pass.SetPlayDays(saveData.playDays);
            EventBroadcaster.Broadcast(new FlowDot.Events.MissionEvent(MissionType.Colosseum_play_days, 1));
        }
        OnChanged.OnNext(Unit.Default);
    }
}
