using System;
using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;

public class StageFlow
{
    public List<Wave> waves;
    public List<int> traitID;
    public int totalReward;
    // 적 체력 · 공격 곡선의 웨이브 분모(한 판을 몇 웨이브로 보나). 모바일판 데이터는 줄이 없어 60. 스팀판 판은 txt에 "curvewaves = 12"처럼 쓴다.
    public int curveWaves = StageWaveEnemySpawn.MOBILE_CURVE_WAVES;
    public StageFlow()
    {
        waves = new List<Wave>();
        eventTable = new List<int>();
    }
    public List<int> eventTable;
}
public interface Wave
{

}
public class BattleWave : Wave
{
    public List<Data> enemyIDs;
    public Form form;
    public int reward;
    public BattleWave()
    {
        enemyIDs = new List<Data>();
        form = new Form();
        reward = 0;
    }
    public struct Data
    {
        public int id;
        public float size;
        public float attack;
        public float hp;
        public bool elite; // 스팀 원정 등급 8: 스킬을 쓰는 적(SteamMission)
        public NemoInfoDatabase.NemoStatData statData;
    }
}
public class EventBaseWave : Wave
{
    public List<StageEvent> events;
    public List<int> amount;
    public EventBaseWave()
    {
        events = new List<StageEvent>();
        amount = new List<int>();
    }
    public StageEvent GetChanceEvent()
    {
        int total = 0;
        for (int i = 0; i < events.Count; ++i)
        {
            total += amount[i];
        }
        int rand = StageSeedSystem.RandomInt(0, total);
        int sum = 0;
        for (int i = 0; i < events.Count; ++i)
        {
            sum += amount[i];
            if (rand < sum)
            {
                return events[i];
            }
        }
        return null;
    }
}
public class EventWave : EventBaseWave
{
    public EventWave() : base()
    {
    }
}

public class BossWave : Wave
{
    public int bossID;
    public int pos;
    public int reward;
}
public class ScoreWave : Wave
{
}
public class RewardWave : EventBaseWave
{
    public RewardWave() : base()
    {
    }
}
public class BossData
{
    public float hp;
    public float attack;
    public float size;
    public float attackSpeed;
    public int id;
    public BossData()
    {
        hp = 0;
        attack = 0;
        size = 0;
        attackSpeed = 0;
        id = 0;
    }
    public BossData(float hp, float attack, float size, float attackSpeed, int id)
    {
        this.hp = hp;
        this.attack = attack;
        this.size = size;
        this.attackSpeed = attackSpeed;
        this.id = id;
    }
}
[DatabaseDependency(typeof(StagePatternInfoDatabase))]
public class StageStepInfoDatabase : Database
{
    public StageFlow GetStageStep(string stageName,  StageInfoDatabase stageInfoDB, StageType stageType)
    {
        if(stageType == StageType.INFINITY_STAGE)
        {
            return GetInfinityStageStep(stageName, stageInfoDB);
        }
        else
        {
            return GetStageStepData(stageName, stageInfoDB, stageType == StageType.ANOTHER_STAGE);
        }
    }
    public StageFlow GetInfinityStageStep(string stageName, StageInfoDatabase stageInfoDB)
    {
        Debug.Log("GetInfinityStageStep: " + stageName);

        DateTime date = BackEndManager.Instance.GetCurrentServerTime();

        
        // 기준 월요일 (0주차 시작일)
        DateTime startDate = new DateTime(2026, 5, 25); // 월요일

        int weekIndex = (int)((date.Date - startDate).TotalDays / 7) % 8;

        stageName = stageName.Replace("-","_");
        string[] stageNames = stageName.Split('_');
        stageName = stageNames[0] + "_" + (int.Parse(stageNames[1]) + weekIndex).ToString();
        
        StageFlow stageFlow = GetStageStepData(stageName, stageInfoDB);
        stageFlow.totalReward = 1;
        List<Wave> originalWaves = new List<Wave>(stageFlow.waves);
        for(int i=0;i<20;i++)
        {
            foreach(var wave in originalWaves)
            {
                stageFlow.waves.Add(wave);
            }
        }
        return stageFlow;
    }
    public StageFlow GetStageStepData(string stageName, StageInfoDatabase stageInfoDB, bool anotherStage = false)
    {
        
        AnotherStageInfoDatabaseFactory anotherStageInfoDatabaseFactory = DatabaseCenter.Get<AnotherStageInfoDatabaseFactory>();
        if(anotherStage)
        {
            stageInfoDB = anotherStageInfoDatabaseFactory.GetAnotherStoryStageInfoDB(NormalStageSystem.GetStageWorld());
        }
        stageName = stageName.Replace("-","_");
        TextAsset textAsset = (anotherStage ? null : SteamDevRun.LoadOverride()) ?? AddressableLoader.Load<TextAsset>((anotherStage?"A":"" ) + "Stage/stage_" + stageName);
        StagePatternInfoDatabase stagePatternInfoDB = DatabaseCenter.Get<StagePatternInfoDatabase>();

        StageFlow stageFlow = new StageFlow();

        string[] lines = textAsset.text.Split('\n');

        Debug.Log("LOAD: " + lines.Length);

        Wave wave = null;

        bool eventTable = false;
        string steamTrait = null;


        stageFlow.eventTable = new List<int>();
        StageWorldDataBase stageWorldDataDB = DatabaseCenter.Get<StageWorldDataBase>();
        StageAnotherWorldDataBase stageAnotherWorldDataBase = DatabaseCenter.Get<StageAnotherWorldDataBase>();
        string[] eventIDs = stageInfoDB.GetStageInfo(stageName.Replace("_","-")).eventList.Split('/');
        
        for (int j = 0; j < eventIDs.Length; ++j)
        {
            string[] temp = eventIDs[j].Split(':');
            for (int k = 0; k < int.Parse(temp[1]); ++k)
            stageFlow.eventTable.Add(int.Parse(temp[0]));
        }
        
        List<int> worldEventList;
        if(NormalStageSystem.STAGE_TYPE == StageType.ANOTHER_STAGE)
        {
            worldEventList = stageAnotherWorldDataBase.GetWorldEvents(NormalStageSystem.GetStageWorld());
        }
        else
        {
            worldEventList = stageWorldDataDB.GetWorldEvents(NormalStageSystem.GetStageWorld(), NormalStageSystem.stageInfo.isHardMode);
        }

        //없는 이벤트 추가
        if (!(NormalStageSystem.GetStageWorld() == 1 && NormalStageSystem.GetStageLevel() < 5))
        {

            StageEventInfoDatabase stageEventInfoDB = DatabaseCenter.Get<StageEventInfoDatabase>();
            foreach (var i in stageEventInfoDB.STAGE_EVENT)
            {
                if (!stageFlow.eventTable.Contains(i.Key) && worldEventList.Contains(i.Key) && i.Key < 1000)
                {
                    if (i.Key == 16 || i.Key >= 1000) continue; // 16은 상시 나오면 안되는 이벤트

                    for (int j = StageSeedSystem.RandomInt(20, 30); j > 0; j--)
                        stageFlow.eventTable.Add(i.Key);
                }
            }
        }

        for (int i = 0; i < lines.Length; ++i)
        {
            lines[i] = lines[i].Replace("\n", "");
            lines[i] = lines[i].Replace("\r", "");
            lines[i] = lines[i].ToLower();
            string[] commds = lines[i].Split(' ');

            /*if(eventTable)
            {
                if (commds[0] == "end")
                {
                    eventTable = false;
                }
                else
                {
                    for(int j = 0; j < int.Parse(commds[2]);j++)
                    stageFlow.eventTable.Add(int.Parse(commds[0]));
                }
                continue;
            }*/





            if (string.IsNullOrWhiteSpace(commds[0]))
            {
                continue;
            }
            else if (commds[0] == "//")
            {
                continue;
            }
            else if (commds[0] == "wave")
            {
                continue;
            }
            else if (commds[0] == "totalreward")
            {
                //stageFlow.totalReward = int.Parse(commds[2]);
            }
            else if (commds[0] == "curvewaves")
            {
                stageFlow.curveWaves = int.Parse(commds[2]);
            }
            else if (commds[0] == "steamtrait")
            {
                // 스팀판: 등장 속성. 모바일 txt의 "Trait" 줄은 아래에서 stage_info 값으로 덮이므로 따로 둔다. "random"이면 10종 중 5종.
                steamTrait = commds[2];
            }
            else if (commds[0] == "eventlist")
            {
                //eventTable = true;
            }
            else if (commds[0] == "trait")
            {
                stageFlow.traitID = new List<int>();
                string[] traitIDs = commds[2].Split('/');
                for (int j = 0; j < traitIDs.Length; ++j)
                {
                    stageFlow.traitID.Add(int.Parse(traitIDs[j]));
                }
            }

            else if (commds[0] == "type")
            {
                if (wave != null)
                {
                    stageFlow.waves.Add(wave);
                    if (wave is EventWave)
                    {
                        if ((wave as EventWave).events.Count == 0)
                        {
                            int r = StageSeedSystem.RandomInt(0, stageFlow.eventTable.Count);
                            StageEvent stageEvent = DatabaseCenter.Get<StageEventInfoDatabase>().GetStageEvent(stageFlow.eventTable[r]);
                            (wave as EventWave).events.Add(stageEvent);
                            (wave as EventWave).amount.Add(1);
                        }
                    }
                }

                if (commds[2] == "battle")
                {
                    wave = new BattleWave();
                }
                else if (commds[2] == "boss")
                {
                    wave = new BossWave();
                }
                else if (commds[2] == "reward")
                {
                    wave = new RewardWave();
                }
                else if (commds[2] == "event")
                {
                    wave = new EventWave();
                }
                else
                {
                    Debug.LogError("Invalid Wave Type");
                }
            }
            else if (commds[0] == "eid")
            {
                if (wave is BattleWave)
                {
                    (wave as BattleWave).enemyIDs = new List<BattleWave.Data>();
                    string[] enemyIDs = commds[1].Split('/');
                    Form form = new Form();
                    bool isForm = false;
                    for (int j = 0; j < enemyIDs.Length; ++j)
                    {
                        if (enemyIDs[j].Contains('-'))
                        {
                            isForm = true;
                            string[] temp = enemyIDs[j].Split('-');
                            (wave as BattleWave).enemyIDs.Add(new BattleWave.Data
                            {
                                id = int.Parse(temp[0]),
                                size = 1,
                                attack = 1,
                                hp = 1
                            }
                            );
                            form.posList.Add(int.Parse(temp[1]));

                        }
                        else
                        {
                            (wave as BattleWave).enemyIDs.Add(new BattleWave.Data
                            {
                                id = int.Parse(enemyIDs[j]),
                                size = 1,
                                attack = 1,
                                hp = 1
                            }
                            );
                        }
                    }
                    if (isForm) (wave as BattleWave).form = form;
                }
                else if (wave is BossWave)
                {
                    (wave as BossWave).bossID = int.Parse(commds[1]);
                }
                else
                {
                    Debug.LogError("Invalid Wave Type");
                }
            }
            else if (commds[0] == "form")
            {
                if (wave is BattleWave)
                {

                    (wave as BattleWave).form = stagePatternInfoDB.GetStagePattern(int.Parse(commds[1]));

                }
                else
                {
                    Debug.LogError("Invalid Wave Type");
                }
            }
            else if (commds[0] == "reward")
            {
                if (wave is BattleWave)
                {
                    (wave as BattleWave).reward = int.Parse(commds[2]);
                    stageFlow.totalReward += int.Parse(commds[2]);
                }
                else if (wave is BossWave)
                {
                    (wave as BossWave).reward = int.Parse(commds[2]);
                    stageFlow.totalReward += int.Parse(commds[2]);
                }
                else
                {
                    Debug.LogError("Invalid Wave Type");
                }
            }
            else if (commds[0] == "case")
            {
                if (wave is EventWave)
                {
                    StageEvent stageEvent = DatabaseCenter.Get<StageEventInfoDatabase>().GetStageEvent(int.Parse(commds[2]));
                    (wave as EventWave).events.Add(stageEvent);
                    (wave as EventWave).amount.Add(int.Parse(commds[3]));
                    //(wave as EventWave).events.Add();
                    //(wave as EventWave).amount.Add(1);
                }
                else if (wave is RewardWave)
                {
                    StageEvent stageEvent = DatabaseCenter.Get<StageEventInfoDatabase>().GetStageRewardEvent(int.Parse(commds[2]));
                    (wave as RewardWave).events.Add(stageEvent);
                    (wave as RewardWave).amount.Add(int.Parse(commds[3]));
                    //(wave as RewardWave).rewards.Add();
                    //(wave as RewardWave).amount.Add(1);
                }
                else
                {
                    Debug.LogError("Invalid Wave Type");
                }
            }

        }
        if(wave != null)
        {
            stageFlow.waves.Add(wave);
        }

        stageName = stageName.Replace("_", "-");

        Debug.Log("StageFlow TraitID Init");
        stageFlow.traitID = new List<int>();
        if (steamTrait != null && steamTrait != "random")
        {
            foreach (string t in steamTrait.Split('/')) stageFlow.traitID.Add(int.Parse(t));
        }
        else if (steamTrait == "random" || stageInfoDB.GetStageInfo(stageName).trait == "")
        {
            int[] traitID = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            //셔플
            for (int i = 0; i < traitID.Length; i++)
            {
                int r = StageSeedSystem.RandomInt(i, traitID.Length);
                int temp = traitID[i];
                traitID[i] = traitID[r];
                traitID[r] = temp;
            }
            for (int j = 0; j < 5; ++j)
            {
                stageFlow.traitID.Add(traitID[j]);
            }
        }
        else
        {
            string[] traitIDs = stageInfoDB.GetStageInfo(stageName).trait.Split('/');
            for (int j = 0; j < traitIDs.Length; ++j)
            {
                stageFlow.traitID.Add(int.Parse(traitIDs[j]));
            }
        }
        Debug.Log("StageFlow TraitID Init Complete" + stageFlow.traitID.Count);
        SteamMission.Prepare(stageFlow); // 스팀판: 엘리트 웨이브 · 끝없는 원정


        return stageFlow;
    }

}
