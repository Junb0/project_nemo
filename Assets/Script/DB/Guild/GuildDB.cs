using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using BackEnd;
using LitJson;
using Google.MiniJSON;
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

    public Dictionary<string, BackendReturnObject> guildInfoCache = new Dictionary<string, BackendReturnObject>();

    public GuildDB()
    {
        saveData = SaveDataManager.Instance.Get<SaveData>("GuildDB");
        myGuildData = new GuildData();
        myGuildData.isGuild = false;
        myGuildData.guildUserList = new List<GuildUser>();
        myGuildData.guildApplicantList = new List<GuildUser>();

        if (OfflineMode.Enabled) return;
        LoadGuildData();
        UpdateGuildApplicant();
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
        if (OfflineMode.Enabled) return default;
        Param param = new Param();
        param.Add("desc", myGuildData.guildDesc);
        var bro = Backend.Guild.ModifyGuildV4(param);

        if (bro.StatusCode == 428)
        {
            return false; // 길드 점검
        }
        else
        {
            Debug.Log("길드 설명 변경 완료");
            return true;
        }

    }
    public void UpdateGuildNotice()
    {
        if (OfflineMode.Enabled) return;
        Param param = new Param();
        param.Add("notice", myGuildData.guildNotice);
        Backend.Guild.ModifyGuildV4(param, (callback) =>
        {
            Debug.Log("길드 공지 변경 완료");
        });
    }
    public void UpdateGuildCutLevel()
    {
        if (OfflineMode.Enabled) return;
        Param param = new Param();
        param.Add("guildCutLevel", myGuildData.guildCutLevel);
        Backend.Guild.ModifyGuildV4(param, (callback) =>
        {
            Debug.Log("길드 점수 변경 완료");
        });
    }
    public void UpdateGuildAllRadeScore()
    {
        if (OfflineMode.Enabled) return;
        int score = 0;
        Debug.Log("길드원 점수 업데이트");
        for (int i = 0; i < myGuildData.guildUserList.Count; i++)
        {
            GuildUser user = myGuildData.guildUserList[i];
            user.guildRadeScore = GetGuildMemberScore(user.gamerIndate);
            myGuildData.guildUserList[i] = user;
            score += user.guildRadeScore;
        }
        Debug.Log(score);
        Param param = new Param();
        param.Add("guildRadeScore", score);
        myGuildData.guildRadeScore = score;
        Backend.Guild.ModifyGuildV4(param, (callback) =>
        {
            myGuildData.guildRadeScore = score;
        });

        RankDB rankDB = DatabaseCenter.Get<RankDB>();
        rankDB.SaveGuildRank(score);
        ProgressAdd();
    }
    public int GetGuildMemberScore(string indate)
    {
        if (OfflineMode.Enabled) return default;
        var bro = Backend.URank.User.GetUserRank("019746bf-f069-7d9f-8ef1-89cf9f5fbfe4",indate);//019746bf-f069-7d9f-8ef1-89cf9f5fbfe4 // %206bd250-75cc-11ef-ac38-d51fa9691fa7
        if (bro.IsSuccess())
        {
            if (bro.Rows().Count == 0)
            {
                return 0;
            }
            Debug.Log("점수 : " + int.Parse(bro.Rows()[0]["score"]["N"].ToString()) + " 인덱스 : " + indate);
            if (indate == Backend.UserInDate)
            {
                myGuildData.myGuildRadeScore = int.Parse(bro.Rows()[0]["score"]["N"].ToString());
            }
            return int.Parse(bro.Rows()[0]["score"]["N"].ToString());
        }
        else
        {
            return 0;
        }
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
    public BackendReturnObject GetGuildDataByIndate(string guildIndate)
    {
        if (OfflineMode.Enabled) return default;
        GetGuildInfoV3Use();
        if (guildInfoCache.TryGetValue(guildIndate, out var cachedData))
        {
            if (guildIndate != myGuildData.guildIndate && cachedData.IsSuccess())
            {
                return cachedData;
            }
        }
        var bro = Backend.Guild.GetGuildInfoV3(guildIndate);
        guildInfoCache[guildIndate] = bro;
        return bro;
    }
    public void LoadGuildData(UnityAction action = null)
    {
        if (OfflineMode.Enabled) return;
        Debug.Log("길드 데이터 로드");
        GetMyGuildInfoV3Use();
        SendQueue.Enqueue(Backend.Guild.GetMyGuildInfoV3, (bro) =>
        {
            Debug.Log("길드 데이터 로드 완료");
            if (bro.IsSuccess() == false)
            {
                Debug.Log(bro.GetErrorCode());
                if (bro.GetErrorCode() == " PreconditionFailed")
                {
                    myGuildData.isGuild = false;
                    if (action != null)
                    {
                        action?.Invoke();
                    }
                }
                ProgressAdd();
                return;
            }
            JsonData jsonData = bro.GetReturnValuetoJSON();

            if (jsonData == null)
            {
                ProgressAdd();
                return;
            }
            myGuildData.isGuild = true;
            myGuildData.guildName = jsonData["guild"]["guildName"]["S"].ToString();
            myGuildData.guildIndate = jsonData["guild"]["inDate"]["S"].ToString();
            myGuildData.guildMasterNickname = jsonData["guild"]["masterNickname"]["S"].ToString();
            myGuildData.guildMasterIndate = jsonData["guild"]["masterInDate"]["S"].ToString();
            myGuildData.guildMemberCount = int.Parse(jsonData["guild"]["memberCount"]["N"].ToString());
            myGuildData.myGuildRadeScore = -1;
            myGuildData.guildRadeRank = -1;
            try
            {
                myGuildData.guildCutLevel = int.Parse(jsonData["guild"]["guildCutLevel"]["N"].ToString());
            }
            catch
            {
                myGuildData.guildCutLevel = 0;
            }
            try
            {
                myGuildData.guildDesc = jsonData["guild"]["desc"]["S"].ToString();
            }
            catch
            {
                myGuildData.guildDesc = "길드에 오신걸 환영합니다.";
            }
            try
            {
                myGuildData.guildNotice = jsonData["guild"]["notice"]["S"].ToString();
            }
            catch
            {
                myGuildData.guildNotice = "길드 공지사항이 없습니다.";
            }
            try
            {
                myGuildData.guildAutoJoin = bool.Parse(jsonData["guild"]["_immediateRegistration"]["BOOL"].ToString());
            }
            catch
            {
                myGuildData.guildAutoJoin = true;
            }
            ProgressAdd();
            UpdateGuildMember(action);
            OnMyGuildDataLoad.OnNext(Unit.Default);

        });
    }

    public void UpdateGuildMember(UnityAction action = null)
    {
        if (OfflineMode.Enabled) return;
        GetGuildMemberListV3Use();
        SendQueue.Enqueue(Backend.Guild.GetGuildMemberListV3, myGuildData.guildIndate, bro =>
        {
            if (bro.IsSuccess() == false)
            {
                ProgressAdd();
                return;
            }
            JsonData jsonData = bro.GetReturnValuetoJSON();
            myGuildData.guildUserList.Clear();
            for (int i = 0; i < jsonData["rows"].Count; i++)
            {
                GuildUser guildUser = new GuildUser();
                guildUser.userNickname = jsonData["rows"][i]["nickname"]["S"].ToString();
                guildUser.userIndate = jsonData["rows"][i]["inDate"]["S"].ToString();
                guildUser.userPosition = jsonData["rows"][i]["position"]["S"].ToString();
                guildUser.userLastLogin = jsonData["rows"][i]["lastLogin"]["S"].ToString();
                guildUser.gamerIndate = jsonData["rows"][i]["gamerInDate"]["S"].ToString();
                guildUser.guildRadeScore = -1;

                myGuildData.guildUserList.Add(guildUser);
                if (guildUser.userNickname == Backend.UserNickName)
                {
                    myGuildUser = guildUser;
                }
            }
            if (action != null)
            {
                action?.Invoke();
            }
            OnGuildMemberUpdate.OnNext(Unit.Default);
            ProgressAdd();
            UpdateGuildAllRadeScore();
        });
    }

    public void UpdateGuildApplicant(System.Action action = null)
    {
        if (OfflineMode.Enabled) return;
        SendQueue.Enqueue(Backend.Guild.GetApplicantsV3,bro =>
        {
            if (bro.IsSuccess() == false)
            {
                ProgressAdd();
                return;
            }
            JsonData jsonData = bro.GetReturnValuetoJSON();
            myGuildData.guildApplicantList.Clear();
            for (int i = 0; i < jsonData["rows"].Count; i++)
            {
                GuildUser guildUser = new GuildUser();
                guildUser.userNickname = jsonData["rows"][i]["nickname"]["S"].ToString();
                guildUser.userIndate = jsonData["rows"][i]["inDate"]["S"].ToString();
                guildUser.userLastLogin = null;
                guildUser.gamerIndate = jsonData["rows"][i]["inDate"]["S"].ToString();
                guildUser.guildRadeScore = -1;

                myGuildData.guildApplicantList.Add(guildUser);
            }
            ProgressAdd();
            if (action != null)
            {
                action?.Invoke();
            }
        });
    }

    public override void Load()
    {
        
    }

    public override void Save()
    {
        
    }
}
