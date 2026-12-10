using System.Linq;
using UniRx;

// 스팀판 원정 훈장 수급(docs/steam/PLAN.md 2-9, 설계 "원정 훈장 수급").
// 웨이브 통과 1(이벤트 · 보상 웨이브 포함), 보스 처치 5(통과 1에 더해), 판 첫 클리어 20, 재클리어 10, 골드 축복 133 · 134 · 135 → 3 · 8 · 15.
// 배율: 축복 107 "위험 수당 책정"이 스팀 모드에서 전투 훈장(웨이브 · 보스) +30%, 연구소 "투자의 귀재"(OutGameValueType.AddGold)가 모든 훈장 +10%.
// 소수점은 판 안에서 모았다가 정수만큼 지급한다. 지금은 캠페인 판(SteamDevRun)에서만 준다.
public static class SteamMedals
{
    public const int WAVE = 1, BOSS = 5, FIRST_CLEAR = 20, RECLEAR = 10;
    public static readonly int[] GOLD_BLESSING = { 3, 8, 15 }; // 133 골드 상자, 134 골드 금고, 135 골드 무더기

    public static float RunBattleBonus;   // 축복 107: +0.3씩
    private static float runPending;      // 아직 지급 안 한 소수점
    public static int RunEarned { get; private set; }
    /// <summary>이 판에서 실제로 지급한 훈장. 저장 뒤에 벌고 끈 판을 이어 하면 RunEarned가 따라잡을 때까지 더 주지 않는다.</summary>
    public static int Paid { get; private set; }
    public static float Pending => runPending;

    public static void LoadRun(float bonus, float pending, int earned, int paid)
    {
        RunBattleBonus = bonus;
        runPending = pending;
        RunEarned = earned;
        Paid = paid;
    }

    private static float LabBonus => SteamLab.Value(OutGameValueDatabase.OutGameValueType.AddGold) / 100f;

    public static void BeginRun()
    {
        RunBattleBonus = 0;
        runPending = 0;
        RunEarned = 0;
        Paid = 0;
    }

    /// <summary>판을 시작할 때 부른다(SteamCampaign.OnStageStart). 웨이브 통과 · 보스 처치 · 판 클리어를 세어 지급한다.</summary>
    public static void Track(NormalStageSystem stage, int runNo)
    {
        BeginRun();
        int credited = stage.ActIndex; // 이어 하는 판이면 이미 준 웨이브 다음부터
        stage.OnStartWaveFrontSubject.Subscribe(_ =>
        {
            int passed = System.Math.Min(stage.ActIndex, stage.GetActCount());
            var waves = stage.Waves;
            for (; credited < passed; credited++)
            {
                int amount = WAVE + (waves[credited] is BossWave ? BOSS : 0);
                Grant(amount, battle: true);
            }
        }).AddTo(stage);
    }

    /// <summary>판이 끝났을 때(클리어 기록 전) 부른다.</summary>
    public static void OnRunEnd(bool cleared, bool firstClear)
    {
        if (cleared) Grant(firstClear ? FIRST_CLEAR : RECLEAR, battle: false);
        DatabaseCenter.Get<SteamMetaDB>().Save();
    }

    /// <summary>유물 도감 10종마다(SteamMeta.RecordArtifact). 판 밖 보상이라 훈장 배율(107)은 안 붙고 연구소 +10%만 붙는다.</summary>
    public static void GrantCodex(int amount) => Grant(amount, battle: false, permanent: true);

    public static void GrantGoldBlessing(int tier) => Grant(GOLD_BLESSING[tier], battle: false);

    private static void Grant(int amount, bool battle, bool permanent = false)
    {
        if (SteamResume.Restoring) return;
        float value = amount * (1 + LabBonus + (battle ? RunBattleBonus : 0)) + runPending;
        int whole = (int)value;
        runPending = value - whole;
        if (whole <= 0) return;
        RunEarned += whole;
        int pay = System.Math.Max(0, permanent ? whole : RunEarned - Paid);
        Paid += pay;
        DatabaseCenter.Get<SteamMetaDB>().AddMedals(pay);
        SteamResume.OnMedalPaid(whole, Paid, permanent);
    }
}
