    using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using StageFlowElement = StageFlowInfoDatabase.StageFlowElement;
using UniRx;
using System.Linq;
using System.Numerics;
using Google.Protobuf.WellKnownTypes;
using Zenject;
using BackEnd;

public class StageFlowData
{
    public StageDB targetStageDB;
    public StageInfoDatabase stageInfoDatabase;
}

public class StageFlowController : MonoBehaviour
{
    public static string FLOW_KEY;
    public static int WORLD_KEY;
    public static int STAGE_KEY;
    public static string REWARD_KEY;
    public static int ANOTHER_ID = 1;
    public static StageFlowData stageFlowData = new StageFlowData();
    [SerializeField] private NamoDeckCreate namoDeckCreate;
    [SerializeField] private StageClearUI stageClearUI;
    [Inject] private StageEnemySpawner stageEnemySpawner;
    [Inject] private PvpRankSystem pvpRankSystem;
    [SerializeField] private StageMessagePopup stageMessagePopup;
    [SerializeField] private StageResultPanel stageResultPanel;
    [SerializeField] private CameraFocus cameraFocus;
    private StageFlowInfoDatabase.StageFlowElement[] stageFlowElements;
    private int currentStageFlowIndex = 0;
    public ReactiveProperty<int> waveCount = new ReactiveProperty<int>(0);
    public ReactiveProperty<int> maxWave = new ReactiveProperty<int>(0);

    private Subject<Unit> OnFlowStart = new Subject<Unit>();
    private Subject<Unit> OnFlowEnd = new Subject<Unit>();
    public Subject<Unit> OnStageEnd = new Subject<Unit>();

    [Header("TEST CONFIG")]
    [SerializeField] private bool isTest;
    [SerializeField] private string testStageName;
    [SerializeField] private int rewardStage;
    [SerializeField] private int rewardWorld;

    private bool isFlowEnd = false;
    public bool IsFlowEnd
    {
        get { return isFlowEnd; }
    }

    private void Start()
    {
        // if(isTest)
        // {
        //     Observable.Timer(System.TimeSpan.FromSeconds(1)).Subscribe(_ => StartFlow());
        // }
        // else
        // {
        //     StartFlow();
        // }
        EventBroadcaster.Broadcast(new PlayBGM(2));


    }

    public static void SetStageKey(string flowKey, int world, int stage, string rewardKey, StageFlowData stageFlowData)
    {
        FLOW_KEY = flowKey;
        WORLD_KEY = world;
        STAGE_KEY = stage;
        REWARD_KEY = rewardKey;
        StageFlowController.stageFlowData = stageFlowData;
    }

    public void StartFlow()
    {
        waveCount.Value = 1;
        StageFlowInfoDatabase stageFlowInfoDatabase = DatabaseCenter.Get<StageFlowInfoDatabase>();
        stageFlowElements = stageFlowInfoDatabase.GetStageFlowElement(isTest ? testStageName : FLOW_KEY);

        currentStageFlowIndex = 0;
        SetFlow(stageFlowElements[currentStageFlowIndex]);
        OnFlowStart.OnNext(Unit.Default);
    }

    public void SetFlow(StageFlowElement stageFlowElement)
    {
        switch(stageFlowElement.stageCommandType)
        {
            case StageFlowInfoDatabase.StageCommandType.Wait:
                StageFlowInfoDatabase.StageActWait stageActWait = (StageFlowInfoDatabase.StageActWait)stageFlowElement.stageAct;
                switch(stageActWait.waitType)
                {
                    case StageFlowInfoDatabase.WaitType.Time:
                        Observable.Timer(System.TimeSpan.FromSeconds(stageActWait.waitTime)).Subscribe(_ => NextStageFlow());
                        break;
                    case StageFlowInfoDatabase.WaitType.AllEnemyDie:
                        stageEnemySpawner.OnAllEnemyDie.Take(1).Subscribe(_ => NextStageFlow());
                        break;
                }
                break;
            case StageFlowInfoDatabase.StageCommandType.Message:
                StageFlowInfoDatabase.StageActMessage stageActMessage = (StageFlowInfoDatabase.StageActMessage)stageFlowElement.stageAct;
                stageMessagePopup.StartPopup(stageActMessage.message);
                NextStageFlow();
                break;

            case StageFlowInfoDatabase.StageCommandType.Spawn:
                StageFlowInfoDatabase.StageActSpawn stageActSpawn = (StageFlowInfoDatabase.StageActSpawn)stageFlowElement.stageAct;
                stageEnemySpawner.SpawnEnemy(stageActSpawn);
                NextStageFlow();
                break;

            case StageFlowInfoDatabase.StageCommandType.StageEnd:
                // stageClearUI.Open(isTest ? rewardWorld : WORLD_KEY, isTest ? rewardStage : STAGE_KEY);
                OpenStageClear();
                OnStageEnd.OnNext(Unit.Default);
                break;

            case StageFlowInfoDatabase.StageCommandType.AddWave:
                waveCount.Value++;
                NextStageFlow();
                break;

            case StageFlowInfoDatabase.StageCommandType.SetMaxWave:
                StageFlowInfoDatabase.SetMaxWave setMaxWave = (StageFlowInfoDatabase.SetMaxWave)stageFlowElement.stageAct;
                maxWave.Value = setMaxWave.wave;
                NextStageFlow();
                break;

            case StageFlowInfoDatabase.StageCommandType.ResetPosition:
                namoDeckCreate.ResetPosition(); 
                cameraFocus.SetFocus(true);
                Observable.Timer(System.TimeSpan.FromSeconds(2f)).Subscribe(_ => {cameraFocus.SetFocus(false); });
                Observable.Timer(System.TimeSpan.FromSeconds(3f)).Subscribe(_ => NextStageFlow());
                break;
            case StageFlowInfoDatabase.StageCommandType.OnOff:
                StageFlowInfoDatabase.StageActOnOff stageActOnOff = (StageFlowInfoDatabase.StageActOnOff)stageFlowElement.stageAct;
                namoDeckCreate.OnOff(stageActOnOff.onOff);
                NextStageFlow();
                break;
        }
    }

    public void NextStageFlow()
    {
        currentStageFlowIndex++;
        if(currentStageFlowIndex >= stageFlowElements.Length)
        {
            OnFlowEnd.OnNext(Unit.Default);
            return;
        }
        SetFlow(stageFlowElements[currentStageFlowIndex]);
    }

    public void OpenStageFail()
    {
        if(isFlowEnd)
        {
            return;
        }
        AnalyticsLog.StageEnd("stage_fail", StageBinder.normalStageSystem != null ? StageBinder.normalStageSystem.ActIndex : 0);
        if(Time.timeScale != 1)
        {
            Time.timeScale = 1;
        }
        isFlowEnd = true;
        StageResultPanel.ResultFormat resultFormat = new StageResultPanel.ResultFormat();
        StageInfoDatabase stageInfoDatabase = stageFlowData.stageInfoDatabase;

        int ratingPoint = 0;
        if (NormalStageSystem.STAGE_TYPE == StageType.RANKPVP)
        {
            ratingPoint = pvpRankSystem.SetResult(false);
        }

        StageDB stageDB = stageFlowData.targetStageDB;
        if (NormalStageSystem.STAGE_TYPE == StageType.STAGE &&
        stageDB.GetLastClearWorldAndStage().Item1 == NormalStageSystem.GetStageWorld() &&
         stageDB.GetLastClearWorldAndStage().Item2 == NormalStageSystem.GetStageLevel()-1) //TODO 월드 2 처리
        {
            REWARD_KEY = string.Concat(WORLD_KEY, '-', STAGE_KEY > 1 ? STAGE_KEY - 1 : 1);
        }
        else
        {
            REWARD_KEY = "-1";
        }

        if(stageInfoDatabase == null)
        {
            stageInfoDatabase = DatabaseCenter.Get<StageInfoDatabase>();
        }
        StageInfoDatabase.StageInfo stageInfo = stageInfoDatabase.GetStageInfo(REWARD_KEY);

        ApplyStageExp(stageInfo, ref resultFormat);
        resultFormat.isClear = false;
        GiveRewardsAndShowResult(stageInfo, ref resultFormat, false, ratingPoint);
    }
    public void DungeonClearUseKey()
    {
        if(NormalStageSystem.STAGE_TYPE == StageType.DUNGEON)
        {
            ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
            if(REWARD_KEY.Split('_')[0] == "Slime")
            {
               itemsDB.AddItem(40, -1);
            }
            else if(REWARD_KEY.Split('_')[0] == "Fight")
            {
                itemsDB.AddItem(41, -1);
            }
            else if(REWARD_KEY.Split('_')[0] == "Devil")
            {
                itemsDB.AddItem(42, -1);
            }
        }
    }
    public void OpenStageClear()
    {
        if (isFlowEnd)
        {
            return;
        }
        AnalyticsLog.StageEnd("stage_clear", StageBinder.normalStageSystem != null ? StageBinder.normalStageSystem.ActIndex : 0);
        if (NormalStageSystem.STAGE_TYPE == StageType.STAGE) AnalyticsLog.UserProperty("last_clear_stage", NormalStageSystem.STAGE_KEY);
        if (Time.timeScale != 1)
        {
            Time.timeScale = 1;
        }
        if (NormalStageSystem.STAGE_TYPE == StageType.DUNGEON)
            DungeonClearUseKey();

        if (NormalStageSystem.STAGE_TYPE == StageType.STAGE)
        {
            EventBroadcaster.Broadcast(new FlowDot.Events.MissionEvent(MissionType.Stage_clear, 1));
        }
        isFlowEnd = true;

        int ratingPoint = 0;
        if (NormalStageSystem.STAGE_TYPE == StageType.RANKPVP)
        {
            ratingPoint = pvpRankSystem.SetResult(true);
        }

        StageResultPanel.ResultFormat resultFormat = new StageResultPanel.ResultFormat();
        StageInfoDatabase stageInfoDatabase = stageFlowData.stageInfoDatabase;
        if(stageInfoDatabase == null)
        {
            stageInfoDatabase = DatabaseCenter.Get<StageInfoDatabase>();
        }
        StageInfoDatabase.StageInfo stageInfo = stageInfoDatabase.GetStageInfo(REWARD_KEY);

        ApplyStageExp(stageInfo, ref resultFormat);
        resultFormat.isClear = true;

        Debug.Log(REWARD_KEY);
        GiveRewardsAndShowResult(stageInfo, ref resultFormat, true, ratingPoint);
        SaveClearProgress();
    }

    /// <summary>덱 유닛과 플레이어에게 스테이지 경험치를 주고 결과 화면 형식에 기록한다(클리어·실패 공통). ResultFormat은 구조체라 ref로 받는다.</summary>
    private void ApplyStageExp(StageInfoDatabase.StageInfo stageInfo, ref StageResultPanel.ResultFormat resultFormat)
    {
        NemoInfoDatabase nemoInfoDatabase = DatabaseCenter.Get<NemoInfoDatabase>();
        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();

        int[] ids = namoDeckCreate.NamoKeyDic.Values.ToArray();
        Namo[] namos = namoDeckCreate.NamoKeyDic.Keys.ToArray();
        resultFormat.unitFormats = new StageResultPanel.ResultFormat.UnitFormat[ids.Length];

        PlayerLevelDB playerLevelDB = DatabaseCenter.Get<PlayerLevelDB>();
        PlayerLevelInfoDatabase playerLevelInfoDatabase = DatabaseCenter.Get<PlayerLevelInfoDatabase>();

        OutGameValueDatabase outGameValueDatabase = DatabaseCenter.Get<OutGameValueDatabase>();
        float addExpPercentage = outGameValueDatabase.GetValue(OutGameValueDatabase.OutGameValueType.AddNemoEXP).value1 / 100f;
        
        for (int i = 0; i < ids.Length; ++i)
        {
            UserNemoDB.NemoData userNemoData = userNemoDB.GetNemoData(ids[i]);
            int beforeLevel = userNemoData.level;
            BigInteger beforeExp = userNemoData.exp;
            int afterLevel = beforeLevel;
            BigInteger afterExp;
            if (userNemoDB.IsMaxLevel(ids[i]))
            {
                afterExp = beforeExp;
            }
            else
            {
                afterExp = beforeExp + (stageInfo.reward.nemoExp + (int)(stageInfo.reward.nemoExp * addExpPercentage));
            }
            Debug.Log("EXP: " + stageInfo.reward.nemoExp + " ADD: " + (int)(stageInfo.reward.nemoExp * addExpPercentage) + " TOTAL: " + afterExp);

            nemoInfoDatabase.ValidateLevelUp(ref afterLevel, ref afterExp);
            resultFormat.unitFormats[i].unitID = ids[i];
            resultFormat.unitFormats[i].preLevel = beforeLevel;
            resultFormat.unitFormats[i].preExp = (int)beforeExp;
            resultFormat.unitFormats[i].postLevel = afterLevel;
            resultFormat.unitFormats[i].postExp = (int)afterExp;
            resultFormat.unitFormats[i].totalDealt = (int)namos[i].GetDamageScore();

            userNemoDB.SetLevel(ids[i], afterLevel);
            userNemoDB.SetExp(ids[i], afterExp);
        }

        int beforePlayerLevel = playerLevelDB.GetPlayerLevel();
        int beforePlayerExp = playerLevelDB.GetPlayerExp();
        int afterPlayerLevel = beforePlayerLevel;
        int afterPlayerExp = beforePlayerExp + stageInfo.reward.playerExp;

        playerLevelInfoDatabase.ValidateLevelUp(ref afterPlayerLevel, ref afterPlayerExp);
        playerLevelDB.SetPlayerLevel(afterPlayerLevel, afterPlayerExp);


        resultFormat.prePlayerLevel = beforePlayerLevel;
        resultFormat.prePlayerExp = beforePlayerExp;
        resultFormat.postPlayerLevel = afterPlayerLevel;
        resultFormat.postPlayerExp = afterPlayerExp;
    }

    /// <summary>
    /// 보상을 굴려 지급하고 결과 화면을 연다(클리어·실패 공통). 모드별 추가 보상은 AddModeRewards에 있다.
    /// 스테이지 골드와 PVP 점수는 지급 목록에 넣지 않고 화면 표시용으로만 붙인다(기존 동작).
    /// </summary>
    private void GiveRewardsAndShowResult(StageInfoDatabase.StageInfo stageInfo, ref StageResultPanel.ResultFormat resultFormat, bool isClear, int ratingPoint)
    {
        List<KeyValuePair<int, ItemsData>> rewards = new List<KeyValuePair<int, ItemsData>>();
        KeyValuePair<int, ItemsData>[] itemRewards = stageInfo.reward.GetRandomReward(isClear && IsFirstClear());

        rewards.AddRange(itemRewards);

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        AddModeRewards(isClear, rewards, itemsDB);

        for (int i = 0; i < rewards.Count; ++i)
        {
            itemsDB.AddItem(rewards[i].Key, rewards[i].Value.value);
        }
        // Add Stage Gold
        if(StageSpecialStat.goldCount > 0)
        rewards.Add(new KeyValuePair<int, ItemsData>(11, new ItemsData { value = StageSpecialStat.goldCount }));

        if (NormalStageSystem.STAGE_TYPE == StageType.RANKPVP)
        {
            rewards.Add(new KeyValuePair<int, ItemsData>(32, new ItemsData { value = ratingPoint }));
        }

        resultFormat.rewardItems = rewards.ToArray();

        stageResultPanel.SetFormat(resultFormat);
        stageResultPanel.gameObject.SetActive(true);
    }

    /// <summary>모드별 추가 보상과 재화 소모. 지급 목록(rewards)에 넣으면 이어서 지급된다.</summary>
    private void AddModeRewards(bool isClear, List<KeyValuePair<int, ItemsData>> rewards, ItemsDB itemsDB)
    {
        if (isClear)
        {
            // Add Items
            if (NormalStageSystem.STAGE_TYPE == StageType.STAGE && NormalStageSystem.GetStageWorld() == 1000 && NormalStageSystem.GetStageLevel() != (AnotherWorldStageSystem.MAX_STAGE + 1))
            {
                rewards.Add(new KeyValuePair<int, ItemsData>(124, new ItemsData { value = 100 }));//이벤트 코인
                rewards.Add(new KeyValuePair<int, ItemsData>(125, new ItemsData { value = 30 }));//이벤트 정수
                itemsDB.AddItem(126, -1);//이벤트 입장권 소모
            }

            if(NormalStageSystem.STAGE_TYPE == StageType.ANOTHER_STAGE)
            {
                int costStamina = stageFlowData.stageInfoDatabase.GetStageInfo(REWARD_KEY).stageCostStamina;
                itemsDB.AddItem(43, -costStamina);
            }
        }

        if(NormalStageSystem.STAGE_TYPE == StageType.RANKPVP)
        {
            PvpTierDatabase pvpTierDatabase = DatabaseCenter.Get<PvpTierDatabase>();
            int point = isClear ? pvpRankSystem.GetMyTierData().victory_coin : pvpRankSystem.GetMyTierData().defeat_coin;

            rewards.Add(new KeyValuePair<int, ItemsData>(35, new ItemsData { value =  point}));
        }
    }

    /// <summary>클리어 후 모드별 진행 저장(던전 단계, 스테이지 첫 클리어, 어나더 월드, 탑 층).</summary>
    private void SaveClearProgress()
    {
        if (NormalStageSystem.STAGE_TYPE == StageType.DUNGEON)
        {
            if (REWARD_KEY.Split('_')[0] == "Slime")
            {
                DatabaseCenter.Get<DailyDungeonDB>().SetLastClearStage(DailyDungeonDB.DailyDungeonType.Slime, int.Parse(REWARD_KEY.Split('_')[1]));
            }
            else if (REWARD_KEY.Split('_')[0] == "Fight")
            {
                DatabaseCenter.Get<DailyDungeonDB>().SetLastClearStage(DailyDungeonDB.DailyDungeonType.Fight, int.Parse(REWARD_KEY.Split('_')[1]));
            }
            else if (REWARD_KEY.Split('_')[0] == "Devil")
            {
                DatabaseCenter.Get<DailyDungeonDB>().SetLastClearStage(DailyDungeonDB.DailyDungeonType.Devil, int.Parse(REWARD_KEY.Split('_')[1]));
            }
            return;
        }

        StageDB stageDB = stageFlowData.targetStageDB;
        bool isStage = NormalStageSystem.STAGE_TYPE == StageType.STAGE || NormalStageSystem.STAGE_TYPE == StageType.ANOTHER_STAGE;

        if (IsFirstClear() && isStage && NormalStageSystem.GetStageWorld() < 1000)//1000이상은 이벤트 스테이지
        {
            if(NormalStageSystem.STAGE_TYPE != StageType.ANOTHER_STAGE)
                stageDB.SetLastClearStage(WORLD_KEY, STAGE_KEY, NormalStageSystem.stageInfo.isHardMode);
            else
            {
                stageDB.SetLastClearStage(WORLD_KEY, STAGE_KEY, false, false);
                Param param = new Param();
                param.Add("anotherId", ANOTHER_ID);
                param.Add("stageKey", string.Concat(WORLD_KEY, '-', STAGE_KEY));
                Backend.GameLog.InsertLogV2("AnotherStageClear", param);
            }
            if (NormalStageSystem.STAGE_TYPE == StageType.STAGE)
            {
                stageDB.ResetClearWave();
            }

            if(NormalStageSystem.STAGE_TYPE == StageType.ANOTHER_STAGE)
            {
                EventBroadcaster.Broadcast<FlowDot.Events.MissionEvent>(new FlowDot.Events.MissionEvent(MissionType.Another_story_last_clear, 1));
            }
        }
        else if (NormalStageSystem.STAGE_TYPE == StageType.STAGE && NormalStageSystem.GetStageWorld() == 1000 && NormalStageSystem.GetStageLevel() <= AnotherWorldStageSystem.MAX_STAGE)//TODO
        {
            AnotherWorldStageSystem.ClearStageStatic(STAGE_KEY);
        }
        else if(NormalStageSystem.STAGE_TYPE == StageType.TOWER && IsFirstClear())
        {
            TowerDB towerDB = DatabaseCenter.Get<TowerDB>();
            towerDB.SaveTowerLastClearFloor(int.Parse(TowerSystem.STAGE_KEY));
        }
        //stageDB.SetClearStar(WORLD_KEY, STAGE_KEY, 3);
    }
    public void OpenStageClearEvent(int score)
    {
        if (isFlowEnd)
        {
            return;
        }
        if (Time.timeScale != 1)
        {
            Time.timeScale = 1;
        }
        
        isFlowEnd = true;

        Debug.Log("REWARD_KEY: " + REWARD_KEY);
        StageInfoDatabase stageInfoDatabase = stageFlowData.stageInfoDatabase;
        StageInfoDatabase.StageInfo stageInfo = stageInfoDatabase.GetStageInfo(REWARD_KEY);

        
        Namo[] namos = namoDeckCreate.NamoKeyDic.Keys.ToArray();

        StageRewardDB stageRewardDB = DatabaseCenter.Get<StageRewardDB>();
        StageRewardDB.StageRewardResultFormat resultFormat = stageRewardDB.GetReward(namoDeckCreate.NamoKeyDic.Values.ToArray(), stageInfo, score);

        for(int i = 0; i < resultFormat.unitFormats.Length; ++i)
        {
            resultFormat.unitFormats[i].totalDealt = (int)namos[i].GetDamageScore();
        }
        resultFormat.prePlayerExp = resultFormat.postPlayerExp;
        resultFormat.prePlayerLevel = resultFormat.postPlayerLevel;
        resultFormat.rewardItems.Clear();

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        itemsDB.AddItem(resultFormat.rewardItems);
        // Add Stage Gold
        ItemArgs addStageGold = new ItemArgs(11, StageSpecialStat.goldCount );
        resultFormat.rewardItems.Add(addStageGold);

        //
        ItemArgs scoreItemArgs = new ItemArgs(104, score);
        resultFormat.rewardItems.Add(scoreItemArgs);

        stageResultPanel.SetFormat(resultFormat.ParseToResultFormat());
        stageResultPanel.gameObject.SetActive(true);
    }

    public bool IsFirstClear()
    {
        if (NormalStageSystem.STAGE_TYPE == StageType.TOWER)
        {
            TowerDB towerDB = DatabaseCenter.Get<TowerDB>();
            return int.Parse(TowerSystem.STAGE_KEY) > towerDB.GetTowerLastClearFloor();
        }
        if (WORLD_KEY == -1 || STAGE_KEY == -1)
        {
            Debug.LogError("Invalid stage key");
            return false;
        }
        // StageDB stageDB;
        // if(NormalStageSystem.stageInfo.isHardMode == false)
        // {
        //     stageDB = DatabaseCenter.Get<StageDB>();
        // }
        // else
        // {
        //     stageDB = DatabaseCenter.Get<HardStageDB>();
        // }

        if(stageFlowData.targetStageDB == null)
        {
            Debug.LogError("Stage DB is null");
            return false;
        }
        return !stageFlowData.targetStageDB.IsClearedStage(WORLD_KEY, STAGE_KEY);
    }
}
