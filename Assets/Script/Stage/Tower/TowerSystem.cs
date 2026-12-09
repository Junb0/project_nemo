
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using Zenject;



public class TowerSystem : MonoBehaviour, Iinit
{
    public static string STAGE_KEY;
    [SerializeField] private StageFlowController stageFlowController;
    [SerializeField] private StageBattleWaveSystem stageActSystem;
    [Inject] private StageEnemySpawner stageEnemySpawner;

    [SerializeField] private CameraFocus cameraFocus;

    [SerializeField] private NamoDeckCreate namoDeckCreate;

    [SerializeField] private StageWaveUI stageWaveUI;
    
    [SerializeField] private StageFlow currentStageData;
    [Inject] private BossHP bossHP;

    private int stage;

    public int wave = 0;
    public int maxWave = 0;

    private DailyDungeonDB.DailyDungeonType dailyDungeonType;

    public Subject<int> OnMainManaPlusSubject = new Subject<int>();
    public Subject<Unit> OnChangeMaxWaveSubject = new Subject<Unit>();
    public Subject<Unit> OnChangeWaveSubject = new Subject<Unit>();

    private TowerStage currentTowerStage;
    private Namo bossNamo;
    [SerializeField]
    StageTimerUI timerUI;

    public List<int> GetTraitList()
    {
        return currentStageData.traitID;
    }
    public void Lose()
    {
        Transform t = namoDeckCreate.transform.Find("DamageEffect").Find("NemoList").Find("White");
        for(int i=0;i<t.childCount;i++)
        {
            if(t.GetChild(i).gameObject.activeSelf == false)continue;
            t.GetChild(i).GetComponent<Namo>().SetDie();
        }
    }
    public void AwakeInit()
    {
        if (NormalStageSystem.STAGE_TYPE != StageType.TOWER)
        {
            return;
        }


        wave = 0;
        maxWave = 1;

        OnChangeMaxWaveSubject.OnNext(Unit.Default);

        NemoStageStatGetter.Init();//스테이지 유닛의 추가 스펙 데이터

        //stageWaveUI.Init(stageActSystem);

        namoDeckCreate.OnAllNamoDie.Subscribe(_ =>
        {
            stageFlowController.OpenStageFail();
        });


    }
    [Inject]
    public void Construct()
    {
        if (NormalStageSystem.STAGE_TYPE != StageType.TOWER)
        {
            return;
        }

        
        OutGameValueDatabase outGameValueDatabase = DatabaseCenter.Get<OutGameValueDatabase>();
        float atk = outGameValueDatabase.GetValue(OutGameValueDatabase.OutGameValueType.DailyDungeonStartStrength).value1;

        NemoStageStatGetter.AddStat(StatType.FinalDamage, atk / 100f);
        
        namoDeckCreate.Resurrection();

        stageEnemySpawner.OnAllEnemyDie.Subscribe(_ =>
        {
            wave++;
            OnChangeWaveSubject.OnNext(Unit.Default);
            if(wave >= maxWave)
            {
                Observable.Timer(System.TimeSpan.FromSeconds(1)).Subscribe(__ =>
                {
                    Debug.Log("클리어");
                    stageFlowController.OpenStageClear();
                    return;
                });
            }
            else
            {
                
                cameraFocus.SetFocus(true);
                namoDeckCreate.ResetPosition();
                Timer.AddTimer(0.5f,()=>{cameraFocus.SetFocus(false);});
                SummonEnemy();
            }
        });
        SummonEnemy();
        currentTowerStage = TowerStageFactory.CreateTowerStage(int.Parse(STAGE_KEY), new TowerStageData()
        {
            bossNamo = bossNamo
            , stageEnemySpawner = stageEnemySpawner
        });
    }
    public void SummonEnemy()
    {

        StageFlowInfoDatabase.StageActSpawn stageActSpawn = new StageFlowInfoDatabase.StageActSpawn()
        {
            spawnPreset = -1
        };

        TowerInfoDataBase towerDB = DatabaseCenter.Get<TowerInfoDataBase>();
        var towerData = towerDB.GetTowerData(STAGE_KEY);
        {
            stageActSpawn.enemyId = towerData.bossID;
            stageActSpawn.spawnPosition = StageBattleWaveSystem.GetPos(25);
            bossNamo = stageEnemySpawner.SpawnEnemyTower(stageActSpawn, towerData.hp, (float)towerData.attack, 3, 1, true, true, true);
            bossNamo.AddKnockBackGuard(0.75f);
            bossHP.On(bossNamo);
        }
        if(towerData.conditionType == TowerConditionType.TimeLimit)
        {
            timerUI.Init(int.Parse(towerData.conditionValue), false);
            StageTimerBossUI.GetInstance().OnEndTimer.Subscribe(_ =>
            {
                Lose();
            });
        }
    }


}
