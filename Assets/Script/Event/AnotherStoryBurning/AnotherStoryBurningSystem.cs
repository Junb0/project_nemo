using UnityEngine;
using Zenject;
using System.Numerics;
using UniRx;
using System.Collections.Generic;
using System.Linq;

public class AnotherStoryBurningSystem : IInitializable
{
    public class QuestData
    {
        //id,type,var,objective,reward_id,reward_amount
        [CSVColumn] public int id;
        [CSVColumn] public MissionType type;
        [CSVColumn] public int var;
        [CSVColumn] public BigInteger objective;
        [CSVColumn] public int reward_id;
        [CSVColumn] public BigInteger reward_amount;
        [CSVColumn] public int reward_id2;
        [CSVColumn] public BigInteger reward_amount2;
        [CSVColumn] public int reward_id3;
        [CSVColumn] public BigInteger reward_amount3;
    }

    [System.Serializable]
    public class SaveData
    {
        public Dictionary<int, Mission.SaveData> missionSaves = new();
    }

    private SaveData saveData;
    private List<QuestData> questDataList = new List<QuestData>();
    private List<Mission> missions = new List<Mission>();

    private string allTableKey = "Table/event_mission_another_story_burning";
    private string saveKey = "AnotherStoryBurningSystem";

    [Inject] private MissionFactory missionFactory;

    public void Initialize()
    {
        saveData = SaveDataManager.Instance.Get<SaveData>(saveKey);
        questDataList = TableManager.Get<QuestData>(allTableKey);

        //create missions based on questDataList and saveData
        foreach (var questData in questDataList)
        {
            var missionSaveData = saveData.missionSaves.ContainsKey(questData.id) ? saveData.missionSaves[questData.id] : new Mission.SaveData();

            List<ItemArgs> rewards = new List<ItemArgs>();
            if (questData.reward_id != 0 && questData.reward_amount != 0)
            {
                rewards.Add(new ItemArgs(questData.reward_id, questData.reward_amount));
            }
            if (questData.reward_id2 != 0 && questData.reward_amount2 != 0)
            {
                rewards.Add(new ItemArgs(questData.reward_id2, questData.reward_amount2));
            }
            if (questData.reward_id3 != 0 && questData.reward_amount3 != 0)
            {
                rewards.Add(new ItemArgs(questData.reward_id3, questData.reward_amount3));
            }

            var mission = missionFactory.Create(new MissionData
            {
                id = questData.id,
                type = questData.type,
                var = questData.var,
                objective = questData.objective,
                rewards = rewards
            }, missionSaveData);

            if(!saveData.missionSaves.ContainsKey(questData.id))
            {
                saveData.missionSaves.Add(questData.id, missionSaveData);
            }

            //subscribe to mission progress changes to save the progress
            if (mission != null)
            {
                mission.LinkRedDot("ASBurn/" + mission.Id);
                missions.Add(mission);
            }
        }
    }

    public List<Mission> GetNormalMissions()
    {
        return missions.Select(m => m.Id > 100 && m.Id < 200 ? m : null).Where(m => m != null).ToList();
    }

    public List<Mission> GetHardMissions()
    {
        return missions.Select(m => m.Id > 200 && m.Id < 300 ? m : null).Where(m => m != null).ToList();
    }
}
