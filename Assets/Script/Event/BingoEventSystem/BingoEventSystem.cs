using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;
using UniRx;
using UnityEngine;
using Zenject;

public class BingoEventSystem : IInitializable
{
    [System.Serializable]
    public class SaveData
    {
        public bool[] bingoStates = null;
        public bool[] rowRewards = null;
        public int waveCount = 0;
        public List<int> partternQueue = new List<int>();
        public int ticketBuyCount = 0;
        public bool isEnd = false;
        public int vers = 0;

        public void Clear()
        {
            bingoStates = null;
            rowRewards = null;
            waveCount = 0;
            partternQueue.Clear();
            ticketBuyCount = 0;
            isEnd = false;
        }
    }

    [System.Serializable]
    public class BingoWaveInfo
    {
        [CSVColumn] public int wave;
        [CSVColumn] public int rewardId;
        [CSVColumn] public int rewardValue;
    }

    [System.Serializable]
    public class BingoBoardInfo
    {
        [CSVColumn] public int id;
        [CSVColumn] public int rewardId;
        [CSVColumn] public int rewardValue;
        [CSVColumn] public string element;

        public int[] GetElementArray()
        {
            var elements = element.Split('/');
            List<int> result = new List<int>();
            foreach(var elem in elements)
            {
                if(int.TryParse(elem, out int value))
                {
                    result.Add(value);
                }
            }
            return result.ToArray();
        }
    }

    private SaveData saveData;

    private Dictionary<int, BingoBoardInfo> bingoBoardInfos = new Dictionary<int, BingoBoardInfo>();
    private Dictionary<int, BingoBoardInfo> bingoRowRewardInfos = new Dictionary<int, BingoBoardInfo>();
    private Dictionary<int, BingoWaveInfo> bingoWaveInfos = new Dictionary<int, BingoWaveInfo>();

    public Subject<int> OnUnlockIndex = new Subject<int>();
    public Subject<int> OnTryUnlockIndex = new Subject<int>();
    public Subject<int> OnUnlockRowReward = new Subject<int>();

    private SMEventQuestSystem smEventQuestSystem;
    public SMEventQuestSystem SMEventQuestSystem => smEventQuestSystem;

    public static int ROW_COUNT = 7;
    public static int COLUMN_COUNT = 7;
    public static int TOTAL_COUNT = 49;

    private BingoEventPatternSystem bingoEventPatternSystem;
    public BingoEventPatternSystem BingoEventPatternSystem
    {
        get
        {
            if(bingoEventPatternSystem == null)
            {
                bingoEventPatternSystem = new BingoEventPatternSystem(this);
            }
            return bingoEventPatternSystem;
        }
    }

    [Inject] private MissionFactory missionFactory;
    [Inject] private PeriodicResetHandler periodicResetHandler;

    public static int NOW_VERSION = 4;

    public BingoEventSystem(int id)
    {
        saveData = SaveDataManager.Instance.Get<SaveData>("BingoEV_" + id);

        if(saveData.vers < NOW_VERSION)
        {
            saveData.Clear();
            saveData.vers = NOW_VERSION; 

            ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
            itemsDB.SetItem(115, 0); // Bingo Ticket 초기화
        }

        if(saveData.bingoStates == null || saveData.bingoStates.Length != TOTAL_COUNT)
        {
            saveData.bingoStates = new bool[TOTAL_COUNT];
            for(int i = 0; i < saveData.bingoStates.Length; i++)
            {
                saveData.bingoStates[i] = false;
            }

            saveData.rowRewards = new bool[16];
            for(int i = 0; i < saveData.rowRewards.Length; i++)
            {
                saveData.rowRewards[i] = false;
            }

            saveData.waveCount = 0;
            SaveDataManager.Instance.SaveImmediately();
        }

        LoadNowBoard(id, saveData.waveCount);

        // var waveTables = TableManager.Get<BingoWaveInfo>("BingoBoard_wave_" + id);
        var waveTables = TableManager.Get<BingoWaveInfo>("BingoBoard_wave_" + 1);
        foreach(var table in waveTables)
        {
            bingoWaveInfos.Add(table.wave, table);
        }
    }

    public void Initialize()
    {
        Debug.Log("BingoEventSystem Initialize");
        // smEventQuestSystem = new SMEventQuestSystem(1, 9001, missionFactory, periodicResetHandler,
        //     "Table/event_daily_quest_bingo_1",
        //     "Table/event_mission_bingo_1",
        //     "BingoEventSystem_3",
        //     "BingoDailyQuest",
        //     "NemoLand/Quest/");
    
        periodicResetHandler.AddResetCallback(ResetPeriod.Daily, "BingoEv", ResetBuyCount);
    }

    public void ResetBuyCount()
    {
        saveData.ticketBuyCount = 0;
        SaveDataManager.Instance.SaveImmediately();
    }

    public void LoadNowBoard(int id, int wave)
    {
        bingoBoardInfos.Clear();
        
        var tables = TableManager.Get<BingoBoardInfo>("BingoBoard_" + id + "_" + wave);
        foreach(var table in tables)
        {
            bingoBoardInfos.Add(table.id, table);
        }

        bingoRowRewardInfos.Clear();

        var rewardTables = TableManager.Get<BingoBoardInfo>("BingoBoard_reward_" + id + "_" + wave);
        foreach(var table in rewardTables)
        {
            bingoRowRewardInfos.Add(table.id, table);
        }
    }

    // public bool 

    public BingoBoardInfo GetBingoBoardInfo(int index)
    {
        if(bingoBoardInfos.ContainsKey(index))
        {
            return bingoBoardInfos[index];
        }
        return null;
    }

    public List<ItemArgs> OnClickIndex(int index)
    {
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        BigInteger rollCostCount = itemsDB.GetItem(115).value;

        if(rollCostCount < 1)
        {
            return null;
        }

        if(index < 0 || index >= saveData.bingoStates.Length)
        {
            return null;
        }
        if(saveData.bingoStates[index])
        {
            return null;
        }
        if(!bingoBoardInfos.ContainsKey(index))
        {
            return null;
        }

        List<ItemArgs> unlockedItems = new List<ItemArgs>();

        BingoEventPatternSystem.BingoEventPattern pattern = BingoEventPatternSystem.GetNowPattern();

        switch(pattern)
        {
            case BingoEventPatternSystem.BingoEventPattern.Row:
            unlockedItems.AddRange(UnlockRow(index));
            break;
            case BingoEventPatternSystem.BingoEventPattern.Column:
            unlockedItems.AddRange(UnlockColumn(index));
            break;
            case BingoEventPatternSystem.BingoEventPattern.Cross:
            unlockedItems.AddRange(UnlockCross(index));
            break;
            case BingoEventPatternSystem.BingoEventPattern.X:
            unlockedItems.AddRange(UnlockX(index));
            break;

        }

        itemsDB.AddItem(unlockedItems);
        bingoEventPatternSystem.UsePattern();
        itemsDB.AddItem(115, -1);

        SaveDataManager.Instance.SaveImmediately();
        return unlockedItems;
    }

    public ItemArgs UnlockState(int index)
    {
        OnTryUnlockIndex.OnNext(index);
        if(index < 0 || index >= saveData.bingoStates.Length)
        {
            return null;
        }

        ItemArgs reward = null;

        if(saveData.bingoStates[index] == false)
        {
            reward = new ItemArgs(bingoBoardInfos[index].rewardId, bingoBoardInfos[index].rewardValue);
        }
        
        saveData.bingoStates[index] = true;
      
        CheckAll();
        Debug.Log("Bingo Unlock : " + index);
        OnUnlockIndex.OnNext(index);

        return reward;
    }

    public List<ItemArgs> UnlockX(int centerIndex)
    {
        var unlockedItems = new List<ItemArgs>();
        unlockedItems.Add(UnlockState(centerIndex));
        unlockedItems.Add(UnlockState(GetIndex(centerIndex, -1, 1)));
        unlockedItems.Add(UnlockState(GetIndex(centerIndex, 1, 1)));
        unlockedItems.Add(UnlockState(GetIndex(centerIndex, -1, -1)));
        unlockedItems.Add(UnlockState(GetIndex(centerIndex, 1, -1)));
        return unlockedItems;
    }

    public List<ItemArgs> UnlockCross(int centerIndex)
    {
        var unlockedItems = new List<ItemArgs>();
        unlockedItems.Add(UnlockState(centerIndex));
        unlockedItems.Add(UnlockState(GetIndex(centerIndex, -1, 0)));
        unlockedItems.Add(UnlockState(GetIndex(centerIndex, 1, 0)));
        unlockedItems.Add(UnlockState(GetIndex(centerIndex, 0, -1)));
        unlockedItems.Add(UnlockState(GetIndex(centerIndex, 0, 1)));
        return unlockedItems;
    }

    public List<ItemArgs> UnlockColumn(int centerIndex)
    {
        var unlockedItems = new List<ItemArgs>();
        unlockedItems.Add(UnlockState(centerIndex));
        unlockedItems.Add(UnlockState(GetIndex(centerIndex, 0, -1)));
        unlockedItems.Add(UnlockState(GetIndex(centerIndex, 0, 1)));
        return unlockedItems;
    }

    public List<ItemArgs> UnlockRow(int rowIndex)
    {
        var unlockedItems = new List<ItemArgs>();
        unlockedItems.Add(UnlockState(rowIndex));
        unlockedItems.Add(UnlockState(GetIndex(rowIndex, 1, 0)));
        unlockedItems.Add(UnlockState(GetIndex(rowIndex, -1, 0)));
        return unlockedItems;
    }


    private int GetIndex(int index, int addX, int addY)
    {
        int nowRow = index / ROW_COUNT;
        int nowCol = index % COLUMN_COUNT;

        int nextRow = (index + addY * COLUMN_COUNT) / COLUMN_COUNT;
        int nextCol = (index + addX) % COLUMN_COUNT;

        if(nowRow + addY < 0 || nowRow + addY >= ROW_COUNT)
        {
            return -1;
        }

        if(nowCol + addX < 0 || nowCol + addX >= COLUMN_COUNT)
        {
            return -1;
        }

        if(nowRow + addY != nextRow || nowCol + addX != nextCol)
        {
            return -1;
        }
        return index + addX + addY * COLUMN_COUNT;
    }

    public bool IsLock(int index)
    {
        if(index < 0 || index >= saveData.bingoStates.Length)
        {
            return true;
        }
        return !saveData.bingoStates[index];
    }

    public void OnNextWave()
    {
        if(saveData.isEnd)
        {
            return;
        }

        if(IsAllClear())
        {
            ItemArgs waveReward = new ItemArgs(bingoWaveInfos[saveData.waveCount].rewardId, bingoWaveInfos[saveData.waveCount].rewardValue);
            ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
            itemsDB.AddItem(new List<ItemArgs>(){ waveReward });

            if(!IsMaxWave())
            {
                saveData.waveCount += 1;
                LoadNowBoard(1, saveData.waveCount);
                for(int i = 0; i < saveData.bingoStates.Length; i++)
                {
                    saveData.bingoStates[i] = false;
                }

                for(int i = 0; i < saveData.rowRewards.Length; i++)
                {
                    saveData.rowRewards[i] = false;
                }
            }
            else
            {
                saveData.isEnd = true;
            }
            SaveDataManager.Instance.SaveImmediately();
        }
    }

    public bool IsEventEnd()
    {
        return saveData.isEnd;
    }

    public bool IsAllClear()
    {
        for(int i = 0; i < saveData.bingoStates.Length; i++)
        {
            if(!saveData.bingoStates[i])
            {
                return false;
            }
        }
        return true;
    }

    public BingoBoardInfo GetBingoRowRewardInfo(int index)
    {
        if(bingoRowRewardInfos.ContainsKey(index))
        {
            return bingoRowRewardInfos[index];
        }
        return null;
    }

    public bool IsRewardedRow(int index)
    {
        if(index < 0 || index >= saveData.rowRewards.Length)
        {
            return false;
        }
        return saveData.rowRewards[index];
    }

    public void CheckAll()
    {
        int[] keys = bingoRowRewardInfos.Keys.ToArray();
        foreach(var key in keys)
        {
            var boardInfo = bingoRowRewardInfos[key];
            var elements = boardInfo.GetElementArray();
            bool isClear = true;

            foreach(var elem in elements)
            {
                if(elem < 0 || elem >= saveData.bingoStates.Length)
                {
                    continue;
                }
                if(!saveData.bingoStates[elem])
                {
                    isClear = false;
                    break;
                }
            }

            if(isClear && !saveData.rowRewards[key])
            {
                saveData.rowRewards[key] = true;

                List<ItemArgs> rewards = new List<ItemArgs>();
                rewards.Add(new ItemArgs(boardInfo.rewardId, boardInfo.rewardValue));
                ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
                itemsDB.AddItem(rewards);

                OnUnlockRowReward.OnNext(key);
            }
        }
    }

    public int NowWave()
    {
        return saveData.waveCount;
    }

    public float GetBingoProgress()
    {
        int clearCount = 0;
        for(int i = 0; i < saveData.bingoStates.Length; i++)
        {
            if(saveData.bingoStates[i])
            {
                clearCount += 1;
            }
        }
        return (float)clearCount / (float)saveData.bingoStates.Length;
    }

    public BingoWaveInfo GetWaveInfo(int wave)
    {
        if(bingoWaveInfos.ContainsKey(wave))
        {
            return bingoWaveInfos[wave];
        }
        return null;
    }

    public List<int> PatternQueue()
    { 
        return saveData.partternQueue;
    }

    public bool IsMaxWave()
    {
        return saveData.waveCount + 1 >= bingoWaveInfos.Count;
    }

    public int GetMaxWave()
    {
        return bingoWaveInfos.Count;
    }

    public bool OnBuyTicket()
    {
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();

        BigInteger dia = itemsDB.GetItem(12).value;
        if(dia < 300)
        {
            return false;
        }

        itemsDB.AddItem(12, -300);
        itemsDB.AddItem(115, 1);

        saveData.ticketBuyCount += 1;
        SaveDataManager.Instance.SaveImmediately();

        return true;
    }
}
