using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using CodeStage.AntiCheat.Detectors;
using Zenject;
// using BackEnd.Quobject.SocketIoClientDotNet.Client;


public interface IWaveSystem
{
    public void StartWave(Wave wave, int waveIndex);
    public Subject<int> OnEndActSubject { get; }
}
public interface IWaveGoldSystem : IWaveSystem
{
    public void SetGold(int gold);
}
[System.Serializable]
public class ActData
{
    public List<int> unitID;

    public BossData bossData;
}
public enum StageType
{
    STAGE,
    DUNGEON,
    GUILDRAID,
    PVP,
    RANKPVP,
    STAGE_CONTINUE,
    EVENT,
    TOWER,
    QUIZ,
    ANOTHER_STAGE,
    INFINITY_STAGE,

}

public class NormalStageSystem : MonoBehaviour, Iinit
{
    public enum State
    {
        WAIT,
        REVIVEWAIT,
    }
    public static bool IsStage()
    {
        if(STAGE_TYPE == StageType.STAGE || 
        STAGE_TYPE == StageType.STAGE_CONTINUE ||
        STAGE_TYPE == StageType.ANOTHER_STAGE ||
        STAGE_TYPE == StageType.INFINITY_STAGE)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public class StageInfo
    {
        public bool isHardMode = false;
        public bool isSideStage = false;
    }

    public static string STAGE_KEY = "1-1";
    public static StageType STAGE_TYPE = StageType.STAGE;
    public static IStageRule STAGE_RULE;
    public static int STAGE_SEED;
    public static StageInfo stageInfo = new StageInfo();
    public static bool STAGE_GAMEOVER = true;
    [SerializeField] private StageFlowController stageFlowController;
    private IWaveSystem[] waveSystem;

    [SerializeField] private StageBattleWaveSystem stageBattleWaveSystem;
    [SerializeField] private StageEventSystem stageEventSystem;
    [SerializeField] private StageRewardSystem stageRewardSystem;

    [SerializeField] private StageWaveUI stageWaveUI;

    [SerializeField] private StageFlow currentStageData;

    [SerializeField] private ManaShopSystem manaShopSystem;
    [SerializeField] private CameraFocus cameraFocus;
    [SerializeField] private NamoDeckCreate namoDeckCreate;

    [Inject] private StageEnemySpawner stageEnemySpawner;

    public bool isRevive = false;
    private static State state = State.WAIT;
    public static State GetState()
    {
        return state;
    }


    public Subject<int> OnMainManaPlusSubject = new Subject<int>();
    public Subject<Wave[]> OnNextWaveSubject = new Subject<Wave[]>();
    public Subject<Unit> OnStartWaveFrontSubject = new Subject<Unit>();
    public Subject<Unit> OnEndStageSubject = new Subject<Unit>();

    public Wave[] Waves
    {
        get
        {
            return currentStageData.waves.ToArray();
        }
    }
    public StageReload stageReload;
    [Inject] private PopupAgent popupAgent;

    private int actIndex = 0;
    public int ActIndex
    {
        get
        {
            return actIndex;
        }
        set
        {
            actIndex = value;
        }
    }
    int totalGold = 0;

    public readonly int[] manaArr = { 100, 130, 150, 180, 200, 230, 250, 300 };

    public List<int> GetTraitList()
    {
        return currentStageData.traitID;
    }
    public int GetActCount()
    {
        return currentStageData.waves.Count;
    }
    public void AwakeInit()
    {
        AnalyticsLog.StageStart();
        state = State.WAIT;
        STAGE_GAMEOVER = true;
        NemoStageStatGetter.Init();//스테이지 유닛의 추가 스펙 데이터

        //if (GetStageWorld() >= 1001) isRevive = true;//TODO: 임시 이벤트 스테이지 부활방지
        isRevive = STAGE_RULE.UseRevive ? false : true;
        if (SteamMission.NoRevive) isRevive = true; // 스팀판 원정 등급 4부터 무료 부활 없음

        waveSystem = new IWaveSystem[3];
        waveSystem[0] = stageBattleWaveSystem;
        waveSystem[1] = stageEventSystem;
        waveSystem[2] = stageRewardSystem;

        if (STAGE_RULE.UseRandomSeed)
        {
            StageSeedSystem.InitSeed();
            SteamMission.ApplySeed(); // 스팀판 일일 원정: 날짜가 시드
            SteamResume.ApplySeed(); // 스팀판 이어하기: 하던 판의 시드
        }


        stageReload = new StageReload();

        StageInfoDatabase stageInfoDatabase = null;
        if (!IsStage())
        {
            return;
        }
        else
        {
            if(NormalStageSystem.stageInfo.isHardMode)
            {
                stageInfoDatabase = DatabaseCenter.Get<HardStageInfoDatabase>();
                totalGold = stageInfoDatabase.GetStageInfo(NormalStageSystem.STAGE_KEY).reward.goldRange.x;
            }
            else
            {
                stageInfoDatabase = DatabaseCenter.Get<StageInfoDatabase>();
                totalGold = stageInfoDatabase.GetStageInfo(NormalStageSystem.STAGE_KEY).reward.goldRange.x;
            }
            if(StageType.INFINITY_STAGE == STAGE_TYPE)
            {
                totalGold = 1;
            }
        }

        currentStageData = DatabaseCenter.Get<StageStepInfoDatabase>().GetStageStep(STAGE_KEY, stageInfoDatabase, STAGE_TYPE);
        StageWaveEnemySpawn.CurveDenominator = currentStageData.curveWaves;
        if (SteamResume.Pending) actIndex = SteamResume.Saved.act;
        SteamCampaign.OnStageStart(this, stageBattleWaveSystem);

        stageBattleWaveSystem.ActIndexMax = currentStageData.waves.Count - 1;

        stageWaveUI.Init(this);

        for (int i = 0; i < waveSystem.Length; i++)
        {
            waveSystem[i].OnEndActSubject.Subscribe(_ =>
            {
                if (state == State.REVIVEWAIT)
                {
                    return;
                }
                StageNextWave();
            });
        }
        namoDeckCreate.Resurrection();
        namoDeckCreate.ResetPosition();
        namoDeckCreate.DeleteSummonUnit();
    }
    public void LoadInit()
    {
        StageNextWave();
        stageWaveUI.Init(this);
    }
    private void StageNextWave(bool Infinite = false)
    {
        OnStartWaveFrontSubject.OnNext(Unit.Default);
        if (stageFlowController.IsFlowEnd)
        {
            return;
        }
        if (actIndex >= currentStageData.waves.Count)
        {
            OnEndStageSubject.OnNext(Unit.Default);
            stageFlowController.OpenStageClear();
            return;
        }
        SteamResume.Save(this); // 스팀판: 3웨이브마다, 유닛을 다시 소환하기 전
        //manaShopSystem.AddMana(manaArr[actIndex]);
        //manaShopSystem.StartSelect();
        //OnMainManaPlusSubject.OnNext(manaArr[actIndex]);
        namoDeckCreate.Resurrection();
        namoDeckCreate.ResetPosition();
        namoDeckCreate.DeleteSummonUnit();
        cameraFocus.SetFocus(true);

        var list = AttObject.Instances;
        for (int i = list.Count - 1; i >= 0; i--)
        {
            list[i].gameObject.SetActive(false);
        }
        if(Infinite)
        {
            Timer.AddTimer(0.5f, () => { 
                    cameraFocus.SetFocus(false);

                    OnNextWaveSubject.OnNext(currentStageData.waves.ToArray());
            
                    Wave wave = new ScoreWave();
                    (waveSystem[0] as IWaveGoldSystem).SetGold(1);
                    waveSystem[0].StartWave(wave, actIndex);
             });
        }
        else
        {
            Timer.AddTimer(0.5f, () => { cameraFocus.SetFocus(false); AddAct(); });
        }
    }
    public void Start()
    {
        if (!IsStage())
        {
            return;
        }
        namoDeckCreate.OnAllNamoDie.Subscribe(_ =>
        {
            if (STAGE_GAMEOVER == false)
            {
                return;
            }
            SteamMetrics.EndWave("wipe");
            if (isRevive)
            {
                if(STAGE_TYPE == StageType.INFINITY_STAGE)
                { 
                    state = State.REVIVEWAIT;
                    stageEnemySpawner.ClearSpawnedEnemies();
                    --actIndex;
                    Timer.AddTimer(0.5f, () => {
                    state = State.WAIT; 
                    StageNextWave(true); });
                    return;
                }
                OnEndStageSubject.OnNext(Unit.Default);
                stageFlowController.OpenStageFail();
                return;
            }
            state = State.REVIVEWAIT;
            stageEnemySpawner.ClearSpawnedEnemies();
            GameObject G = popupAgent.PushPopup("Stage/StageRevivePopup");
            StageRevivePopup revivePopup = G.GetComponent<StageRevivePopup>();
            revivePopup.Init();
            revivePopup.OnEnd.Subscribe(result =>
            {
                popupAgent.ClosePopup();
                if (result == true)
                {
                    OnEndStageSubject.OnNext(Unit.Default);
                    stageFlowController.OpenStageFail();
                }
                else
                {
                    --actIndex;
                    state = State.WAIT;
                    isRevive = true;
                    StageNextWave();
                }
            }).AddTo(this);

        }
        );
        OnInitPreasureEvent();
        if (SteamResume.Pending)
        {
            SteamResume.Restore(this); // 끝나면 StartSavedWave
            return;
        }
        if (STAGE_TYPE != StageType.STAGE && STAGE_TYPE != StageType.ANOTHER_STAGE && STAGE_TYPE != StageType.INFINITY_STAGE)
        {
            return;
        }
        if (NormalStageSystem.GetStageWorld() < 1000 || (NormalStageSystem.GetStageWorld() == 1000 && NormalStageSystem.GetStageLevel() <= 50))//어나더 월드 임시용 TODO
        {
            OnStartPreasureEvent();
        }
        else
        {
            StartStage();
        }
    }
    public void OnStartPreasureEvent()
    {
        OutGameValueDatabase outGameValueDatabase = DatabaseCenter.Get<OutGameValueDatabase>();
        if (SteamStartGift.ShouldShow)
        {
            SteamStartGift.Show(StartStage); // 스팀판: 보물의 힘(601) 자리에 출발 선물(docs/steam/PLAN.md 2-10)
        }
        else if (outGameValueDatabase.GetValue(OutGameValueDatabase.OutGameValueType.StartStageLegendaryArtifact).value1 <= 0 &&
            outGameValueDatabase.GetValue(OutGameValueDatabase.OutGameValueType.StartStageRandomTrait).value1 <= 0)
        {
            StartStage();
        }
        else
        {
            EventWave wave = new EventWave();
            wave.events.Add(DatabaseCenter.Get<StageEventInfoDatabase>().GetStageEvent(601));
            wave.amount.Add(1);
            waveSystem[1].StartWave(wave, actIndex);
        }
        float hp = outGameValueDatabase.GetValue(OutGameValueDatabase.OutGameValueType.AllNemoStartMaxLife).value1;
        float atk = outGameValueDatabase.GetValue(OutGameValueDatabase.OutGameValueType.AllNemoStartStrength).value1;

        NemoStageStatGetter.AddStat( StatType.Damage, atk);
        NemoStageStatGetter.AddStat( StatType.Hp, hp);
    

    }
    public void OnInitPreasureEvent()
    {
        OutGameValueDatabase outGameValueDatabase = DatabaseCenter.Get<OutGameValueDatabase>();
        float attUp = outGameValueDatabase.GetValue(OutGameValueDatabase.OutGameValueType.ArtifactDiscardStrength).value1;
        NemoStageStatGetter.OnRejectArtifact.Subscribe(_ =>
        {

            NemoStageStatGetter.AddStat(StatType.Damage, attUp);
            NemoStageStatGetter.AddStat(StatType.Hp, attUp);
            
        });
    }

    public void StartStage()
    {
        AddAct();
    }

    /// <summary>스팀판 이어하기: 저장한 자리(StageNextWave의 소환 직전)부터 그대로 잇는다. 웨이브 끝 신호는 저장 전에 이미 나갔으므로 다시 보내지 않는다.</summary>
    public void StartSavedWave()
    {
        namoDeckCreate.Resurrection();
        namoDeckCreate.ResetPosition();
        cameraFocus.SetFocus(true);
        stageWaveUI.Init(this);
        Timer.AddTimer(0.5f, () => { cameraFocus.SetFocus(false); AddAct(); });
    }

    public void AddAct()
    {
        OnNextWaveSubject.OnNext(currentStageData.waves.ToArray());
        Wave wave = currentStageData.waves[actIndex];
        if (wave is BattleWave)
        {
            (waveSystem[0] as IWaveGoldSystem).SetGold(totalGold * (wave as BattleWave).reward / currentStageData.totalReward + 1);
            waveSystem[0].StartWave(wave, actIndex);
        }
        else if (wave is EventWave)
        {
            waveSystem[1].StartWave(wave, actIndex);
        }
        else if (wave is BossWave)
        {
            (waveSystem[0] as IWaveGoldSystem).SetGold(totalGold * (wave as BossWave).reward / currentStageData.totalReward + 1);
            waveSystem[0].StartWave(wave, actIndex);
        }
        else if (wave is RewardWave)
        {
            waveSystem[2].StartWave(wave, actIndex);
        }
        actIndex++;

        if (actIndex == 2)
        {
            PrograssSaveLoad.SaveProgress();
            SaveDataManager.Instance.Save();
        }

        if (NormalStageSystem.GetStageWorld() < 1000)
        {
            StageDB stageDB = DatabaseCenter.Get<StageDB>();
            if(stageInfo.isHardMode == false)
            {
                stageDB = DatabaseCenter.Get<StageDB>();
            }
            else
            {
                stageDB = DatabaseCenter.Get<HardStageDB>();
            }
            stageDB.SetClearWave(NormalStageSystem.GetStageWorld(), NormalStageSystem.GetStageLevel(), actIndex);
        }
    }

    public static int GetStageLevel()
    {
        if (!IsStage())
        {
            return 0;
        }
        string[] arr = STAGE_KEY.Split('-');
        return int.Parse(arr[1]);
    }
    public static int GetStageWorld()
    {
        if (!IsStage())
        {
            return 0;
        }
        string[] arr = STAGE_KEY.Split('-');
        return int.Parse(arr[0]);
    }



}
