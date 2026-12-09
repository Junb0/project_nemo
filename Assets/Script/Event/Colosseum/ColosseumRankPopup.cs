using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 차원 콜로세움 명예의 전당(Prefab/UI/Event/Colosseum/Popup Colosseum_Ranking, Popup EventRanking 복사본).
/// '이번 주'/'최종' 버튼으로 EventRankPopup의 랭킹과 SMEventRankRewardPopup의 상자 안내를 함께 바꾼다.
/// 리더보드 UUID가 아직 없으면(콘솔 설정 전) 목록 대신 안내 문구를 보인다.
/// </summary>
public class ColosseumRankPopup : MonoBehaviour
{
    private static readonly int[] WeeklyBoxes = { 168, 169, 170, 171, 172, 173, 174, 175, 176 };
    private static readonly int[] FinalBoxes = { 177, 178, 179, 180, 181, 182, 183, 184, 185 };

    [SerializeField] private EventRankPopup rankPopup;
    [SerializeField] private SMEventRankRewardPopup rewardPopup;
    [SerializeField] private Button weeklyButton;
    [SerializeField] private Button finalButton;
    [SerializeField] private TextMeshProUGUI infoText;
    [SerializeField] private GameObject rankList;
    [SerializeField] private TextMeshProUGUI emptyText;
    [SerializeField] private GameObject myRankObject;

    private void Awake()
    {
        weeklyButton.onClick.AddListener(() => Show(false));
        finalButton.onClick.AddListener(() => Show(true));
        Show(false);
    }

    private void Show(bool final)
    {
        weeklyButton.interactable = final;
        finalButton.interactable = !final;

        int week = Math.Max(0, ColosseumRecord.CurrentWeek);
        SMEventStageRankSystem rank = final ? ColosseumRecord.FinalRank : ColosseumRecord.WeeklyRank(week);
        rewardPopup.SetRewardBoxes(final ? FinalBoxes : WeeklyBoxes);

        // 랭킹이 없으면 EventRankPopup을 끈다(끄지 않으면 Start에서 여름 이벤트 랭킹을 대신 보여 준다).
        bool hasRank = rank != null;
        rankPopup.enabled = hasRank;
        if (rankList != null) rankList.SetActive(hasRank);
        if (myRankObject != null) myRankObject.SetActive(hasRank);
        if (emptyText != null)
        {
            emptyText.gameObject.SetActive(!hasRank);
            emptyText.text = "랭킹 준비 중입니다.";
        }
        if (hasRank) rankPopup.SetRankSystem(rank);

        if (infoText != null)
        {
            DateTime start = ColosseumRecord.EventStart;
            DateTime end = final ? start.AddDays(7 * ColosseumConfig.WEEK_COUNT) : start.AddDays(7 * (week + 1));
            infoText.text = (final ? "최종 랭킹" : (week + 1) + "주차 랭킹") + " 마감 [" + end.AddSeconds(-1).ToString("yyyy-MM-dd HH:mm:ss") + "]\n\n"
                + "마감 후 우편함으로 순위 상자가 지급됩니다.\n"
                + (final ? "칭호는 최종 랭킹 10위권까지 지급됩니다." : "주간 랭킹은 매주 그 주의 최고 기록으로 집계됩니다.");
        }
    }
}
