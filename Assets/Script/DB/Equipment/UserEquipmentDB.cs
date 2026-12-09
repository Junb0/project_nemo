using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using BackEnd;
using System.Linq;
using LitJson;
using System.Numerics;

[DatabaseDependency(typeof(EquipmentInfoDatabase), typeof(ItemsDB))]
public class UserEquipmentDB : WritableDatabase, IDatabaseLoad
{
    [System.Serializable]
    public class SaveData
    {
        public List<EquipmentData> equipmentDatas = new List<EquipmentData>();
        // public string preset = "Stage_1";
    }

    /// <summary>
    /// value = nemoId
    /// </summary>
    /// 

    private SaveData saveData = new SaveData();

    public List<EquipmentData> EquipmentDatas
    {
        get
        {
            return saveData.equipmentDatas;
        }
    }

    public Subject<int> OnAddEquipment = new Subject<int>();
    public Subject<int> OnRemoveEquipment = new Subject<int>();
    public Subject<EquipmentData> OnRemoveTryEquipment = new Subject<EquipmentData>();

    public Subject<(int slot, int nemoId)> EquipmentingNemoChange = new Subject<(int slot, int nemoId)>();

    public static string LevelUpRedDot = "Equipment/LevelUp/";
    public static string GradeUpRedDot = "Equipment/GradeUp/";

    public Subject<Unit> OnTaskDone => new Subject<Unit>();

    public static int MAX_GRADE = 5;
    public float Progress
    {
        get;
        set;
    }

    public UserEquipmentDB()
    {
        saveData = SaveDataManager.Instance.Get<SaveData>("Equipment");
        CheckEquipmentRedDot();

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        itemsDB.OnChangedItemValue.Subscribe((item) =>
        {
            if(item == 11 || item == 30)
            {
                CheckEquipmentRedDot();
            }
        });

        SetPrimaryKey();
    }

    private void SetPrimaryKey()
    {
        foreach(var equipmentData in saveData.equipmentDatas)
        {
            if(equipmentData.primaryKey != 0)
                continue;
            equipmentData.primaryKey = GetEmptyPrimaryKey();
        }
    }

    private int GetEmptyPrimaryKey()
    {
        int primaryKey = 1;
        HashSet<int> existingKeys = new HashSet<int>(saveData.equipmentDatas.Select(e => e.primaryKey));

        while (existingKeys.Contains(primaryKey))
        {
            primaryKey++;
        }

        return primaryKey;
    }

    public int GetEquipGradeUpElementCount(int grade)
    {
        return 2;
        // if(grade >= 4)
        // {
        //     return 3;
        // }
        // else
        // {
        //     return 2;
        // }
    }

    public override void Save()
    {

    }

    public override void Load()
    {
    }

    public void SetPreset(string preset)
    {
        // saveData.preset = preset;

        // foreach(var equipmentData in saveData.equipmentDatas)
        // {
        //     equipmentData.ApplyDeckPreset(preset);
        // }
    }

    public EquipmentData GetEquipmentData(int index)
    {
        return saveData.equipmentDatas[index];
    }
    public void AddEquipmentData(int equipmentID, int level = 1)
    {
        if(level < 1 )
        {
            level = 1;
        }
        EquipmentInfoDatabase.EquipmentInfoData equipmentInfoData = DatabaseCenter.Get<EquipmentInfoDatabase>().GetEquipmentInfo(equipmentID);
        int grade = equipmentInfoData.grade;
        EquipmentData equipmentData = new EquipmentData(equipmentID, grade);
        equipmentData.level = level;
        equipmentData.primaryKey = GetEmptyPrimaryKey();
        // equipmentInventories[emptyIndex] = equipmentData;
        // OnAddEquipment.OnNext(emptyIndex);
        saveData.equipmentDatas.Add(equipmentData);

        if(grade == 0)
            EventBroadcaster.Broadcast(new FlowDot.Events.QuestAction(MainQuestInfoDatabase.MainQuestGoalType.GetNormalEquipment, 1));
        else if(grade == 1)
            EventBroadcaster.Broadcast(new FlowDot.Events.QuestAction(MainQuestInfoDatabase.MainQuestGoalType.GetRareEquipment, 1));
        else if(grade == 2)
            EventBroadcaster.Broadcast(new FlowDot.Events.QuestAction(MainQuestInfoDatabase.MainQuestGoalType.GetUniqueEquipment, 1));
            
        CheckEquipmentRedDot();
    }

    public void RemoveEquipment(int index)
    {
        saveData.equipmentDatas.RemoveAt(index);
    }

    public void RemoveEquipment(EquipmentData equipmentData)
    {
        OnRemoveTryEquipment.OnNext(equipmentData);
        saveData.equipmentDatas.Remove(equipmentData);
        OnRemoveEquipment.OnNext(equipmentData.equipmentId);
    }

    public int[] GetEquipmentingEquipIndex(int nemoId)
    {
        List<int> equipIndex = new List<int>();
        for(int i = 0; i < saveData.equipmentDatas.Count; ++i)
        {
            if(saveData.equipmentDatas[i].equipmentingNemo == nemoId)
            {
                equipIndex.Add(i);
            }
        }

        return equipIndex.ToArray();
    }

    public EquipmentData[] GetEquipmentDatas(int nemoId)
    {
        List<EquipmentData> equipmentDatas = new List<EquipmentData>();
        for(int i = 0; i < saveData.equipmentDatas.Count; ++i)
        {
            if(saveData.equipmentDatas[i].equipmentingNemo == nemoId)
            {
                equipmentDatas.Add(saveData.equipmentDatas[i]);
            }
        }

        return equipmentDatas.ToArray();
    }

    public int GetHasEquipmentCount()
    {
        int count = 0;

        return saveData.equipmentDatas.Count;
    }

    public int GetLevelOverEquipmentCount(int level)
    {
        int count = 0;
        for(int i = 0; i < saveData.equipmentDatas.Count; ++i)
        {
            if(saveData.equipmentDatas[i].level >= level)
            {
                count++;
            }
        }

        return count;
    }

    public int GetEquipmentCount(int targetGrade)
    {
        int count = 0;
        EquipmentInfoDatabase equipmentInfoDatabase = DatabaseCenter.Get<EquipmentInfoDatabase>();
            
        for(int i = 0; i < saveData.equipmentDatas.Count; ++i)
        {
            if(equipmentInfoDatabase.GetEquipmentInfo(saveData.equipmentDatas[i].equipmentId).grade == targetGrade)
            {
                count++;
            }
        }

        return count;
    }

    public void Equip(int nemoId, EquipmentData equipmentData, int slot)
    {
        int equipmentSlot = saveData.equipmentDatas.IndexOf(equipmentData);
        if (equipmentSlot == -1)
        {
            Debug.LogError("EquipmentData not found in the list.");
            return;
        }

        // if(preset == null)
        // {
        //     preset = saveData.preset;
        // }

        saveData.equipmentDatas[equipmentSlot].Equip(nemoId, slot);
        EquipmentingNemoChange.OnNext((equipmentSlot, nemoId));
    }

    public void UnequipAll(int nemoId)
    {
        for(int i = 0; i < saveData.equipmentDatas.Count; ++i)
        {
            if(saveData.equipmentDatas[i].equipmentingNemo == nemoId)
            {
                Unequip(saveData.equipmentDatas[i]);
            }
        }
    }

    public void Unequip(EquipmentData equipmentData, bool isNotify = true)
    {
        int targetNemo = equipmentData.equipmentingNemo;
        int nemoSlot = equipmentData.equipmentIndex;
        equipmentData.equipmentingNemo = 0;

        if(isNotify)
            EquipmentingNemoChange.OnNext((nemoSlot, targetNemo));
    }

    public void AutoEquip(int nemoId)
    {
        UnequipAll(nemoId);
        EquipmentData[] emptyEquips = EquipmentDatas.Where(x => x.equipmentingNemo == 0).ToArray();

        if(emptyEquips.Length == 0)
        {
            return;
        }

        emptyEquips = emptyEquips.OrderByDescending(x => GetPower(x)).ToArray();

        for(int i = 0; i < 2; ++i)
        {
            Equip(nemoId, emptyEquips[i], i);
        }
    }

    public int GetPower(EquipmentData equipmentData)
    {
        EquipmentInfoDatabase equipmentInfoDatabase = DatabaseCenter.Get<EquipmentInfoDatabase>();
        EquipmentInfoDatabase.EquipmentInfoData equipmentInfoData = equipmentInfoDatabase.GetEquipmentInfo(equipmentData.equipmentId);
        int grade = equipmentInfoData.grade;
        float stat = equipmentInfoDatabase.GetEquipmentStat(equipmentData.level, grade);
        return (int)stat;
    }

    private int[] GetNemoByPower()
    {
        UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();
        var deckData = userDeckDB.GetDeckData(userDeckDB.GetCurrentStageDeckType());

        int[] nemoId;
        nemoId = deckData.nemoPosition.Keys.ToArray();
        
        nemoId = nemoId.OrderByDescending(x => NemoStatGetter.GetTotalPower(x)).ToArray();
        return nemoId;
    }

    public void AutoDeckEquip()
    {
        AutoForceEquip(GetNemoByPower());
    }

    public void AutoForceEquip(int[] nemoId)
    {
        EquipmentData[] equipToPower = EquipmentDatas.OrderByDescending(x => GetPower(x)).ToArray();
        int targetEquip = 0;
        for(int i = 0; i < nemoId.Length; ++i)
        {
            if(targetEquip >= equipToPower.Length)
            {
                break;
            }
            UnequipAll(nemoId[i]);
            for(int j = 0; j < 2; ++j)
            {
                if(targetEquip >= equipToPower.Length)
                {
                    break;
                }
                Equip(nemoId[i], equipToPower[targetEquip], j);
                targetEquip++;
            }
        }
    }

    public void CheckEquipmentRedDot()
    {
        EquipmentInfoDatabase equipmentInfoDatabase = DatabaseCenter.Get<EquipmentInfoDatabase>();

        var equips = EquipmentDatas;

        for(int i = 0; i < equips.Count; ++i)
        {
            if(equips[i] == null)
            {
                continue;
            }

            if(IsCanLevelUp(equips[i]))
            {
                RedDotController.ActiveRedDot(LevelUpRedDot + equips[i].GetHashCode());
            }
            else
            {
                RedDotController.DisableRedDot(LevelUpRedDot + equips[i].GetHashCode());
            }

            if(IsCanGradeUp(equips[i]))
            {
                RedDotController.ActiveRedDot(GradeUpRedDot + equips[i].GetHashCode());
            }
            else
            {
                RedDotController.DisableRedDot(GradeUpRedDot + equips[i].GetHashCode());
            }
        }
    }

    public bool IsCanLevelUp(EquipmentData equipmentData)
    {
        EquipmentInfoDatabase equipmentInfoDatabase = DatabaseCenter.Get<EquipmentInfoDatabase>();
        int grade = equipmentInfoDatabase.GetEquipmentInfo(equipmentData.equipmentId).grade;
        EquipmentInfoDatabase.UpgradeCostData requireCount = equipmentInfoDatabase.GetUpgradeCost(equipmentData.level, grade);
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        BigInteger goldCount = itemsDB.GetItem(11).value;
        BigInteger materialCount = itemsDB.GetItem(30).value;
        return goldCount >= requireCount.gold && materialCount >= requireCount.material;
    }

    public bool IsCanGradeUp(EquipmentData equipmentData)
    {
        int targetId = equipmentData.equipmentId;
        EquipmentInfoDatabase equipmentInfoDatabase = DatabaseCenter.Get<EquipmentInfoDatabase>();
        int grade = equipmentInfoDatabase.GetEquipmentInfo(targetId).grade;
        int targetCount = GetEquipGradeUpElementCount(grade);

        var equips = EquipmentDatas.Where(x => x.equipmentId == targetId && x != equipmentData).ToArray();
        if(grade >= MAX_GRADE)
        {
            return false;
        }

        return equips.Length >= targetCount;
    }

    public List<ItemArgs> GetLevelResetReward(EquipmentData equipmentData)
    {
        EquipmentInfoDatabase equipmentInfoDatabase = DatabaseCenter.Get<EquipmentInfoDatabase>();
        int grade = equipmentInfoDatabase.GetEquipmentInfo(equipmentData.equipmentId).grade;

        int level = equipmentData.level;

        BigInteger gold = 0;
        BigInteger material = 0;

        for(int i = 1; i < level; ++i)
        {
            EquipmentInfoDatabase.UpgradeCostData requireCount = equipmentInfoDatabase.GetUpgradeCost(i, grade);
            gold += requireCount.gold;
            material += requireCount.material;
        }
        List<ItemArgs> itemArgs = new List<ItemArgs>();
        if(gold > 0)
           itemArgs.Add(new ItemArgs(11, gold));
        if(material > 0)
            itemArgs.Add(new ItemArgs(30, material));
        return itemArgs;
    }

    public List<ItemArgs> ResetLevel(EquipmentData equipmentData, bool isNotify = true)
    {
        List<ItemArgs> itemArgs = GetLevelResetReward(equipmentData);

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        itemsDB.AddItem(itemArgs, false);

        equipmentData.ResetLevel(isNotify);
        CheckEquipmentRedDot();
        return itemArgs;
    }

    public void GradeUp(EquipmentData equipmentData)
    {
        equipmentData.OnGradeUp();
        EquipmentingNemoChange.OnNext((equipmentData.equipmentIndex, equipmentData.equipmentingNemo));
    }

    public List<ItemArgs> AllGradeUp(bool[] gradeUpSelects)
    {
        List<ItemArgs> rewards = new List<ItemArgs>();
        EquipmentInfoDatabase equipmentInfoDatabase = DatabaseCenter.Get<EquipmentInfoDatabase>();
        //2등급 이하만
        for(int i = 0; i < saveData.equipmentDatas.Count; ++i)
        {
            if(saveData.equipmentDatas[i] == null)
            {
                continue;
            }

            int grade = equipmentInfoDatabase.GetEquipmentInfo(saveData.equipmentDatas[i].equipmentId).grade;
            int gradeUpCount = GetEquipGradeUpElementCount(grade);

            if(gradeUpSelects.Length <= grade)
            {
                continue;
            }

            if(gradeUpSelects[grade])
            {
                EquipmentData[] elements = GetEquipmentGradeUpElements(saveData.equipmentDatas[i]);
                if(elements == null)
                {
                    continue;
                }

                List<ItemArgs> itemArgs = GradeUpInternal(saveData.equipmentDatas[i], elements);
                if(itemArgs != null)
                {
                    rewards.AddRange(itemArgs);
                }
                i -= gradeUpCount;
                if(i < 0)
                {
                    i = 0;
                }
            }

        }
        CheckEquipmentRedDot();
        return rewards;
    }

    private List<ItemArgs> GradeUpInternal(EquipmentData equipmentData, EquipmentData[] elemets)
    {
        List<ItemArgs> itemArgs = new List<ItemArgs>();
        EquipmentInfoDatabase equipmentInfoDatabase = DatabaseCenter.Get<EquipmentInfoDatabase>();
        int grade = equipmentInfoDatabase.GetEquipmentInfo(equipmentData.equipmentId).grade;

        if(grade >= MAX_GRADE)
        {
            return null;
        }

        itemArgs.AddRange(ResetLevel(equipmentData));

        for(int i = 0; i < elemets.Length; ++i)
        {
            itemArgs.AddRange(ResetLevel(elemets[i]));
            RemoveEquipment(elemets[i]);
        }

        GradeUp(equipmentData);
        
        return itemArgs;
    }

    public EquipmentData[] GetEquipmentGradeUpElements(EquipmentData mainEquipment)
    {
        EquipmentInfoDatabase equipmentInfoDatabase = DatabaseCenter.Get<EquipmentInfoDatabase>();
        int targetId = mainEquipment.equipmentId;
        int grade = equipmentInfoDatabase.GetEquipmentInfo(targetId).grade;
        int targetCount = GetEquipGradeUpElementCount(grade);
        
        List<EquipmentData> selectedEquipments = new List<EquipmentData>();
        foreach(var equip in EquipmentDatas)
        {
            if(equip.equipmentId == targetId && equip != mainEquipment)
            {
                selectedEquipments.Add(equip);
                if(selectedEquipments.Count >= targetCount)
                {
                    return selectedEquipments.ToArray();
                }
            }
        }

        return null;
    }
        // var equips = EquipmentDatas.Where(x => x.equipmentId == targetId && x != mainEquipment).ToArray();

    public EquipmentData GetEquipmentDataByPrimaryKey(int primaryKey)
    {
        if(primaryKey == 0)
        {
            return null;
        }
        return saveData.equipmentDatas.Find(e => e.primaryKey == primaryKey);
    }
}
