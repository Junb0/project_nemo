using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

/// <summary>
/// 차원 콜로세움 도전 화면(Prefab/UI/Event/Colosseum/Popup Colosseum_Challenge, 노블 스테이지 팝업 복사본).
/// 현재 편성(DeckIcons), 내 기록·순위, 점수 달성 보상(EventStageRewardGroup에 콜로세움 보상을 넣음), 명예의 전당, 도전 버튼.
/// </summary>
public class ColosseumChallengePopup : MonoBehaviour
{
    [SerializeField] private EventStageRewardGroup rewardGroup;
    [SerializeField] private Button startButton;
    [SerializeField] private Button rankButton;
    [SerializeField] private GameObject rankPopupPrefab;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI rankText;

    private ColosseumEventSystem colosseum;
    private SceneLoadingSystem sceneLoadingSystem;
    private PopupAgent popupAgent;

    // PopupAgent.PushPopupPrefab은 Instantiate(Awake) 뒤에 주입하므로 초기화는 주입 메서드에서 한다(EventStageRewardGroup.Start보다 먼저).
    [Inject]
    public void Construct(ColosseumEventSystem colosseum, SceneLoadingSystem sceneLoadingSystem, PopupAgent popupAgent)
    {
        this.colosseum = colosseum;
        this.sceneLoadingSystem = sceneLoadingSystem;
        this.popupAgent = popupAgent;
        rewardGroup.SetRewardSystem(colosseum.ScoreReward);
        startButton.onClick.AddListener(OnStart);
        rankButton.onClick.AddListener(() => this.popupAgent.PushPopupPrefab(rankPopupPrefab));
        Refresh();
    }

    private void OnEnable()
    {
        if (colosseum != null) Refresh();
    }

    private void Refresh()
    {
        var data = ColosseumRecord.Data;
        int week = ColosseumRecord.CurrentWeek;
        if (scoreText != null)
        {
            scoreText.text = string.Format("최고 {0:N0}점 · 이번 주 {1:N0}점", data.bestScore, week >= 0 ? data.weekBest[week] : 0);
        }
        if (rankText != null)
        {
            rankText.text = "주간 " + RankString(ColosseumRecord.WeeklyRank(week)) + " · 최종 " + RankString(ColosseumRecord.FinalRank);
        }
    }

    private static string RankString(SMEventStageRankSystem rank)
    {
        if (rank == null) return "-";
        int value = rank.GetMyRankData().rank;
        return value > 0 ? value + "위" : "-";
    }

    /// <summary>현재 편성 칸의 '자동 장착' 버튼(노블 스테이지 팝업 EventStageInformation과 같은 동작).</summary>
    public void OnClickAutoEquipment()
    {
        popupAgent.ShowYesOrNo("자동으로 장비를 장착합니다.\n기존에 장착하고 있던 장비가 있다면 해제됩니다.",
            () => DatabaseCenter.Get<UserEquipmentDB>().AutoDeckEquip(), null);
    }

    private void OnStart()
    {
        if (!ColosseumRecord.IsEventActive)
        {
            popupAgent.ShowMessage("이벤트 기간이 아닙니다.");
            return;
        }
        ColosseumMainPopup.StartStage(sceneLoadingSystem);
    }
}
