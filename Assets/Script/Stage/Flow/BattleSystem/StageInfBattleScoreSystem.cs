using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using Zenject;


public class StageInfBattleScoreSystem : MonoBehaviour
{
    private NamoDeckCreate namoDeckCreate;
    [Inject] private StageEnemySpawner stageEnemySpawner;
    [SerializeField] private StageFlowController stageFlowController;
    
    [Inject(Id = "1")] private SummerEventSystem summerEventSystem;

    private int score = 0;
    private float scoreFactor = 1f;
    private int killCount = 0;

    public float step = 42.6f;
    public int count = 1;

    private bool isInit = false;
    private int actIndex = 0;

    public Namo bossNamo;
    public void Init(NamoDeckCreate namoDeckCreate, StageEnemySpawner stageEnemySpawner, int actIndex)
    {
        this.namoDeckCreate = namoDeckCreate;
        this.actIndex = actIndex;
        StageTimerBossUI.GetInstance().SetTimer(60, true);
        StageTimerBossUI.GetInstance().OnEndTimer.Take(1).Subscribe(_ =>
        {
            Lose();
        });
        isInit = true;
        score = 0;
        Construct();
        // Initialize any additional components or data here
    }
    [Inject]
    public void Construct()
    {
        if(!isInit) return;
        SummonEnemy();

        stageEnemySpawner.OnAllEnemyDie.Subscribe(_ =>
        {
            killCount++;
            StageFlowInfoDatabase.StageActSpawn stageActSpawn = new StageFlowInfoDatabase.StageActSpawn()
            {
                spawnPreset = -1
            };
            count++;
            if(count >= 4)
            {
                step *= 2f;
            }
            else
            {
                step *= 13.78f;
            }
            stageActSpawn.enemyId = 3006;
            stageActSpawn.spawnPosition = bossNamo.transform.position;
            bossNamo = stageEnemySpawner.SpawnEnemy(stageActSpawn, 15 * step, 0, 3, 1, false, false, false, false);
        });
    }
    public void Update()
    {
        if (bossNamo == null || bossNamo.gameObject.activeSelf != true)
        {
            return;
        }
        bossNamo.GetMyTransform().position = Vector3.up;
        StageTimerBossUI.GetInstance().SetScore(GetScore().ToString());
    }


    public int GetScore()
    {
        if (bossNamo == null)
        {
            return score;
        }
        return score = (int)((10000 - (int)(bossNamo.GetHp() / bossNamo.GetHpm() * 10000f) + killCount * 10000) * scoreFactor);
    }

    public void Lose()
    {
        /*Transform t = namoDeckCreate.transform.Find("DamageEffect").Find("NemoList").Find("White");
        for (int i = 0; i < t.childCount; i++)
        {
            if (t.GetChild(i).gameObject.activeSelf == false) continue;
            t.GetChild(i).GetComponent<Namo>().GetDamage(100000000, 0, 0, null, 100);
        }*/
        PrograssSaveLoad.ResetProgress();
        int score = GetScore();
        if (bossNamo != null)
        {
            bossNamo.gameObject.SetActive(false);
        }
        stageFlowController.OpenStageClearEvent(score);

        gameObject.SetActive(false);

        InfinitieModeSystem.Instance.SetScore(actIndex, score);

        //GuildDB guildDB = DatabaseCenter.Get<GuildDB>();
        //guildDB.UpdateGuildRadeScore(dailyTimer.RealScore());
    }
    public void SummonEnemy()
    {

        StageFlowInfoDatabase.StageActSpawn stageActSpawn = new StageFlowInfoDatabase.StageActSpawn()
        {
            spawnPreset = -1
        };

        stageActSpawn.enemyId = 3006;
        stageActSpawn.spawnPosition =  StageBattleWaveSystem.GetPos(25);
        bossNamo = stageEnemySpawner.SpawnEnemy(stageActSpawn, 15 * step, 0, 3, 1, false, false, false, false);

    }
}
