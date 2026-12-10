using UnityEngine;
using Zenject;
using UniRx;
using System.Collections.Generic;

public class StageWaveEnemySpawn : MonoBehaviour
{
    // 적 체력 곡선의 웨이브 분모. 모바일판은 60웨이브 기준(docs/steam/PLAN.md 1-8, 2-2).
    public const int MOBILE_CURVE_WAVES = 60;
    // 지금 판의 분모. 판을 시작할 때 웨이브 txt의 curvewaves(없으면 60)로 정한다(NormalStageSystem).
    public static float CurveDenominator = MOBILE_CURVE_WAVES;
    // 전투 씬이 끝나면 모바일 기준으로 되돌려, 웨이브 txt를 거치지 않는 전투(탑 · PVP 등)에 앞 판 값이 남지 않게 한다.
    private void OnDestroy() { CurveDenominator = MOBILE_CURVE_WAVES; }

    [Inject] private StageEnemySpawner stageEnemySpawner;
    [Inject] private StageEnemySkillUse stageEnemySkillUse;
    [Inject] private BossHP bossHP;

    public Subject<Namo> OnSpawnMonsterSubject;
    private Subject<Unit> OnDieEnemySubject;
    public Subject<Namo> OnSpawnBossSubject;
    private List<Namo> spawnedNamoList;
    public Subject<List<Namo> > OnSpawnAllEnemy;
    private Wave waveData;

    private int actIndex;
    public void Init(Subject<Namo> onSpawnMonsterSubject, Subject<Unit> onDieEnemySubject, List<Namo> spawnedNamoList, Subject<Namo> onSpawnBossSubject, Subject<List<Namo>> onSpawnAllEnemy)
    {
        this.OnSpawnMonsterSubject = onSpawnMonsterSubject;
        this.OnDieEnemySubject = onDieEnemySubject;
        this.OnSpawnBossSubject = onSpawnBossSubject;
        this.OnSpawnAllEnemy = onSpawnAllEnemy;
        this.spawnedNamoList = spawnedNamoList;
    }
    public Namo SpawnEnemy(int id, Vector2 vec, int gold)
    {
        BattleWave.Data data = new BattleWave.Data();
        data.id = id;
        data.hp = 1;
        data.attack = 1;
        data.size = 1;
        return SpawnEnemy(data, vec, gold);
    }
    public Namo SpawnEnemy(BattleWave.Data data, Vector2 vec, int gold)
    {
        float ratio = (float)actIndex / CurveDenominator;
        StageFlowInfoDatabase.StageActSpawn stageActSpawn = new StageFlowInfoDatabase.StageActSpawn()
        {
            spawnPreset = -1,
            gold = gold
        };
        stageActSpawn.enemyId = data.id;
        stageActSpawn.spawnPosition = vec;
        bool[] skillUse = data.elite ? new[] { true, false, false } : stageEnemySkillUse.UnitSkillUse(stageActSpawn.enemyId - 1000);



        float resultHp = StageSigmoid.HpSigmoid(ratio);
        float resultAtt = StageSigmoid.AttSigmoid(ratio);




        Namo namo = stageEnemySpawner.SpawnEnemy(stageActSpawn, resultHp * data.hp, resultAtt * data.attack, data.size, 1, skillUse[0], skillUse[1], skillUse[2]);
        namo.OnDie.Subscribe(_ =>
        {
            EventBroadcaster.Broadcast(new FlowDot.Events.QuestAction(MainQuestInfoDatabase.MainQuestGoalType.KillEnemy, 1));
            OnDieEnemySubject.OnNext(Unit.Default);
        }).AddTo(this);
        OnSpawnMonsterSubject.OnNext(namo);
        return namo;
    }
    public Namo SpawnEnemy(int id, Vector2 vec, NemoInfoDatabase.NemoStatData statData, int gold, bool[] skillUse = null)
    {

        Namo namo = SpawnEnemy(id, vec, gold);
        if (skillUse == null)
        {
            skillUse = stageEnemySkillUse.UnitSkillUse(id - 1000);
        }
        namo.UpdateStatData(statData, NemoStageStatGetter.GetNull(), skillUse[0], skillUse[1], skillUse[2]);
        return namo;
    }
    public void SpawnAllEnemy(int actIndex, Wave waveData, int gold = 0)
    {
        this.actIndex = actIndex;
        this.waveData = waveData;

        spawnedNamoList.Clear();
        float ratio = (float)actIndex / CurveDenominator;
        StageFlowInfoDatabase.StageActSpawn stageActSpawn = new StageFlowInfoDatabase.StageActSpawn()
        {
            spawnPreset = -1
        };

        if(waveData is BattleWave)
        {
            BattleWave battleWave = waveData as BattleWave;
            Form form = battleWave.form;
            int count = 0;
            int goldCount = gold / battleWave.enemyIDs.Count;
            if(goldCount < 1)goldCount = 1;
            for(int i=0;i<battleWave.enemyIDs.Count;i++)
            {
                var unitPos = battleWave.enemyIDs[i];
                if(gold <= 0)
                {
                    goldCount = 0;
                }
                else if( i == battleWave.enemyIDs.Count - 1)
                {
                    goldCount = gold;
                }
                spawnedNamoList.Add(SpawnEnemy(unitPos,StageBattleWaveSystem.GetPos(form.posList[count++]),goldCount));
                gold -= goldCount;
            }
            bossHP.Off();
        }
        else if(waveData is BossWave)
        {
            Debug.Log("보스 등장");
            BossWave bossWave = waveData as BossWave;
            stageActSpawn.enemyId = bossWave.bossID;
            stageActSpawn.spawnPosition = StageBattleWaveSystem.GetPos(25);
            stageActSpawn.gold = gold;


            float resultHp = StageSigmoid.HpSigmoid(ratio);
            float resultAtt = StageSigmoid.AttSigmoid(ratio);

            Namo namo = stageEnemySpawner.SpawnEnemy(stageActSpawn,resultHp*20*SteamMission.BossHp,resultAtt*2,2,1,true,true,true);
            spawnedNamoList.Add(namo);
            if (SteamMission.Partner(actIndex) is (int, float, float) partner) // 스팀판 원정 등급 10: 다른 지역 보스가 같이 나온다
            {
                var partnerSpawn = new StageFlowInfoDatabase.StageActSpawn() { spawnPreset = -1, enemyId = partner.Item1, spawnPosition = StageBattleWaveSystem.GetPos(22) };
                Namo partnerNamo = stageEnemySpawner.SpawnEnemy(partnerSpawn, resultHp * 20 * SteamMission.BossHp * partner.Item2, resultAtt * 2 * partner.Item3, 2, 1, true, true, true);
                Debug.Log($"[SteamMission] 짝 보스 등장 {partner.Item1} 체력 {partnerNamo.GetHpm()}");
                partnerNamo.OnDie.Subscribe(_ => OnDieEnemySubject.OnNext(Unit.Default)).AddTo(this);
                spawnedNamoList.Add(partnerNamo);
            }
            namo.OnDie.Subscribe(_ =>
            {
                EventBroadcaster.Broadcast(new FlowDot.Events.QuestAction(MainQuestInfoDatabase.MainQuestGoalType.KillEnemy, 1));
                EventBroadcaster.Broadcast(new FlowDot.Events.MissionEvent(MissionType.Boss_kill, 1));
                OnDieEnemySubject.OnNext(Unit.Default);
            }).AddTo(this);
            OnSpawnBossSubject.OnNext(namo);
            StageTimerBossUI.GetInstance().SetBoss(namo);
            Debug.Log("보스 등장2");
        }

        OnSpawnAllEnemy.OnNext(spawnedNamoList);
    }
}