using System.Collections.Generic;
using System.Numerics;
using UnityEngine;
using System.Linq;
using UniRx;
using BackEnd;
public class NemoLandTourSystem
{
    public enum BoardType
    {
        None,
        Goal,
        Item,
        Skip,
        AddDice,
        Back,
        Add,
    }

    [System.Serializable]
    public class BoardElement
    {
        [CSVColumn] public int id;
        [CSVColumn] public BoardType type;
        [CSVColumn] public int item_id;
        [CSVColumn] public int item_amount;
    }

    [System.Serializable]
    public class CycleReward
    {
        [CSVColumn] public int id;
        [CSVColumn] public int cycle_count;
        [CSVColumn] public int reward_id;
        [CSVColumn] public int reward_amount;
    }
    
    [System.Serializable]
    public class SaveData
    {
        public int nowIndex = 0;
        public int cycleCount = 0;
        public int lastReward = 0;
        public int version = 0;
    }

    public class MoveState
    {
        public int startIndex;
        public int endIndex;
        public bool isRight;
    }

    private Dictionary<int, BoardElement> boardElementTable = new Dictionary<int, BoardElement>();
    public Dictionary<int, BoardElement> BoardElementTable
    {
        get { return boardElementTable; }
    }

    private Dictionary<int, CycleReward> cycleRewardTable = new Dictionary<int, CycleReward>();
    public Dictionary<int, CycleReward> CycleRewardTable
    {
        get { return cycleRewardTable; }
    }
    private SaveData saveData;
    public SaveData CurrentSaveData
    {
        get { return saveData; }
    }

    public static int TICKET_ID = 151;
    public static int DICE_ID = 155;

    public Subject<Unit> OnChangedCycle = new Subject<Unit>();
    public Subject<MoveState> ChangeIndex = new Subject<MoveState>();
    public Subject<int> OnChangeDiceCount = new Subject<int>();
    public NemoLandTourSystem()
    {
        saveData = SaveDataManager.Instance.Get<SaveData>("NemoLandTour");
        List<BoardElement> boardElements = TableManager.Get<BoardElement>("Table/event_nemo_land_tour");

        foreach (var element in boardElements)
        {
            boardElementTable.Add(element.id, element);
        }

        List<CycleReward> cycleRewards = TableManager.Get<CycleReward>("Table/event_nemo_land_tour_reward");
        foreach (var reward in cycleRewards)
        {
            cycleRewardTable.Add(reward.id, reward);
        }
    }

    public void SetSaveVersion(int version)
    {
        if(saveData.version >= version)
        {
            return;
        }

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        itemsDB.SetItem(TICKET_ID, 0);
        itemsDB.SetItem(DICE_ID, 0);
        saveData.nowIndex = 0;
        saveData.cycleCount = 0;
        saveData.lastReward = 0;


        saveData.version = version;
    }

    public int GetDiceCount()
    {
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        int diceCount = (int)itemsDB.GetItem(DICE_ID).value;
        return diceCount;

    }
    
    public int NowIndex
    {
        get { return saveData.nowIndex; }
    }

    public int RollDice()
    {
        if(GetDiceCount() <= 0)
        {
            return 0;
        }

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        itemsDB.AddItem(DICE_ID, -1);
        int addCount = Random.Range(1, 7);
    
        AddIndex(addCount);
        OnChangeDiceCount.OnNext(GetDiceCount());
        return addCount;
    }
    

    public void AddIndex(int count, bool isRight = true)
    {
        int beforeIndex = saveData.nowIndex;
        saveData.nowIndex += count;
        int addCycle = saveData.nowIndex / boardElementTable.Count;
        saveData.cycleCount += addCycle;
        saveData.nowIndex %= boardElementTable.Count;
        ChangeIndex.OnNext(new MoveState { startIndex = beforeIndex, endIndex = saveData.nowIndex, isRight = count > 0 });
        ApplyReward(saveData.nowIndex);
        OnChangedCycle.OnNext(Unit.Default);

        if (addCycle > 0)
        {
            Backend.GameLog.InsertLogV2("TourCycle", new Param()
            {
                { "score", saveData.cycleCount }
            });
        }
    }

    public void SetIndex(int index, bool isRight = true)
    {
        int beforeIndex = saveData.nowIndex;
        saveData.nowIndex = index;
        ApplyReward(saveData.nowIndex);
        ChangeIndex.OnNext(new MoveState { startIndex = beforeIndex, endIndex = index, isRight = isRight });

        if(isRight && beforeIndex > index)
        {
            saveData.cycleCount += 1;
            OnChangedCycle.OnNext(Unit.Default);
            
            Backend.GameLog.InsertLogV2("TourCycle", new Param()
            {
                { "score", saveData.cycleCount }
            });
        }
    }
    
    public void ApplyReward(int id)
    {
        BoardElement element;
        if (boardElementTable.TryGetValue(id, out element))
        {
            if (element.type == BoardType.Item)
            {
                ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
                itemsDB.AddItem(element.item_id, element.item_amount);
            }
            else if (element.type == BoardType.Add)
            {
                AddIndex(element.item_amount);
            }
            else if (element.type == BoardType.Back)
            {
                AddIndex(-element.item_amount, false);
            }
            else if (element.type == BoardType.Skip)
            {
                SetIndex(0);
            }
            else if(element.type == BoardType.AddDice)
            {
                ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
                itemsDB.AddItem(DICE_ID, element.item_amount);
                OnChangeDiceCount.OnNext(GetDiceCount());
            }
        }
    }

    public void SwapTicket()
    {
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();

        BigInteger itemCount = itemsDB.GetItem(TICKET_ID).value;
        if (itemCount <= 0)
        {
            return;
        }

        itemsDB.AddItem(TICKET_ID, -1);
        itemsDB.AddItem(DICE_ID, 5);
        OnChangeDiceCount.OnNext(GetDiceCount());
    }

    public bool IsCanClaimCycleReward(int id)
    {
        int nowCycle = saveData.cycleCount;

        foreach (var reward in cycleRewardTable.Values)
        {
            if (reward.id == id)
            {
                if (!IsClaimed(id) && reward.cycle_count <= nowCycle)
                {
                    return true;
                }
            }
        }
        return false;
    }

    public bool IsClaimed(int id)
    {
        int lastRewardId = saveData.lastReward;
        return id <= lastRewardId;
    }

    public List<ItemArgs> ClaimCycleReward()
    {
        List<ItemArgs> rewardList = new List<ItemArgs>();
        int nowCycle = saveData.cycleCount;
        int lastRewardId = saveData.lastReward;

        for (int i = lastRewardId + 1; i <= cycleRewardTable.Keys.Max(); i++)
        {
            if(IsCanClaimCycleReward(i))
            {
                ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
                itemsDB.AddItem(cycleRewardTable[i].reward_id, cycleRewardTable[i].reward_amount);
                rewardList.Add(new ItemArgs(cycleRewardTable[i].reward_id, cycleRewardTable[i].reward_amount));
                saveData.lastReward = i;
            }
        }
        return rewardList;
    }
}
