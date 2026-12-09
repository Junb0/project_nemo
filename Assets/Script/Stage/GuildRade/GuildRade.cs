using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using Zenject;


public class GuildRade : MonoBehaviour, Iinit
{
    public static List<(int id, NemoInfoDatabase.NemoStatData stat)> GuildRadeNemo = new List<(int id, NemoInfoDatabase.NemoStatData stat)>();
    [SerializeField] private StageFlowController stageFlowController;
    [SerializeField] private StageBattleWaveSystem stageActSystem;
    [Inject] private StageEnemySpawner stageEnemySpawner;

    [SerializeField] private CameraFocus cameraFocus;

    [SerializeField] private NamoDeckCreate namoDeckCreate;

    [SerializeField] private StageWaveUI stageWaveUI;
    
    [SerializeField] private StageFlow currentStageData;
    [SerializeField] private DailyTimer dailyTimer;

    private int stage;

    public int wave = 0;
    public int maxWave = 0;

    public int step = 1;

    public Namo bossNamo;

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
        for (int i = 0; i < t.childCount; i++)
        {
            if (t.GetChild(i).gameObject.activeSelf == false) continue;
            t.GetChild(i).GetComponent<Namo>().GetDamage(100000000, 0, 0, null, 100);
        }
        GuildRadeDB guildRadeDB = DatabaseCenter.Get<GuildRadeDB>();
        guildRadeDB.SaveRadeData(dailyTimer.RealScore());
        stageFlowController.OpenStageFail();

        //GuildDB guildDB = DatabaseCenter.Get<GuildDB>();
        //guildDB.UpdateGuildRadeScore(dailyTimer.RealScore());
    }

    public void AwakeInit()
    {
        string STAGE_KEY = NormalStageSystem.STAGE_KEY;
        GuildRadeNemo = new List<(int id, NemoInfoDatabase.NemoStatData stat)>();
        if (NormalStageSystem.STAGE_TYPE != StageType.GUILDRAID)
        {
            return;
        }

        wave = 0;

        StageFlowController.REWARD_KEY = STAGE_KEY;
        StageFlowController.WORLD_KEY = -1;
        StageFlowController.STAGE_KEY = -1;

        maxWave = 1;
        
        OnChangeMaxWaveSubject.OnNext(Unit.Default);

        NemoStageStatGetter.Init();//스테이지 유닛의 추가 스펙 데이터

        //stageWaveUI.Init(stageActSystem);
        namoDeckCreate.Resurrection();

    }
    [Inject]
    public void Construct()
    {
        if (NormalStageSystem.STAGE_TYPE != StageType.GUILDRAID)
        {
            return;
        }
        stageEnemySpawner.OnAllEnemyDie.Subscribe(_ =>
        {
            StageFlowInfoDatabase.StageActSpawn stageActSpawn = new StageFlowInfoDatabase.StageActSpawn()
            {
                spawnPreset = -1
            };
            step*=5;
            stageActSpawn.enemyId = 2001;
            stageActSpawn.spawnPosition = bossNamo.transform.position;
            bossNamo = stageEnemySpawner.SpawnEnemy(stageActSpawn, 2*step, 0 ,3,1,false,false,false,false);
        });
        SummonEnemy();
    }
    public void SummonEnemy()
    {

        StageFlowInfoDatabase.StageActSpawn stageActSpawn = new StageFlowInfoDatabase.StageActSpawn()
        {
            spawnPreset = -1
        };

        stageActSpawn.enemyId = 2001;
        stageActSpawn.spawnPosition =  StageBattleWaveSystem.GetPos(25);
        bossNamo = stageEnemySpawner.SpawnEnemy(stageActSpawn, 2 * step, 0, 3, 1, false, false, false, false);

    }
    public void Update()
    {
        if(bossNamo != null && bossNamo.gameObject.activeSelf == true)
        {
            bossNamo.GetMyTransform().position = (Vector2.up);
        }
    }
}
