using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;


[DatabaseDependency(typeof(DailyDungeonInfoDB),typeof(TowerInfoDataBase))]

public class StageInfoDatabase : Database
{
    public struct StageInfo
    {
        public int world;
        public int stage;
        public StageReward reward;
        public int stageCostStamina;
        public string trait;
        public string eventList;
    }

    public class StageRandomRewardInfo
    {
        public int percent;
        public ItemArgs reward;

        public ItemArgs DoReward(float addMultipleRate)
        {
            Debug.Log("REWARD" + reward.id + "/" + reward.value + " PER: " + percent * addMultipleRate);
            int random = Random.Range(0, 100);
            if (random < (percent * addMultipleRate))
            {
                return reward;
            }
            return null;
        }
    }

    public struct StageReward
    {
        public Vector2Int goldRange;
        public KeyValuePair<int, int>[] firstClearReward;
        public KeyValuePair<int, int>[] clearRewardAmount;
        public KeyValuePair<int, StageRandomRewardInfo>[] randomReward;
        public (int id, int percent, int count)[] clearReward;
        public int playerExp;
        public int nemoExp;

        public int GetRandomRewardCount()
        {
            int total = 0;
            for (int i = 0; i < clearRewardAmount.Length; i++)
            {
                total += clearRewardAmount[i].Value;
            }
            int random = Random.Range(0, total);
            int sum = 0;
            for (int i = 0; i < clearRewardAmount.Length; i++)
            {
                sum += clearRewardAmount[i].Value;
                if (random < sum)
                {
                    return clearRewardAmount[i].Key;
                }
            }
            return 0;
        }

        private float GetBuildingAddPercent(int id)
        {
            OutGameValueDatabase outGameValueDatabase = DatabaseCenter.Get<OutGameValueDatabase>();
            float buildGetPer = outGameValueDatabase.GetValue(OutGameValueDatabase.OutGameValueType.BuildElementGetPer).value1;
            float woodGetPer = outGameValueDatabase.GetValue(OutGameValueDatabase.OutGameValueType.WoodGetPer).value1;

            if (id == 301) // 나무
            {
                return buildGetPer + woodGetPer;
            }
            else if (id >= 300 && id < 310) // 건설 자원
            {
                return buildGetPer;
            }
            return 0;
        }

        private int GetBuildingAddTotalPercent(int id)
        {
            OutGameValueDatabase outGameValueDatabase = DatabaseCenter.Get<OutGameValueDatabase>();
            float buildTotalGetPer = outGameValueDatabase.GetValue(OutGameValueDatabase.OutGameValueType.BuildElementResultPerUp).value1;
                    
            if(buildTotalGetPer == 0)
            {
                return 1;
            }
            if (id >= 300 && id < 310) // 건설 자원
            {
                return (int)buildTotalGetPer;
            }
            return 1;
        }
        
        public List<ItemArgs> GetClaimableRandomRewardList()
        {
            if(randomReward == null )
            {
                return new List<ItemArgs>();
            }
            if(randomReward.Length == 0)
            {
                return new List<ItemArgs>();
            }
            StageRandomRewardInfo[] rewardInfos = randomReward.Select(x => x.Value).ToArray();
            List<ItemArgs> claimableRewards = new List<ItemArgs>();
            OutGameValueDatabase outGameValueDatabase = DatabaseCenter.Get<OutGameValueDatabase>();
            float buildGetPer = outGameValueDatabase.GetValue(OutGameValueDatabase.OutGameValueType.BuildElementGetPer).value1;
            float woodGetPer = outGameValueDatabase.GetValue(OutGameValueDatabase.OutGameValueType.WoodGetPer).value1;

            Debug.Log("Build PER: " + buildGetPer + " Wood PER: " + woodGetPer);
            for (int i = 0; i < rewardInfos.Length; i++)
            {
                int parseReward = (int)rewardInfos[i].reward.value;

                parseReward = (int)(parseReward + (parseReward * GetBuildingAddPercent(rewardInfos[i].reward.id) / 100f)) * GetBuildingAddTotalPercent(rewardInfos[i].reward.id);
                claimableRewards.Add(new ItemArgs(rewardInfos[i].reward.id, parseReward));
            }

            return claimableRewards;
        }

        public KeyValuePair<int, ItemsData>[] GetAnotherRandomReward()
        {
            OutGameValueDatabase outGameValueDatabase = DatabaseCenter.Get<OutGameValueDatabase>();
            float buildRateUp = outGameValueDatabase.GetValue(OutGameValueDatabase.OutGameValueType.BuildElementGetRate).value1 / 100f; 

            float buildGetPer = outGameValueDatabase.GetValue(OutGameValueDatabase.OutGameValueType.BuildElementGetPer).value1;
            float woodGetPer = outGameValueDatabase.GetValue(OutGameValueDatabase.OutGameValueType.WoodGetPer).value1;

            List<KeyValuePair<int, ItemsData>> rewards = new List<KeyValuePair<int, ItemsData>>();
            if(randomReward != null)
            {
                for (int i = 0; i < randomReward.Length; i++)
                {
                    ItemArgs rewardResult = null;
                    
                    if(randomReward[i].Value.reward.id >= 300 && randomReward[i].Value.reward.id < 310) // 건설자원
                    {
                        rewardResult = randomReward[i].Value.DoReward(1 + buildRateUp);
                    }
                    else
                    {
                        rewardResult = randomReward[i].Value.DoReward(1f);
                    }
                    
                    if (rewardResult != null)
                    {
                        int id = rewardResult.id;
                        int value = (int)rewardResult.value;
                        value = (int)((int)rewardResult.value + ((int)rewardResult.value * GetBuildingAddPercent(rewardResult.id) / 100f)) * GetBuildingAddTotalPercent(rewardResult.id);
                        rewards.Add(new KeyValuePair<int, ItemsData>(id, new ItemsData { value = value }));

                        Debug.Log($"StageReward: Random reward {id} with value {value} added to rewards.");
                    }
                }
            }

            return rewards.ToArray();
        }

        public KeyValuePair<int, ItemsData>[] GetRandomReward(bool isFirstClear)
        {
            int rewardCount = GetRandomRewardCount();

            List<KeyValuePair<int, ItemsData>> rewards = new List<KeyValuePair<int, ItemsData>>();

            for (int rc = 0; rc < rewardCount; ++rc)
            {
                int total = 0;
                for (int i = 0; i < clearReward.Length; i++)
                {
                    total += clearReward[i].percent;
                }
                int random = Random.Range(0, total);
                int sum = 0;
                for (int i = 0; i < clearReward.Length; i++)
                {
                    sum += clearReward[i].percent;
                    if (random < sum)
                    {
                        if (rewards.Select(x => x.Key).Contains(clearReward[i].id))
                        {
                            var id = clearReward[i].id;
                            rewards.First((x) => x.Key == id).Value.value += clearReward[i].count;
                        }
                        else
                        {
                            rewards.Add(new KeyValuePair<int, ItemsData>(clearReward[i].id, new ItemsData { value = clearReward[i].count }));
                        }
                        break;
                    }
                }
            }

            if (isFirstClear)
            {
                for (int i = 0; i < firstClearReward.Length; ++i)
                {
                    int key = firstClearReward[i].Key;
                    if (rewards.Select(x => x.Key).Contains(firstClearReward[i].Key))
                    {
                        rewards.First((x) => x.Key == key).Value.value += firstClearReward[i].Value;
                    }
                    else
                    {
                        rewards.Add(new KeyValuePair<int, ItemsData>(firstClearReward[i].Key, new ItemsData { value = firstClearReward[i].Value }));
                    }
                }
            }
            /*
            int randomGold = Random.Range(goldRange.x, goldRange.y + 1);
            if(rewards.Select(x => x.Key).Contains(11))
            {
                rewards.First((x) => x.Key == 11).Value.value += randomGold;
            }
            else
            {
                rewards.Add(new KeyValuePair<int, ItemsData>(11, new ItemsData{ value = randomGold }));
            }*/

            rewards.AddRange(GetAnotherRandomReward());

            return rewards.ToArray();
        }
    }

    public struct WaveInfo
    {
        public int wave;
        public int[] unitId;
        public int[] count;
    }

    protected Dictionary<string, StageInfo> stageInfoDic = new Dictionary<string, StageInfo>();

    protected string stageTable = "Table/stage_info";


    public StageInfoDatabase()
    {
    }

    public StageInfo GetStageInfo(string id, bool isForceStage = false)
    {
        if(stageInfoDic.Count() == 0)
        {
            LoadInfoData();
        }
        if(!isForceStage)
        {
            if(NormalStageSystem.STAGE_TYPE == StageType.ANOTHER_STAGE && id != "-1")
            {
                string anotherStageId = 1 + "-" + id.Split('-')[1];
                id = anotherStageId;
            }
        }
        if (!stageInfoDic.ContainsKey(id))
        {
            Debug.LogError($"StageInfoDatabase: StageInfo with id {id} not found. Returning default stage info.");
            return new StageInfo
            {
                world = 0,
                stage = 0,
                reward = new StageReward
                {
                    goldRange = new Vector2Int(0, 0),
                    firstClearReward = new KeyValuePair<int, int>[0],
                    clearRewardAmount = new KeyValuePair<int, int>[0],
                    clearReward = new (int id, int percent, int count)[0],
                    playerExp = 0,
                    nemoExp = 0
                },
            };
        }
        return stageInfoDic[id];
    }
    public int GetStageCount(int world)
    {
        return stageInfoDic.Count(stageInfoDic => stageInfoDic.Value.world == world);
    }
    public int GetWorldCount()
    {
        return stageInfoDic.Max(stageInfoDic => stageInfoDic.Value.world);
    }
    private void AddStageInfoDic(List<Dictionary<string, object>> table)
    {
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
                stageInfoDic.Add(id, new StageInfo()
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
    public virtual void LoadInfoData()
    {
        var table = ReadResource(stageTable);
        AddStageInfoDic(table);
       
        LoadDailyReward();
        LoadTowerReward();
    }
    public void LoadDailyReward()
    {
        DailyDungeonInfoDB dailyDungeonInfoDB = DatabaseCenter.Get<DailyDungeonInfoDB>();

        dailyDungeonInfoDB.GetDailyInfoDic().ToList().ForEach(x =>
        {
            StageReward reward = new StageReward()
            {
                goldRange = new Vector2Int(0, 0),
                firstClearReward = new KeyValuePair<int, int>[1],
                clearRewardAmount = new KeyValuePair<int, int>[1],
                clearReward = new (int id, int percent, int count)[1],
                playerExp = 0,
                nemoExp = 0
            };
            reward.clearRewardAmount[0] = new KeyValuePair<int, int>(1, 100);
            if (x.Key.Split('_')[0] == "Slime")
            {
                reward.clearReward[0] = (12, 1, dailyDungeonInfoDB.GetDailyInfo(x.Key).rewardAmount);
            }
            else if (x.Key.Split('_')[0] == "Fight")
            {
                reward.clearReward[0] = (11, 1, dailyDungeonInfoDB.GetDailyInfo(x.Key).rewardAmount);
            }
            else if (x.Key.Split('_')[0] == "Devil")
            {
                reward.clearReward[0] = (30, 1, dailyDungeonInfoDB.GetDailyInfo(x.Key).rewardAmount);
            }

            stageInfoDic.Add(x.Key, new StageInfo()
            {
                world = 0,
                stage = 0,
                reward = reward,
                stageCostStamina = 0
            });
        });
    }
    public void LoadTowerReward()
    {
        TowerInfoDataBase towerInfoDatabase = DatabaseCenter.Get<TowerInfoDataBase>();

        towerInfoDatabase.towerDataList.ToList().ForEach(x =>
        {
            StageReward reward = new StageReward()
            {
                goldRange = new Vector2Int(0, 0),
                firstClearReward = new KeyValuePair<int, int>[0],
                clearRewardAmount = new KeyValuePair<int, int>[0],
                clearReward = new (int id, int percent, int count)[0],
                playerExp = 0,
                nemoExp = 0
            };
            reward.firstClearReward = new KeyValuePair<int, int>[x.Value.rewardItem.Count];
            for (int i = 0; i < x.Value.rewardItem.Count; i++)
            {
                reward.firstClearReward[i] = new KeyValuePair<int, int>(x.Value.rewardItem[i].id, (int)x.Value.rewardItem[i].value);
            }

            stageInfoDic.Add(x.Key+"Tower", new StageInfo()
            {
                world = 0,
                stage = 0,
                reward = reward,
                stageCostStamina = 0
            });
        });
    }
    public void LoadNullReward()
    {
        StageReward reward = new StageReward()
        {
            goldRange = new Vector2Int(0, 0),
            firstClearReward = new KeyValuePair<int, int>[0],
            clearRewardAmount = new KeyValuePair<int, int>[0],
            clearReward = new (int id, int percent, int count)[0],
            playerExp = 0,
            nemoExp = 0
        };

        stageInfoDic.Add("null", new StageInfo()
        {
            world = 0,
            stage = 0,
            reward = reward,
            stageCostStamina = 0
        });
    }
}
