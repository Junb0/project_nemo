
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using Zenject;



public class DailySystem : MonoBehaviour, Iinit
{
    [SerializeField] private StageFlowController stageFlowController;
    [SerializeField] private StageBattleWaveSystem stageActSystem;
    [Inject] private StageEnemySpawner stageEnemySpawner;

    [SerializeField] private CameraFocus cameraFocus;

    [SerializeField] private NamoDeckCreate namoDeckCreate;

    [SerializeField] private StageWaveUI stageWaveUI;
    
    [SerializeField] private StageFlow currentStageData;

    public Namo bossNamo;

    private int stage;

    public int wave = 0;
    public int maxWave = 0;

    private DailyDungeonDB.DailyDungeonType dailyDungeonType;

    public Subject<int> OnMainManaPlusSubject = new Subject<int>();
    public Subject<Unit> OnChangeMaxWaveSubject = new Subject<Unit>();
    public Subject<Unit> OnChangeWaveSubject = new Subject<Unit>();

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
        if (NormalStageSystem.STAGE_TYPE != StageType.DUNGEON)
        {
            return;
        }
        string STAGE_KEY = NormalStageSystem.STAGE_KEY;


        wave = 0;
        if (STAGE_KEY[0] == 'S') dailyDungeonType = DailyDungeonDB.DailyDungeonType.Slime;
        if (STAGE_KEY[0] == 'F') dailyDungeonType = DailyDungeonDB.DailyDungeonType.Fight;
        if (STAGE_KEY[0] == 'D') dailyDungeonType = DailyDungeonDB.DailyDungeonType.Devil;
        stage = int.Parse(STAGE_KEY.Split('_')[1]);

        StageFlowController.REWARD_KEY = STAGE_KEY;
        StageFlowController.WORLD_KEY = -1;
        StageFlowController.STAGE_KEY = -1;


        if (dailyDungeonType == DailyDungeonDB.DailyDungeonType.Slime)
        {
            maxWave = 1;
        }
        else if (dailyDungeonType == DailyDungeonDB.DailyDungeonType.Fight)
        {
            maxWave = 3;
        }
        else if (dailyDungeonType == DailyDungeonDB.DailyDungeonType.Devil)
        {
            maxWave = 3;
        }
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
        if (NormalStageSystem.STAGE_TYPE != StageType.DUNGEON)
        {
            return;
        }
        string STAGE_KEY = NormalStageSystem.STAGE_KEY;

        
        OutGameValueDatabase outGameValueDatabase = DatabaseCenter.Get<OutGameValueDatabase>();
        float atk = outGameValueDatabase.GetValue(OutGameValueDatabase.OutGameValueType.DailyDungeonStartStrength).value1;

        NemoStageStatGetter.AddStat(StatType.Damage, atk);
        NemoStageStatGetter.AddStat(StatType.Hp, atk);
        
        namoDeckCreate.Resurrection();

        stageEnemySpawner.OnAllEnemyDie.Subscribe(_ =>
        {
            wave++;
            OnChangeWaveSubject.OnNext(Unit.Default);
            if(wave >= maxWave)
            {
                Observable.Timer(System.TimeSpan.FromSeconds(1)).Subscribe(__ =>
                {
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
    }
    public void SummonEnemy()
    {

        StageFlowInfoDatabase.StageActSpawn stageActSpawn = new StageFlowInfoDatabase.StageActSpawn()
        {
            spawnPreset = -1
        };
        DailyDungeonInfoDB dailyDungeonInfoDB = DatabaseCenter.Get<DailyDungeonInfoDB>();

        DailyDungeonInfoDB.DailyInfo dailyInfo = dailyDungeonInfoDB.GetDailyInfo(dailyDungeonType.ToString() + "_" + stage);

        if (dailyDungeonType == DailyDungeonDB.DailyDungeonType.Slime)
        {
            stageActSpawn.enemyId = 1008;
            stageActSpawn.spawnPosition = StageBattleWaveSystem.GetPos(25);
            Namo namo = stageEnemySpawner.SpawnEnemy(stageActSpawn, (float)dailyInfo.baseHp / 500, (float)dailyInfo.baseHp / 5000, 3, 1, false, false, false, false);
            bossNamo = namo;
        }
        else if (dailyDungeonType == DailyDungeonDB.DailyDungeonType.Fight)
        {
            for (int i = 0; i < 30; i++)
            {
                stageActSpawn.enemyId = 1001;
                stageActSpawn.spawnPosition = StageBattleWaveSystem.GetPos(i + 21);
                bool[] skillUse = new bool[3] { false, false, false };
                Namo namo = stageEnemySpawner.SpawnEnemy(stageActSpawn, (float)dailyInfo.baseHp / 500, (float)dailyInfo.baseHp / 5000, 1, 1, skillUse[0], skillUse[1], skillUse[2], false);
            }
        }
        else if (dailyDungeonType == DailyDungeonDB.DailyDungeonType.Devil)
        {
            for (int i = 0; i < 10; i++)
            {
                stageActSpawn.enemyId = 1014;
                stageActSpawn.spawnPosition = StageBattleWaveSystem.GetPos(i + 21);
                bool[] skillUse = new bool[3] { false, false, false };
                Namo namo = stageEnemySpawner.SpawnEnemy(stageActSpawn, (float)dailyInfo.baseHp / 500, (float)dailyInfo.baseHp / 5000, 1, 1, false, false, false, false);
            }
        }
    }


}
