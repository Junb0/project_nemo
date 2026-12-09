using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Linq;
using System.Numerics;
using CodeStage.AntiCheat.ObscuredTypes;

[DatabaseDependency(typeof(NemoInfoDatabase), typeof(ItemsDB))]
public class UserNemoDB : WritableDatabase, IDatabaseLoad
{
    public class SaveData
    {
        public Dictionary<int, NemoData> nemoDataDic = new Dictionary<int, NemoData>();
    }

    [System.Serializable]
    public class NemoData
    {
        public int id;
        public ObscuredInt level = 0;
        public ObscuredBigInteger exp = 0;
        public ObscuredInt piece = 0;
        public ObscuredInt addGrade = 0;

        public NemoData(int id)
        {
            this.id = id;
            level = 0;
            exp = 0;
            piece = 0;
            addGrade = 0;
        }
    }

    public static int MAX_LEVEL = 100;
    public static int MAX_GRADE = 10;

    private SaveData saveData;

    public Subject<int> OnAddNemo = new Subject<int>();
    public Subject<int> OnRemoveNemo = new Subject<int>();
    public Subject<int> OnNemoPeiceChanged = new Subject<int>();

    public Subject<int> OnChangeLevelData = new Subject<int>();
    public Subject<int> OnChangeExpData = new Subject<int>();
    public Subject<int> OnChangeGradeData = new Subject<int>();

    public Subject<Unit> OnTaskDone => new Subject<Unit>();
    private float progress = 0;
    public float Progress
    {
        get{ return progress; }
        set{ progress = value; }
    }

    private System.IDisposable redDotCallDispose = null;

    public static string NemoLevelUpRedDot = "NemoLevelUp/";

    public UserNemoDB()
    {
        saveData = SaveDataManager.Instance.Get<SaveData>("UserNemoDB");

        NemoInfoDatabase nemoInfoDB = DatabaseCenter.Get<NemoInfoDatabase>();

        if(saveData.nemoDataDic.Count == 0)
        {
            foreach(var nemoInfo in nemoInfoDB.GetNemoInfoDatas())
            {
                saveData.nemoDataDic.Add(nemoInfo.id, new NemoData(nemoInfo.id));
                if(saveData.nemoDataDic[nemoInfo.id].level >= MAX_LEVEL)
                {
                    saveData.nemoDataDic[nemoInfo.id].level = MAX_LEVEL;
                }
            }
            GetNemo(1001);
            GetNemo(1002);
            GetNemo(1008);
            GetNemo(1024);
            GetNemo(1025);
        }
        else
        {
            var nemoInfos = nemoInfoDB.GetNemoInfoDatas();
            foreach(var nemoInfo in nemoInfos)
            {
                if(!saveData.nemoDataDic.ContainsKey(nemoInfo.id))
                {
                    saveData.nemoDataDic.Add(nemoInfo.id, new NemoData(nemoInfo.id));
                }
                if(saveData.nemoDataDic[nemoInfo.id].level >= MAX_LEVEL)
                {
                    saveData.nemoDataDic[nemoInfo.id].level = MAX_LEVEL;
                }
            }
        }

        TryRestoreRedDot();

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        itemsDB.OnChangedItemValue.Subscribe(id =>
        {
            if(id == 14 || id == 15 || id == 17)
            {
                TryRestoreRedDot();
            }
        });
    }

    
    public NemoData GetNemoData(int key)
    {
        NemoInfoDatabase nemoInfoDB = DatabaseCenter.Get<NemoInfoDatabase>();

        if(nemoInfoDB.HasNemoInGame(key))
        {
            if(!saveData.nemoDataDic.ContainsKey(key))
            {
                saveData.nemoDataDic.Add(key, new NemoData(key));
            }
        }

        return saveData.nemoDataDic[key];
    }

    public int GetNemoResultGrade(int id)
    {
        NemoInfoDatabase nemoInfoDB = DatabaseCenter.Get<NemoInfoDatabase>();
        NemoInfoDatabase.NemoInfoData nemoInfo = nemoInfoDB.GetNemoInfo(id);

        return nemoInfo.grade + saveData.nemoDataDic[id].addGrade;
    }

    public int GetNemoPiece(int id)
    {
        return saveData.nemoDataDic[id].piece;
    }

    public int[] GetHasNemoIds()
    {
        return saveData.nemoDataDic.Where(x => HasNemo(x.Key)).Select(x => x.Key).ToArray();
    }

    public void AddPeice(int id, int peice)
    {
        saveData.nemoDataDic[id].piece += peice;

        OnNemoPeiceChanged.OnNext(id);
    }

    public void SetPeice(int id, int peice)
    {
        saveData.nemoDataDic[id].piece = peice;

        OnNemoPeiceChanged.OnNext(id);
    }

    public void GetNemo(int id)
    {
        if(saveData.nemoDataDic[id].level >= 1)
        {
            NemoPieceInfoDatabase nemoPieceInfoDB = DatabaseCenter.Get<NemoPieceInfoDatabase>();
            NemoInfoDatabase nemoInfoDB = DatabaseCenter.Get<NemoInfoDatabase>();
            int grade = nemoInfoDB.GetNemoInfo(id).grade;
            int pieceCount = nemoPieceInfoDB.GetPieceCount(grade);
            AddPeice(id, pieceCount);
            return;
        }
        saveData.nemoDataDic[id].level = 1;

        OnAddNemo.OnNext(id);
        OnChangeLevelData.OnNext(id);
    }

    public void SetExp(int id, BigInteger exp)
    {
        saveData.nemoDataDic[id].exp = exp;

        if(MAX_LEVEL <= saveData.nemoDataDic[id].level)
        {
            saveData.nemoDataDic[id].exp = 0;
        }

        OnChangeExpData.OnNext(id);
    }

    public void SetLevel(int id, int level)
    {
        saveData.nemoDataDic[id].level = level;

        if(saveData.nemoDataDic[id].level >= MAX_LEVEL)
        {
            saveData.nemoDataDic[id].level = MAX_LEVEL;
        }

        OnChangeLevelData.OnNext(id);
    }

    public void AddNemoExp(int id, int exp)
    {
        NemoInfoDatabase nemoInfoDB = DatabaseCenter.Get<NemoInfoDatabase>();
        saveData.nemoDataDic[id].exp += exp;
        int tempLevel = saveData.nemoDataDic[id].level;
        BigInteger tempExp = saveData.nemoDataDic[id].exp;

        if(MAX_LEVEL <= tempLevel)
        {
            saveData.nemoDataDic[id].exp = 0;
            return;
        }

        if (nemoInfoDB.ValidateLevelUp(ref tempLevel, ref tempExp))
        {
            saveData.nemoDataDic[id].exp = tempExp;
            saveData.nemoDataDic[id].level = tempLevel;
            // OnAddNemo.OnNext(id);
            OnChangeLevelData.OnNext(id);
        }
    }

    public int GetLeftExp(int id)
    {
        NemoInfoDatabase nemoInfoDB = DatabaseCenter.Get<NemoInfoDatabase>();
        NemoInfoDatabase.NemoInfoData nemoInfo = nemoInfoDB.GetNemoInfo(id);

        return nemoInfoDB.GetRequireExp(saveData.nemoDataDic[id].level) - (int)saveData.nemoDataDic[id].exp;
    }

    public int GetNowExp(int id)
    {
        return (int)saveData.nemoDataDic[id].exp;
    }

    public bool HasNemo(int id)
    {
        if (SteamMode.Enabled) return saveData.nemoDataDic.ContainsKey(id) && SteamCampaign.IsUnlocked(id); // 스팀판: 캠페인 해금(docs/steam/PLAN.md 2-9)
        if(!saveData.nemoDataDic.ContainsKey(id))
        {
            return false;
        }

        if(saveData.nemoDataDic[id].level <= 0)
        {
            return false;
        }

        return true;
    }
    public int GetHasNemoCount()
    {
        return saveData.nemoDataDic.Count(x => HasNemo(x.Key));
    }

    public bool IsCanGradeUp(int id)
    {
        NemoInfoDatabase nemoInfoDB = DatabaseCenter.Get<NemoInfoDatabase>();
        NemoInfoDatabase.NemoInfoData nemoInfo = nemoInfoDB.GetNemoInfo(id);

        if(!saveData.nemoDataDic.ContainsKey(id))
        {
            return false;
        }

        if(saveData.nemoDataDic[id].level < 1)
        {
            return false;
        }

        if(GetNemoGrade(id) >= MAX_GRADE)
        {
            return false;
        }

        int reqPiece = nemoInfoDB.GetReqPieceForGradeUp(id);
        if(saveData.nemoDataDic[id].piece < reqPiece)
        {
            int left = reqPiece - saveData.nemoDataDic[id].piece;
            // return false;
            int targetDecorationId = GetDecorationIdToGrade(GetNemoResultGrade(id));
            ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();

            BigInteger itemCount = itemsDB.GetItem(targetDecorationId).value;
            if(itemCount < left)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        return true;
    }

    public bool IsMaxLevel(int id)
    {
        NemoInfoDatabase nemoInfoDB = DatabaseCenter.Get<NemoInfoDatabase>();
        NemoInfoDatabase.NemoInfoData nemoInfo = nemoInfoDB.GetNemoInfo(id);

        if(saveData.nemoDataDic[id].level >= MAX_LEVEL)
        {
            return true;
        }

        return false;
    }

    public bool IsMaxGrade(int id)
    {
        NemoInfoDatabase nemoInfoDB = DatabaseCenter.Get<NemoInfoDatabase>();
        NemoInfoDatabase.NemoInfoData nemoInfo = nemoInfoDB.GetNemoInfo(id);

        if(GetNemoGrade(id) >= MAX_GRADE)
        {
            return true;
        }

        return false;
    }

    public void AddGrade(int id)
    {
        if(GetNemoGrade(id) >= MAX_GRADE)
        {
            return;
        }

        saveData.nemoDataDic[id].addGrade++;
        
        OfflineGameLog.InsertLogV2("nemo_grade_up", new Param()
        {
            { "nemo_id", id },
            { "new_grade", (int)saveData.nemoDataDic[id].addGrade }
        });
        
        OnChangeGradeData.OnNext(id);
    }

    public void DownGrade(int id)
    {
        if(GetNemoGrade(id) <= 1)
        {
            return;
        }

        saveData.nemoDataDic[id].addGrade--;

        OnChangeGradeData.OnNext(id);
    }

    public void ResetGrade(int id)
    {
        saveData.nemoDataDic[id].addGrade = 0;

        OnChangeGradeData.OnNext(id);
    }

    public int GetNemoGrade(int id)
    {
        NemoInfoDatabase nemoInfoDB = DatabaseCenter.Get<NemoInfoDatabase>();
        NemoInfoDatabase.NemoInfoData nemoInfo = nemoInfoDB.GetNemoInfo(id);

        if (SteamMode.Enabled) return SteamMeta.SkillGrade(id); // 스팀판: 숙련 1~3 → 등급 3~5(스킬 계수 a~c)
        if(!saveData.nemoDataDic.ContainsKey(id))
        {
            return nemoInfo.grade;
        }
        return nemoInfo.grade + saveData.nemoDataDic[id].addGrade;
    }

    public void SetAddGrade(int id, int addGrade)
    {
        saveData.nemoDataDic[id].addGrade = addGrade;
    }

    public int GetMaxPower()
    {
        int maxPower = 0;
        foreach(var nemoData in saveData.nemoDataDic)
        {
            int p = NemoStatGetter.GetTotalPower(nemoData.Key);
            if(p >= maxPower)
            {
                maxPower = p;
            }
        }

        return maxPower;
    }

    public ItemArgs GetTargetDecoItem(int nemoId)
    {
        NemoInfoDatabase nemoInfoDB = DatabaseCenter.Get<NemoInfoDatabase>();
        int grade = GetNemoResultGrade(nemoId);
        int decorationId = GetDecorationIdToGrade(grade);
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        ItemArgs itemArgs = new ItemArgs(decorationId, itemsDB.GetItem(decorationId).value);

        return itemArgs;
    }

    public override void Load()
    {
    }

    public override void Save()
    {
        
    }

    public bool IsCanLevelUp(int nemoId)
    {
        int specialUseCount = 0;
        int normalUseCount = 0;
        int defaultUseCount = 0;

        int reqExp = GetLeftExp(nemoId);
        int calculateExp = reqExp;

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();

        BigInteger specialCount = itemsDB.GetItem(15).value; // exp500
        BigInteger normalCount = itemsDB.GetItem(14).value; // exp100
        BigInteger defaultCount = itemsDB.GetItem(17).value; // exp10

        BigInteger totalExp = specialCount * 500 + normalCount * 100 + defaultCount * 10;
        
        if(totalExp < reqExp)
        {
            return false;
        }
        else
        {
            return !IsMaxLevel(nemoId);
        }

        // while(calculateExp > 0)
        // {
        //     if(defaultCount > 0)
        //     {
        //         calculateExp -= 10;
        //         defaultUseCount++;
        //         defaultCount--;
        //     }
        //     else if(normalCount > 0)
        //     {
        //         calculateExp -= 100;
        //         normalUseCount++;
        //         normalCount--;
        //     }
        //     else if(specialCount > 0)
        //     {
        //         calculateExp -= 500;
        //         specialUseCount++;
        //         specialCount--;
        //     }
        //     else
        //     {
        //         break;
        //     }
        // }

        // if(calculateExp > 0)
        // {
        //     return false;
        // }

        // bool hasTicket = true;
        // hasTicket = hasTicket && itemsDB.GetItem(14).value >= normalUseCount;
        // hasTicket = hasTicket && itemsDB.GetItem(15).value >= specialUseCount;
        // hasTicket = hasTicket && itemsDB.GetItem(17).value >= defaultUseCount;

        // if(hasTicket)
        // {
        //     return !IsMaxLevel(nemoId);
        // }
        // else
        // {
        //     return false;
        // }
    }

    public void TryRestoreRedDot()
    {
        if(redDotCallDispose != null)
        {
            redDotCallDispose.Dispose();
            redDotCallDispose = null;
        }

        redDotCallDispose = Observable.Timer(System.TimeSpan.FromSeconds(0.01f)).Subscribe(_ =>
        {
            RestoreRedDot();
            redDotCallDispose.Dispose();
            redDotCallDispose = null;
        });
    }

    public void RestoreRedDot()
    {
        foreach(var nemoData in saveData.nemoDataDic)
        {
            if(nemoData.Value.level >= 1 && !IsMaxLevel(nemoData.Key))
            {
                if(IsCanLevelUp(nemoData.Key))
                {
                    RedDotController.ActiveRedDot(NemoLevelUpRedDot + nemoData.Key);
                }
                else
                {
                    RedDotController.DisableRedDot(NemoLevelUpRedDot + nemoData.Key);
                }
            }
        }
    }

    public int GetNemoCountWithLevelOver(int level)
    {
        int result = 0;
        foreach(var nemoData in saveData.nemoDataDic)
        {
            if(nemoData.Value.level >= level)
            {
                result++;
            }
        }

        return result;
    }

    public int GetNemoCountWithGradeOver(int grade)
    {
        int result = 0;
        foreach(var nemoData in saveData.nemoDataDic)
        {
            if(HasNemo(nemoData.Key))
            {
                int nemoGrade = GetNemoResultGrade(nemoData.Key);
                if(nemoGrade >= grade)
                {
                    result++;
                }
            }
        }

        return result;
    }

    //7~10 = 1성~4성
    // [SerializeField] private TextMeshProUGUI nemoName;
    public int GetDecorationIdToGrade(int grade)
    {
        switch(grade)
        {
            case 1:
                return 7;
            case 2:
                return 8;
            case 3:
                return 9;
            case 4:
                return 10;
            case 5:
            case 6:
            case 7:
            case 8:
            case 9:
                return 27; // 고대의 별

            default:
                return 0;
        }
    }

    /// <summary>
    /// 계승되었는지 먼저 확인하여 가져옵니다. 이 메서드 아니면 죽음뿐.
    /// </summary>
    /// <param name="nemoId"></param>
    /// <returns></returns>
    public int GetLevel(int nemoId)
    {
        if (SteamMode.Enabled) return SteamMeta.BASE_LEVEL; // 스팀판: 레벨 고정(docs/steam/PLAN.md 2-9)
        NemoLevelSuccessionDB nemoLevelSuccessionDB = DatabaseCenter.Get<NemoLevelSuccessionDB>();

        if(nemoLevelSuccessionDB.HasSuccessionNemo(nemoId))
        {
            return nemoLevelSuccessionDB.GetSuccessionLevel();
        }
        else
        {
            return GetNemoData(nemoId).level;
        }
    }

    public bool IsSuccessionNemo(int nemoId)
    {
        NemoLevelSuccessionDB nemoLevelSuccessionDB = DatabaseCenter.Get<NemoLevelSuccessionDB>();
        return nemoLevelSuccessionDB.HasSuccessionNemo(nemoId);
    }

    public void DiscountPeice(int nemoId, int piceCount)
    {
        if(!saveData.nemoDataDic.ContainsKey(nemoId))
        {
            Debug.LogError("Nemo ID not found: " + nemoId);
            return;
        }

        if(saveData.nemoDataDic[nemoId].piece < piceCount)
        {
            Debug.LogError("Not enough pieces to discount for Nemo ID: " + nemoId);
            return;
        }

        saveData.nemoDataDic[nemoId].piece -= piceCount;

        OnNemoPeiceChanged.OnNext(nemoId);
    }
}
