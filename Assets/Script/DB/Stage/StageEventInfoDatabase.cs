using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;



public abstract class StageEvent
{
    public int id;
    public string name;
    public string desc;
    public EventSelect[] selectDesc;
    public int selectIndex = -1;
    public Subject<int> onEndActSubject = new Subject<int>();

    public StageEvent(StageEventData data)
    {
        id = data.id;
        name = data.name;
        desc = data.desc;
        selectDesc = data.selectDesc;
    }
    public abstract void Init();
}


public abstract class StageRewardEvent : StageEvent
{
    public StageRewardEvent(StageEventData data) : base(data) {}
    public IStageReward stageReward;
    public abstract void Reload();
}
public abstract class StageNormalEvent : StageEvent
{
    public StageNormalEvent(StageEventData data) : base(data) {}
}


public struct StageEventData
{
    public int id;
    public string name;
    public string desc;
    public EventSelect[] selectDesc;
}
public struct EventSelect
{
    public string desc;
    public int chance;
    public string effectStr;
    public string successStr;
    public string failStr;
}


public class StageEventInfoDatabase : Database
{
    public Dictionary<int, StageEventData> STAGE_EVENT;
    public StageEventInfoDatabase()
    {
        LoadStageEvent();
    }
    public void LoadStageEvent()
    {
        var table = ReadResource("Table/stage_event");
        STAGE_EVENT = new Dictionary<int, StageEventData>();

        Debug.Log("StageEventInfoDatabase LoadStageEvent table.Count : " + table.Count);
        for(int i = 0; i < table.Count; ++i)
        {
            StageEventData stageEventData = new StageEventData();
            
            stageEventData.id = GetInt(table[i], "id");
            stageEventData.name = GetString(table[i], "name");
            stageEventData.desc = GetString(table[i], "desc");
            stageEventData.selectDesc = new EventSelect[3];
            
            /*for(int j=1;j<4;j++)
            {
                EventSelect eventSelect = new EventSelect();
                eventSelect.desc = GetString(table[i], "Select"+j+"Desc");
                eventSelect.chance = GetInt(table[i], "Select"+j+"Chance");
                eventSelect.effectStr = GetString(table[i], "Select"+j+"Effect");
                eventSelect.successStr = GetString(table[i], "Select"+j+"Succes");
                eventSelect.failStr = GetString(table[i], "Select"+j+"Fail");
                stageEventData.selectDesc[j-1] = eventSelect;
            }*/
            STAGE_EVENT.Add(stageEventData.id, stageEventData);
            Debug.Log("StageEventInfoDatabase LoadStageEvent id : " + stageEventData.id);
        }
    }
    public StageEvent GetStageEvent(int id)
    {
        return StageEventList.CreateEvent(STAGE_EVENT[id]);
    }
    public StageRewardEvent GetStageRewardEvent(int id)
    {
        return StageRewardList.CreateEvent(STAGE_EVENT[id]);
    }

}
