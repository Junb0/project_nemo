using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainQuestInfoDatabase : Database
{
    //mainquest_id	mainquest_category	mainquest_name	mainquest_goal	mainquest_reward	mainquest_reward_amount	observing_before_accept

    public enum MainQuestGoalType
    {
        AnyGacha = 1,
        ViewNemoCollection = 2,
        AllNemoInDeck = 3,
        ClearedStage = 4,
        ClearDailyQuest = 5,
        KillEnemy = 6,
        ClearSlimeDungeon = 7,
        RegistNemoInDocker = 8,
        MakeAnyBox = 9,
        PurchaseArtifactInStage = 10,
        ChoiceBlessInStage = 11,
        ReinforceEquipment = 13,
        GradeUpEquipment = 14,
        AdditionalReEquipment = 15,
        EnterGarden = 16,
        GardenPlant0Level = 17,
        HarvestGarden = 18,
        GardenWater = 19,
        EnterGuildPopup = 20,
        EnterPvpPopup = 21,
        EnterPvp = 22,
        StageClearToKingdomLV3 = 23,
        HavePowerNemo = 24,
        UseManaInStage = 25,
        OpenBox = 26,
        GetLegeondaryArtifact = 27,
        PowerLankingOneTop = 28,

        
        EnterSungsimdangInDeageon = 99,

        GetNormalEquipment = 100,
        GetRareEquipment = 101,
        GetUniqueEquipment = 102,
        GetLegendEquipment = 103,
    }

    public class MainQuestInfoData
    {
        public int mainquestId;
        public string mainquestCategory;
        public string mainquestName;
        public int mainQuestGoalValue;
        public int mainquestReward;
        public int mainquestRewardAmount;
        public bool observingBeforeAccept;
        public MainQuestGoalType mainQuestGoalType;
        public int userProgress;
    }    

    private Dictionary<int, MainQuestInfoData> data = new Dictionary<int, MainQuestInfoData>();

    public MainQuestInfoDatabase()
    {
        Load();
    }

    public void Load()
    {
        var table = ReadResource("Table/main_quest");

        foreach(var row in table)
        {
            MainQuestInfoData info = new MainQuestInfoData();
            info.mainquestId = GetInt(row, "mainquest_id");
            info.mainquestCategory = GetString(row, "mainquest_category");
            info.mainquestName = GetString(row, "mainquest_name");
            info.mainQuestGoalValue = GetInt(row, "mainquest_goal");
            info.mainquestReward = GetInt(row, "mainquest_reward");
            info.mainquestRewardAmount = GetInt(row, "mainquest_reward_amount");
            info.observingBeforeAccept = GetInt(row, "observing_before_accept") == 1;
            string goalType = GetString(row, "goal_type");
            info.userProgress = GetInt(row, "user_progress");

            if (Enum.TryParse(goalType, out MainQuestGoalType type))
            {
                info.mainQuestGoalType = type;
            }

            if(info.mainquestId == 0)
            {
                continue;
            }
            data.Add(info.mainquestId, info);
        }
    }

    public MainQuestInfoData GetMainQuestInfo(int id)
    {
        if (!data.ContainsKey(id))
        {
            return null;
        }

        return data[id];
    }
}
