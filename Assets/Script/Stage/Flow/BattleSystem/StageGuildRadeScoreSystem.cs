using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using Zenject;


public class StageGuildRaidScoreSystem : MonoBehaviour
{
    private NamoDeckCreate namoDeckCreate;
    private StageEnemySpawner stageEnemySpawner;
    [Inject] private PopupAgent popupAgent;
    [SerializeField] private StageFlowController stageFlowController;
    
    [Inject(Id = "1")] private SummerEventSystem summerEventSystem;

    private int score = 0;
    private float scoreFactor = 1f;
    private int killCount = 0;

    public float step = 42.6f;
    public int count = 1;


    public Namo bossNamo;
    public void Init(NamoDeckCreate namoDeckCreate, StageEnemySpawner stageEnemySpawner)
    {
        this.namoDeckCreate = namoDeckCreate;
        this.stageEnemySpawner = stageEnemySpawner;

        stageEnemySpawner.OnAllEnemyDie.Subscribe(_ =>
        {
            killCount++;
            StageFlowInfoDatabase.StageActSpawn stageActSpawn = new StageFlowInfoDatabase.StageActSpawn()
            {
                spawnPreset = -1
            };
            step *= 13.78f;
            count++;
            if(count >= 4)
            {
                step = 13340f;
            }
            stageActSpawn.enemyId = 3005;
            stageActSpawn.spawnPosition = bossNamo.transform.position;
            bossNamo = stageEnemySpawner.SpawnEnemy(stageActSpawn, 15 * step, 0, 3, 1, false, false, false, false);
        });
        SummonEnemy();
        StageTimerBossUI.GetInstance().OnEndTimer.Take(1).Subscribe(_ =>
        {
            Lose();
        });
        StageTimerBossUI.GetInstance().SetTimer(30, true);

        score = 0;
        scoreFactor = 1f;

        // Initialize any additional components or data here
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


        GuildRadeDB guildDB = DatabaseCenter.Get<GuildRadeDB>();
        guildDB.SaveRadeData(score);

        //summerEventSystem.StageRankSystem.RegistRank(score);
        //summerEventSystem.StageSystem.SetCleared(NormalStageSystem.GetStageLevel());

        //EventBroadcaster.Broadcast(new FlowDot.Events.MissionEvent(MissionType.Clear_event_stage, 1, NormalStageSystem.GetStageLevel()));
        //EventBroadcaster.Broadcast(new FlowDot.Events.MissionEvent(MissionType.Event_stage_score, score));
    }
    public void SummonEnemy()
    {

        StageFlowInfoDatabase.StageActSpawn stageActSpawn = new StageFlowInfoDatabase.StageActSpawn()
        {
            spawnPreset = -1
        };
        count = 1;
        step = 42.6f;
        stageActSpawn.enemyId = 3005;
        stageActSpawn.spawnPosition =  StageBattleWaveSystem.GetPos(25);
        bossNamo = stageEnemySpawner.SpawnEnemy(stageActSpawn, 15 * step, 0, 3, 1, false, false, false, false);

    }
}
