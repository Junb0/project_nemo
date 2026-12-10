using System;
using UniRx;
using UnityEngine;

/// <summary>
/// 차원 콜로세움 한 판. 보스가 순서대로 하나씩 나오고, 제한 시간이 끝나거나 아군이 전멸하면 끝난다.
/// 점수 = 쓰러뜨린 보스 점수 합 + 지금 보스를 깎은 비율 × 그 보스 점수(넘친 피해는 점수가 되지 않음).
/// 끝나면 결과 화면(OpenStageClearEvent, 스테이지 진행·랭킹 저장 없음)을 띄우고 최고 기록과 이벤트 랭킹을 갱신한다.
/// StageBattleWaveSystem이 월드 1200 스테이지에서 만들어 Init한다. 규칙 값은 ColosseumConfig.
/// </summary>
public class StageColosseumScoreSystem : MonoBehaviour
{
    private StageEnemySpawner enemySpawner;
    private StageFlowController stageFlowController;
    private NamoDeckCreate namoDeckCreate;
    private readonly CompositeDisposable disposables = new CompositeDisposable();

    private int lap;
    private int index;
    private int bankedPoints;
    private int killCount;
    private Namo boss;
    private bool finished;
    private float startTime;
    private readonly System.Text.StringBuilder killLog = new System.Text.StringBuilder();

    /// <summary>보스별 격파 시각과 방어력 기록(테스트·조정용).</summary>
    public string KillLog => killLog.ToString();

    // 보스 러시에 의미 없는 일반 스테이지 UI(2026-10-22 사용자): 웨이브 표시·보스 진행 막대, 유물·축복·특성 슬롯 줄, 아이템 버튼, 자동 버튼.
    // 판 안 유닛 강화 칸은 남긴다. 다른 코드가 다시 켤 수 있어 Update에서도 꺼 둔다.
    private static readonly string[] HiddenUiPaths = { "Safe Area/Wave", "Safe Area/Upperlayout", "Safe Area/Button Blue", "Safe Area/button_auto" };
    private readonly System.Collections.Generic.List<GameObject> hiddenUi = new System.Collections.Generic.List<GameObject>();

    public int Lap => lap;
    public int KillCount => killCount;

    /// <summary>한 판이 끝났을 때(점수, 격파 수, 바퀴, 살아 있는 아군 수). 테스트 도구가 결과를 기록하는 데 쓴다.</summary>
    public static event Action<int, int, int, int> OnFinished;
    public static string LastEndReason { get; private set; } = "";

    public void Init(StageEnemySpawner enemySpawner, StageFlowController stageFlowController, NamoDeckCreate namoDeckCreate)
    {
        this.enemySpawner = enemySpawner;
        this.stageFlowController = stageFlowController;
        this.namoDeckCreate = namoDeckCreate;

        // 일반 스테이지의 실패·부활 처리 대신 여기서 끝낸다.
        NormalStageSystem.STAGE_GAMEOVER = false;
        namoDeckCreate.OnAllNamoDie.Take(1).Subscribe(_ => Finish(SteamText.T("stage.StageColosseumScoreSystem.1"))).AddTo(disposables);
        enemySpawner.OnAllEnemyDie.Subscribe(_ => OnBossDefeated()).AddTo(disposables);

        StageTimerBossUI timer = StageTimerBossUI.GetInstance();
        timer.SetTimer(ColosseumConfig.TIME_LIMIT, true);
        timer.OnEndTimer.Take(1).Subscribe(_ => Finish(SteamText.T("stage.StageColosseumScoreSystem.2"))).AddTo(disposables);

        lap = 0;
        index = 0;
        bankedPoints = 0;
        killCount = 0;
        startTime = Time.time;
        killLog.Clear();
        HideUnusedUi();
        SpawnBoss();
    }

    private void HideUnusedUi()
    {
        hiddenUi.Clear();
        var canvas = GameObject.Find("StageCanvas");
        if (canvas == null) return;
        foreach (var path in HiddenUiPaths)
        {
            var t = canvas.transform.Find(path);
            if (t == null) continue;
            t.gameObject.SetActive(false);
            hiddenUi.Add(t.gameObject);
        }
    }

    private void SpawnBoss()
    {
        int bossId = ColosseumConfig.BossOrder[index];
        var spawn = new StageFlowInfoDatabase.StageActSpawn
        {
            spawnPreset = -1,
            enemyId = bossId,
            spawnPosition = StageBattleWaveSystem.GetPos(25),
        };
        NemoInfoDatabase.NemoStatData stat = DatabaseCenter.Get<NemoInfoDatabase>().GetNemoDefaultStat(bossId);
        // stageStat=false 경로: 체력 = hpFactor × 500 × FinalHP, 공격 = attFactor × 12 × FinalDamage
        float finalHp = ColosseumConfig.BossHp(lap, index) / (500f * Mathf.Max(0.01f, stat.hpFactor));
        float finalDamage = ColosseumConfig.BossAttack(lap, index) / (12f * Mathf.Max(0.01f, stat.attFactor));
        bool skill = lap >= ColosseumConfig.SKILL_FROM_LAP;
        boss = enemySpawner.SpawnEnemy(spawn, finalHp, finalDamage, 2, 1, skill, skill, skill, false);
        if (boss != null) killLog.Append($"[{bossId} def{boss.GetDef():F0} hp{boss.GetHpm():F0}] ");
        // 보스마다 이름·체력 막대(기존 보스 체력 UI, 타이머·점수와 같이 표시). 보스가 쓰러지면 BossHP가 스스로 닫는다.
        if (boss != null) StageTimerBossUI.GetInstance().SetBoss(boss);
    }

    private void OnBossDefeated()
    {
        if (finished) return;
        killLog.Append($"{ColosseumConfig.BossOrder[index]}@{Time.time - startTime:F1}s ");
        bankedPoints += ColosseumConfig.BossPoints(lap, index);
        killCount++;
        index++;
        if (index >= ColosseumConfig.BossOrder.Length)
        {
            index = 0;
            lap++;
        }
        SpawnBoss();
    }

    /// <summary>지금까지 점수. 현재 보스는 깎은 비율만큼만 더한다.</summary>
    public int GetScore()
    {
        float partial = 0f;
        if (!finished && boss != null && boss.gameObject.activeSelf && boss.GetHpm() > 0)
        {
            float ratio = Mathf.Clamp01(1f - boss.GetHp() / boss.GetHpm());
            partial = ratio * ColosseumConfig.BossPoints(lap, index);
        }
        return bankedPoints + (int)partial;
    }

    private void Update()
    {
        foreach (var go in hiddenUi) if (go != null && go.activeSelf) go.SetActive(false);
        if (finished) return;
        StageTimerBossUI.GetInstance().SetScore(GetScore().ToString("N0"));
    }

    private void Finish(string reason)
    {
        if (finished) return;
        int score = GetScore();
        finished = true;
        disposables.Dispose();
        StageTimerBossUI.GetInstance().StopTimer();
        if (boss != null) boss.gameObject.SetActive(false);
        enemySpawner.ClearSpawnedEnemies();

        PrograssSaveLoad.ResetProgress();
        stageFlowController.OpenStageClearEvent(score);
        ColosseumRecord.Submit(score, killCount, lap);
        int alive = 0;
        foreach (Namo namo in namoDeckCreate.DeckNamoList)
        {
            if (namo != null && namo.gameObject.activeSelf) alive++;
        }
        Debug.Log($"[Colosseum] 종료({reason}) 점수 {score}, 격파 {killCount}, 바퀴 {lap}, 생존 {alive} | {killLog}");
        LastEndReason = reason;
        OnFinished?.Invoke(score, killCount, lap, alive);
        AnalyticsLog.Event("colosseum_end",
            new AnalyticsLog.Parameter("score", (long)score),
            new AnalyticsLog.Parameter("kills", (long)killCount),
            new AnalyticsLog.Parameter("lap", (long)lap));
        gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        disposables.Dispose();
    }
}
