using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class DockInfoDatabase : Database
{
    public struct DockReward
    {
        public float percent;
        public int id;
        public Vector2Int count;
    }
    public struct DockInfoData
    {
        public int id;
        public string name;
        //per:count$per:count$...
        public KeyValuePair<int,int>[] rewardCountRatio; 
        //per:name:count$per:name:count$...
        public DockReward[] dockRewards;
        public int time;

        public int GetEquipCount()
        {
            int maxCount = rewardCountRatio.Max(x => x.Value);
            int equipMaxCount = dockRewards.Where(x => x.id >= 5000).Max(x => x.count.y);
            return maxCount * equipMaxCount;
        }

        public int GetRandomRewardCount()
        {
            int total = 0;
            for (int i = 0; i < rewardCountRatio.Length; i++)
            {
                total += rewardCountRatio[i].Key;
            }
            int random = Random.Range(0, total);
            int sum = 0;
            for (int i = 0; i < rewardCountRatio.Length; i++)
            {
                sum += rewardCountRatio[i].Key;
                if (random < sum)
                {
                    return rewardCountRatio[i].Value;
                }
            }
            return 0;
        }

        public KeyValuePair<int, ItemsData>[] GetRandomReward()
        {
            int rewardCount = GetRandomRewardCount();

            List<KeyValuePair<int, ItemsData>> rewards = new List<KeyValuePair<int, ItemsData>>();
            
            for(int rc = 0; rc < rewardCount; ++rc)
            {
                float total = 0;
                for (int i = 0; i < dockRewards.Length; i++)
                {
                    total += dockRewards[i].percent;
                }
                float random = Random.Range(0, total);
                float sum = 0;
                for (int i = 0; i < dockRewards.Length; i++)
                {
                    sum += dockRewards[i].percent;
                    if (random < sum)
                    {
                        if(dockRewards[i].id >= 5000)
                        {
                            rewards.AddRange(
                                    GetRandomEquipmentId(dockRewards[i].id,
                                        Random.Range(dockRewards[i].count.x, dockRewards[i].count.y + 1)));
                        }
                        else
                        {
                            DockReward copyReward = dockRewards[i];
                            int targetIndex = rewards.FindIndex(x => x.Key == copyReward.id);
                            if (targetIndex != -1)
                            {
                                rewards[targetIndex].Value.value += Random.Range(dockRewards[i].count.x, dockRewards[i].count.y + 1);
                            }
                            else
                            {
                                ItemsData itemsData = new ItemsData();
                                itemsData.value = Random.Range(dockRewards[i].count.x, dockRewards[i].count.y + 1);
                                rewards.Add(new KeyValuePair<int, ItemsData>(dockRewards[i].id, itemsData));
                            }
                        }
                    }
                }
            }
            return rewards.ToArray();
        }

        public KeyValuePair<int, ItemsData>[] GetRandomEquipmentId(int grade, int count)
        {
            List<KeyValuePair<int, ItemsData>> rewards = new List<KeyValuePair<int, ItemsData>>();
            grade -= 5000;
            grade = grade % 10;
            Debug.Log("Grade: " + grade);

            EquipmentInfoDatabase equipmentInfoDatabase = DatabaseCenter.Get<EquipmentInfoDatabase>();

            EquipmentInfoDatabase.EquipmentInfoData[] equipmentInfos = equipmentInfoDatabase.GetEquipmentInfoDataToGrade(grade);
            for(int i = 0; i < count; ++i)
            {
                rewards.Add(new KeyValuePair<int, ItemsData>(equipmentInfos[Random.Range(0, equipmentInfos.Length)].id, new ItemsData(){value = 1}));
            }

            return rewards.ToArray();
        }
    }

    private Dictionary<int, DockInfoData> dockInfoDataDic = new Dictionary<int, DockInfoData>();
    public Dictionary<int, DockInfoData> DockInfoDataDic { get { return dockInfoDataDic; } }

    public DockInfoDatabase()
    {
        Load(ReadResource("Table/dock_info"));
    }
    public void Load(List<Dictionary<string, object>> _datas)
    {
        for (int i = 0; i < _datas.Count; i++)
        {
            DockInfoData dockInfoData = new DockInfoData();
            dockInfoData.id = int.Parse(_datas[i]["id"].ToString());
            dockInfoData.name = _datas[i]["name"].ToString();
            dockInfoData.time = int.Parse(_datas[i]["time"].ToString());

            string[] rewardCountRatio = _datas[i]["reward_count_ratio"].ToString().Split('$');
            dockInfoData.rewardCountRatio = new KeyValuePair<int, int>[rewardCountRatio.Length];
            for (int j = 0; j < rewardCountRatio.Length; j++)
            {
                string[] rewardCount = rewardCountRatio[j].Split(':');
                dockInfoData.rewardCountRatio[j] = new KeyValuePair<int, int>(int.Parse(rewardCount[0]), int.Parse(rewardCount[1]));
            }

            string[] dockRewards = _datas[i]["dock_rewards"].ToString().Split('$');
            dockInfoData.dockRewards = new DockReward[dockRewards.Length];
            for (int j = 0; j < dockRewards.Length; j++)
            {
                Debug.Log("Load: " + dockInfoData.name);
                string[] dockReward = dockRewards[j].Split(':');
                float.TryParse(dockReward[0], out dockInfoData.dockRewards[j].percent);
                dockInfoData.dockRewards[j].id = int.Parse(dockReward[1]);

                string[] randCount = dockReward[2].Split('-');
                if(randCount.Length == 1)
                {
                    dockInfoData.dockRewards[j].count = new Vector2Int(int.Parse(randCount[0]), int.Parse(randCount[0]));
                }
                else
                {
                    dockInfoData.dockRewards[j].count = new Vector2Int(int.Parse(randCount[0]), int.Parse(randCount[1]));
                }
            }

            dockInfoDataDic.Add(dockInfoData.id, dockInfoData);
        }
    }

    public DockInfoData GetDockInfoData(int _id)
    {
        DockInfoData dockInfoData;
        dockInfoDataDic.TryGetValue(_id, out dockInfoData);
        return dockInfoData;
    }

    public int GetDockInfoDataCount()
    {
        return dockInfoDataDic.Count;
    }

    public Dictionary<int, DockInfoData> GetDockInfoDataDic()
    {
        return dockInfoDataDic;
    }

    public void SetDockInfoDataDic(Dictionary<int, DockInfoData> _dockInfoDataDic)
    {
        dockInfoDataDic = _dockInfoDataDic;
    }
}
