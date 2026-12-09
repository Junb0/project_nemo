using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using Zenject;
[System.Serializable]
public class StageBattleWaveSystem : MonoBehaviour, IWaveSystem, IWaveGoldSystem
{
    public enum State
    {
        STAGE,
        EVENT,
        SCORE
    }
    [Inject] public StageEnemySpawner stageEnemySpawner;
    [Inject] public StageWaveEnemySpawn stageWaveEnemySpawn;
    [SerializeField] private StageFade fade;
    [SerializeField] private StageEventBattleScoreSystem stageEventBattleScoreSystem;
    [SerializeField] private StageGuildRaidScoreSystem stageGuildRaidScoreSystem;
    [SerializeField] private StageInfBattleScoreSystem stageInfBattleScoreSystem;

    private Wave waveData;
    public Wave WaveData
    {
        get{ return waveData; }
    }


    public State state = State.STAGE;

    public Subject<int> OnChangeWaveSubject = new Subject<int>();
    public Subject<int> OnChangeMaxWaveSubject = new Subject<int>();
    public Subject<int> onEndActSubject = new Subject<int>();
    public Subject<int> OnEndActSubject
    {
        get
        {
            return onEndActSubject;
        }
    }
    public Subject<Unit> OnEndActFrontSubject = new Subject<Unit>();
    public Subject<Unit> onEndEventSubject = new Subject<Unit>();
    public Subject<Unit> OnStartNewActSubject = new Subject<Unit>();    
    public Subject<List<Namo> > OnSpawnAllEnemy = new Subject<List<Namo> >();

    public Subject<Unit> OnDieEnemySubject = new Subject<Unit>();
    public Subject<Namo> OnSpawnBossSubject = new Subject<Namo>();
    public Subject<Namo> OnSpawnMonsterSubject = new Subject<Namo>();

    public List<Namo> spawnedNamoList = new List<Namo>();

    private int actIndex;
    private int actIndexMax = 0;
    public int ActIndexMax
    {
        get{ return actIndexMax; }
        set{ actIndexMax = value; }
    }

    private bool isConstructed = false;

    private int gold = 0;

    public bool isMyNamoAlive = false;


    private StageEnemySkillUse stageEnemySkillUse;
    public void Awake()
    {
        stageEnemySkillUse = new StageEnemySkillUse();
        //if (!NormalStageSystem.STAGE_RULE.UseBattleWaveSystem)
        //{
        //    return;
        //}
    }
    [Inject]
    public void Construct()
    {
        if (!NormalStageSystem.STAGE_RULE.UseBattleWaveSystem)
        {
            return;
        }
        stageWaveEnemySpawn.Init(OnSpawnMonsterSubject, OnDieEnemySubject, spawnedNamoList, OnSpawnBossSubject, OnSpawnAllEnemy);
        stageEnemySpawner.OnAllEnemyDie.Subscribe(_ =>
        {
            if (state == State.EVENT)
            {
                onEndEventSubject.OnNext(Unit.Default);
                return;
            }
            else if (state == State.STAGE)
            {
                OnEndActFrontSubject.OnNext(Unit.Default);
                StageBinder.namoDeckCreate.SetNotLose();
                Observable.Timer(System.TimeSpan.FromSeconds(_ ? 0 : 1)).Subscribe(__ =>
                {
                    OnEndActSubject.OnNext(1);

                });
            }
            else if (state == State.SCORE)
            {
                
            }
            else
            {
                Debug.LogError("Unknown State");
            }
            // AddWave();
        });
         isConstructed = true;
    }
    public void SetGold(int gold)
    {
        this.gold = (int)(gold * StageSpecialStat.goldMultiplier);
    }
    public void StartWave(Wave wave, int actIndex)
    {
        if(wave is ScoreWave)
        {
            state = State.SCORE;
            stageInfBattleScoreSystem.Init(StageBinder.namoDeckCreate, stageEnemySpawner, actIndex);
            return;
        }
        
        if (actIndex == 0 && NormalStageSystem.GetStageWorld() == 1000 && NormalStageSystem.GetStageLevel() == 51)//TODO 리펙토링
        {
            state = State.SCORE;
            stageEventBattleScoreSystem.Init(StageBinder.namoDeckCreate, stageEnemySpawner);
            return;
        }
        else if (actIndex == 0 && NormalStageSystem.GetStageWorld() == ColosseumConfig.WORLD)// 차원 콜로세움(보스 러시)
        {
            state = State.SCORE;
            StartCoroutine(StartColosseumWhenReady());
            return;
        }
        else if (actIndex == 5 && NormalStageSystem.GetStageWorld() == 1100)//길드전
        {
            state = State.SCORE;
            stageGuildRaidScoreSystem.Init(StageBinder.namoDeckCreate, stageEnemySpawner);
            return;
        }
        state = State.STAGE;
        this.actIndex = actIndex;
        this.waveData = wave;
        
        StartCoroutine(StartWaveCoroutine(wave, actIndex));
    }
    public void StartEventWave(Wave wave, int actIndex)
    {
        StartWave(wave, actIndex);
        state = State.EVENT;
    }

    // 첫 웨이브가 스테이지 Start에서 바로 오면 아직 주입 전일 수 있어서, 일반 웨이브처럼 주입을 기다렸다가 시작한다.
    IEnumerator StartColosseumWhenReady()
    {
        while (!isConstructed || stageEnemySpawner == null)
        {
            yield return null;
        }
        var colosseum = new GameObject("StageColosseumScoreSystem").AddComponent<StageColosseumScoreSystem>();
        UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(colosseum.gameObject, gameObject.scene);
        colosseum.Init(stageEnemySpawner, FindFirstObjectByType<StageFlowController>(), StageBinder.namoDeckCreate);
    }

    IEnumerator StartWaveCoroutine(Wave wave, int actIndex)
    {
        while (!isConstructed)
        {
            yield return null;
        }
        OnStartNewActSubject.OnNext(Unit.Default);
        AddWave();
    }


    public void AddWave()
    {
        OnChangeWaveSubject.OnNext(1);// <- 얘 영향력 체크 해야함

        stageWaveEnemySpawn.SpawnAllEnemy(actIndex ,WaveData, gold);
    }

    public static Vector2 GetPos(int n)
    {
        n-=1;
        return new Vector2((n%10)*0.3f -1.5f, -(n/10)*0.3f+3);
    }


}
