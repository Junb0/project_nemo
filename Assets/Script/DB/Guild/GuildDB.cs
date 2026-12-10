using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using UnityEngine.Events;
using CodeStage.AntiCheat.ObscuredTypes;

public class GuildDB : WritableDatabase, IDatabaseLoad
{

    [System.Serializable]
    public class SaveData
    {
        public int supportUnitId = 1001;
    }
    
    private SaveData saveData;
    public static int GetMyGuildInfoV3Count = 0;
    public static int GetGuildIndateByGuildNameV3Count = 0;
    public static int GetGuildInfoV3Count = 0;
    public static int GetGuildMemberListV3Count = 0;
    public static void GetMyGuildInfoV3Use()
    {
        GetMyGuildInfoV3Count++;
        Debug.Log("GetMyGuildInfoV3Count : " + GetMyGuildInfoV3Count);
    }
    public static void GetGuildIndateByGuildNameV3Use()
    {
        GetGuildIndateByGuildNameV3Count++;
        Debug.Log("GetGuildIndateByGuildNameV3Count : " + GetGuildIndateByGuildNameV3Count);
    }
    public static void GetGuildInfoV3Use()
    {
        GetGuildInfoV3Count++;
        Debug.Log("GetGuildInfoV3Count : " + GetGuildInfoV3Count);
    }
    public static void GetGuildMemberListV3Use()
    {
        GetGuildMemberListV3Count++;
        Debug.Log("GetGuildMemberListV3Count : " + GetGuildMemberListV3Count);
    }


    public static int GuildMemberMaxCount = 30; // 길드원 최대 인원수
    public struct GuildData
    {
        public bool isGuild;
        public string guildName;
        public string guildIndate;
        public string guildMasterNickname;
        public string guildMasterIndate;
        public int guildCutLevel;
        public int guildMemberCount;

        public string guildDesc;
        public string guildNotice;
        public bool guildAutoJoin;
        public ObscuredInt myGuildRadeScore;
        public ObscuredInt guildRadeScore;
        public int guildRadeRank;

        public List<GuildUser> guildUserList;

        public List<GuildUser> guildApplicantList;
    }   
    public struct GuildUser
    {
        public string userNickname;
        public string userIndate;
        public string gamerIndate;

        public string userLastLogin;

        public string userPosition;
        public int guildRadeScore;
    }


    public Subject<Unit> OnTaskDone => new Subject<Unit>();
    private float progress = 0;
    public float Progress
    {
        get { return progress; }
        set { progress = value; }
    }


    public GuildData myGuildData;
    public GuildUser myGuildUser;

    public readonly Subject<Unit> OnMyGuildDataLoad = new Subject<Unit>();
    public readonly Subject<int> OnChangeRadeScore = new Subject<int>();
    public readonly Subject<Unit> OnGuildMemberUpdate = new Subject<Unit>();
    public readonly Subject<Unit> OnSupportDeckChanged = new Subject<Unit>();


    public GuildDB()
    {
        saveData = SaveDataManager.Instance.Get<SaveData>("GuildDB");
        myGuildData = new GuildData();
        myGuildData.isGuild = false;
        myGuildData.guildUserList = new List<GuildUser>();
        myGuildData.guildApplicantList = new List<GuildUser>();

        // 스팀판: 오프라인이라 서버 호출을 지웠다(docs/steam/PLAN.md 1-6).
        return;
    }

    public int GetSupportDeckIndex()
    {
        return saveData.supportUnitId;
    }
    public void SetSupportDeck(int id)
    {

        saveData.supportUnitId = id;
        SaveDataManager.Instance.Save();

        OnSupportDeckChanged.OnNext(Unit.Default);
    }
    public string GetSupportDeck()
    {
        PvpDeck pvpDeck = new PvpDeck();
        pvpDeck.ids = new int[] { saveData.supportUnitId };
        pvpDeck.positions = new Vector2[] { Vector2.one*50 };
        pvpDeck.nemoList = new List<PvpDeckNemo>();
        
        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        int grade = userNemoDB.GetNemoGrade(saveData.supportUnitId);
        pvpDeck.nemoList.Add(new PvpDeckNemo()
        {
            nemoStatData = NemoStatGetter.GetNemoStatData(saveData.supportUnitId),
            skill2Active = grade >= 2,
            skill3Active = grade >= 3,
            grade = grade,
            battlePoint = NemoStatGetter.GetTotalPower(saveData.supportUnitId),
            level = 1,
            awakened = NemoAwakening.IsAwakenedId(saveData.supportUnitId)
        });
        return PvpDeckConvert.ConvertToString(pvpDeck);
    }

    
    public bool UpdateGuildDesc()
    {
        // 스팀판: 오프라인이라 서버 호출을 지웠다(docs/steam/PLAN.md 1-6).
        return default;
    }
    public void UpdateGuildNotice()
    {
        // 스팀판: 오프라인이라 서버 호출을 지웠다(docs/steam/PLAN.md 1-6).
        return;
    }
    public void UpdateGuildCutLevel()
    {
        // 스팀판: 오프라인이라 서버 호출을 지웠다(docs/steam/PLAN.md 1-6).
        return;
    }
    public void UpdateGuildAllRadeScore()
    {
        // 스팀판: 오프라인이라 서버 호출을 지웠다(docs/steam/PLAN.md 1-6).
        return;
    }
    public int GetGuildMemberScore(string indate)
    {
        // 스팀판: 오프라인이라 서버 호출을 지웠다(docs/steam/PLAN.md 1-6).
        return default;
    }
    public int GetGuildRank()
    {
        if(myGuildData.guildRadeRank != -1)
        {
            return myGuildData.guildRadeRank;
        }
        RankDB rankDB = DatabaseCenter.Get<RankDB>();
        RankDB.RankData rankData = rankDB.GetMyGuildRankData();
        if (rankData != null)
        {
            return rankData.rank;
        }
        return -1;
    }
    public void ProgressAdd()
    {

        progress++;
        Debug.Log("Progress" + progress);
        if (progress >= 4)
        {
            Progress = 1;
            OnTaskDone.OnNext(Unit.Default);
            Debug.Log("Succsess Guild DB");
        }
    }
    public void LoadGuildData(UnityAction action = null)
    {
        // 스팀판: 오프라인이라 서버 호출을 지웠다(docs/steam/PLAN.md 1-6).
        return;
    }

    public void UpdateGuildMember(UnityAction action = null)
    {
        // 스팀판: 오프라인이라 서버 호출을 지웠다(docs/steam/PLAN.md 1-6).
        return;
    }

    public void UpdateGuildApplicant(System.Action action = null)
    {
        // 스팀판: 오프라인이라 서버 호출을 지웠다(docs/steam/PLAN.md 1-6).
        return;
    }

    public override void Load()
    {
        
    }

    public override void Save()
    {
        
    }
}
