using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class AnotherStoryStageInfoDatabase : StageInfoDatabase, INotLoadDatabase
{
    public AnotherStoryStageInfoDatabase(string resourcePath) : base()
    {
        base.stageTable = resourcePath;
        LoadInfoData();
    }

    public override void LoadInfoData()
    {
        var table = ReadResource(stageTable);
        Debug.LogFormat("AnotherStoryStageInfoDatabase: Loading stage info from {0} with {1} entries.", stageTable, table.Count);

        for (int i = 0; i < table.Count; ++i)
        {
            string id = GetString(table[i], "stage_name");
            string[] splitStageName = id.Split('-');
            int world = 0;
            if (int.TryParse(splitStageName[0], out world))
            {

            }
            int stage;
            if (int.TryParse(splitStageName[1], out stage))
            {

            }

            int nemoExp = GetInt(table[i], "stage_reward_nemo_exp");
            int playerExp = GetInt(table[i], "stage_reward_player_exp");

            string goldRange = GetString(table[i], "stage_reward_gold_range");
            Vector2Int gold = new Vector2Int();

            if (!string.IsNullOrEmpty(goldRange) && !goldRange.Contains("/"))
            {
                gold = new Vector2Int(int.Parse(goldRange), int.Parse(goldRange));
            }

            string firstClearReward = GetString(table[i], "stage_reward_firstclear");
            KeyValuePair<int, int>[] firstClear = new KeyValuePair<int, int>[0];

            if (!string.IsNullOrEmpty(firstClearReward))
            {
                string[] splitFirstClearRewardList = firstClearReward.Split('/');
                firstClear = new KeyValuePair<int, int>[splitFirstClearRewardList.Length];
                for (int j = 0; j < splitFirstClearRewardList.Length; ++j)
                {
                    string[] splitFirstClearReward = splitFirstClearRewardList[j].Split('-');
                    firstClear[j] = new KeyValuePair<int, int>(int.Parse(splitFirstClearReward[0]), int.Parse(splitFirstClearReward[1]));
                }
            }

            string rewardAmount = GetString(table[i], "stage_reward_amount");
            KeyValuePair<int, int>[] clearRewardAmount = new KeyValuePair<int, int>[0];
            string[] splitRewardAmount = rewardAmount.Split('/');

            if (!string.IsNullOrEmpty(rewardAmount))
            {
                clearRewardAmount = new KeyValuePair<int, int>[splitRewardAmount.Length];
                for (int j = 0; j < splitRewardAmount.Length; ++j)
                {
                    string[] splitAmount = splitRewardAmount[j].Split('-');
                    clearRewardAmount[j] = new KeyValuePair<int, int>(int.Parse(splitAmount[0]), int.Parse(splitAmount[1]));
                }
            }

            string reward = GetString(table[i], "stage_reward_base");
            (int id, int ratio, int count)[] clearReward = new (int id, int ratio, int count)[0];

            if (!string.IsNullOrEmpty(reward))
            {
                string[] splitReward = reward.Split('/');
                clearReward = new (int id, int ratio, int count)[splitReward.Length];
                for (int j = 0; j < splitReward.Length; ++j)
                {
                    string[] splitRewardData = splitReward[j].Split('-');
                    clearReward[j] = (int.Parse(splitRewardData[0]), int.Parse(splitRewardData[1]), int.Parse(splitRewardData[2]));
                }
            }

            string stageCostStamina = GetString(table[i], "stage_cost_stamina");
            string trait = GetString(table[i], "stage_trait");
            string eventList = GetString(table[i], "stage_eventlist");
            int stageCostStaminaInt = 0;

            if (!string.IsNullOrEmpty(stageCostStamina))
            {
                stageCostStaminaInt = int.Parse(stageCostStamina);
            }

            KeyValuePair<int, StageRandomRewardInfo>[] asRandomRewardArr = null;
            
            //
            string asRandomReward = GetString(table[i], "another_story_reward_base");
            if(!string.IsNullOrEmpty(asRandomReward))
            {
                string[] splitRandomReward = asRandomReward.Split('/');
                asRandomRewardArr = new KeyValuePair<int, StageRandomRewardInfo>[splitRandomReward.Length];
                for (int j = 0; j < splitRandomReward.Length; ++j)
                {
                    string[] splitRewardData = splitRandomReward[j].Split('-');
                    int rewardId = int.Parse(splitRewardData[0]);
                    int rewardPercent = int.Parse(splitRewardData[1]);
                    int rewardC = int.Parse(splitRewardData[2]);
                    StageRandomRewardInfo stageRandomRewardInfo = new StageRandomRewardInfo
                    {
                        percent = rewardPercent,
                        reward = new ItemArgs(rewardId, rewardC)
                    };
                    asRandomRewardArr[j] = new KeyValuePair<int, StageRandomRewardInfo>(rewardPercent, stageRandomRewardInfo);
                }
            }


            StageReward rewardData = new StageReward()
            {
                goldRange = gold,
                firstClearReward = firstClear,
                clearRewardAmount = clearRewardAmount,
                clearReward = clearReward,
                playerExp = playerExp,
                nemoExp = nemoExp,
                randomReward = asRandomRewardArr
            };

            Debug.Log($"StageInfoDatabase: Adding stage info for {id} with world {world} and stage {stage}.");
            if(stageInfoDic.ContainsKey(id))
            {
                Debug.LogWarning($"StageInfoDatabase: Duplicate stage info for id {id} found. Overwriting existing entry.");
            }
            else
            {
                base.stageInfoDic.Add(id, new StageInfo()
                {
                    world = world,
                    stage = stage,
                    reward = rewardData,
                    stageCostStamina = stageCostStaminaInt,
                    trait = trait,
                    eventList = eventList
                });
            }
        }
    }
}
