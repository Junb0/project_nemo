using System;
using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using BigNumber;
using System.Numerics;
public enum TowerConditionType
{
    None = 0,
    KindLimit = 1,

    KindInclude = 2,
    NemoCountLimit = 3,
    NemoRoleLimit = 4,
    NemoPositionLimit = 5,
    EssentialNemo = 6,
    TimeLimit = 7,
    SkillLimit = 8,
    DeadLimit = 9,
    CoolTimeLimit = 10,
}

public struct TowerData
{
    public int bossID;
    public float hp;
    public float attack;
    public TowerConditionType conditionType;
    public string conditionValue;
    public List<ItemArgs> rewardItem;

}


public class TowerInfoDataBase : Database
{
    static public string[] TowerConditionTypeString =
    {
        "없음",
        "편성 불가 종족",
        "편성 가능 종족",
        "편성 인원 제한",
        "편성 가능 역할군",
        "편성 가능 포지션",
        "필수 네모",
        "시간 제한",
        "스킬 제한",
        "사망 제한",
        "쿨타임 저주"
    };
    public Dictionary<string, TowerData> towerDataList = new Dictionary<string, TowerData>();
    public TowerInfoDataBase()
    {
        var table = ReadResource("Stage/StageTowerInfoDatabase");

        for (int i = 0; i < table.Count; i++)
        {
            var towerData = new TowerData();
            string worldStage = GetString(table[i], "stage");
            towerData.bossID = GetInt(table[i], "boss_id");
            towerData.hp = GetFloat(table[i], "hp");
            towerData.attack = GetFloat(table[i], "attack");
            towerData.conditionType = (TowerConditionType)GetInt(table[i], "use_condition_id");
            towerData.conditionValue = GetString(table[i], "use_condition_dummy");
            string reward = GetString(table[i], "first_clear_reward");
            towerData.rewardItem = new List<ItemArgs>();
            if (!string.IsNullOrEmpty(reward))
            {
                string[] rewardSplit = reward.Split('/');
                foreach (var item in rewardSplit)
                {
                    string[] itemSplit = item.Split('-');
                    int itemID = int.Parse(itemSplit[0]);
                    BigInteger itemValue = BigInteger.Parse(itemSplit[1]);
                    towerData.rewardItem.Add(new ItemArgs(itemID, itemValue));
                }
            }

            towerDataList.Add(worldStage, towerData);
        }
    }
    public int GetTowerCount()
    {
        return towerDataList.Count;
    }
    public TowerData GetTowerData(string worldStage)
    {
        if (towerDataList.ContainsKey(worldStage))
        {
            return towerDataList[worldStage];
        }
        else
        {
            Debug.LogError($"TowerInfoDataBase : {worldStage} 데이터가 없습니다.");
            return new TowerData();
        }
    }
}
