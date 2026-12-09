using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public struct QuestData
    {
    public int id;
    public string name;
    public string description;

    public int ing;
    public int goal;

    public QuestType questType;
    public QuestRewardType questRewardType;

    public int reward;
}
public class QuestInfoDatabase : Database
{


    private Dictionary<int, QuestData> questDataDic = new Dictionary<int, QuestData>();
    public Dictionary<int, QuestData> QuestDataDic { get { return questDataDic; } }
    public QuestInfoDatabase()
    {
        Load();
    }
    public void Load()
    {
        questDataDic.Clear();

        var table = ReadResource("Table/quest_info");
        
        for (int i = 0; i < table.Count; i++)
        {
            QuestData questData = new QuestData();
            questData.id = GetInt(table[i], "quest_id");
            questData.name = GetString(table[i], "quest_name");
            questData.description = GetString(table[i], "quest_description");
            questData.goal = GetInt(table[i], "quest_goal");
            questData.questType = GetQuestType(GetString(table[i], "quest_type"));
            questData.questRewardType = GetQuestRewardType(GetString(table[i], "quest_reward"));
            questData.reward = GetInt(table[i], "quest_amount");

            questDataDic.Add(questData.id, questData);
        }
    }

    private QuestType GetQuestType(string type)
    {
        switch (type)
        {
            case "일일":
                return QuestType.Daily;
            case "주간":
                return QuestType.Weekly;
            case "상시":
                return QuestType.Endless;
            default:
                return QuestType.Daily;
        }
    }
    private QuestRewardType GetQuestRewardType(string type)
    {
        switch (type)
        {
            case "gold":
                return QuestRewardType.Gold;
            case "dia":
                return QuestRewardType.Dia;
            default:
                return QuestRewardType.Gold;
        }
    }
    public QuestData GetQuestData(int id)
    {
        return QuestDataDic[id];
    }
}
