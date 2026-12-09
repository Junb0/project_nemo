using System.Collections.Generic;
using TMPro;
using UniRx;
using UnityEngine;
using Zenject;

/// <summary>
/// 차원 콜로세움 이벤트 허브(Prefab/UI/Event/Colosseum/Popup Colosseum_Main).
/// 로비 왼쪽 사이드바 버튼(LobbyEventActiveObject, 이벤트 id ColosseumConfig.EVENT_ID)이 띄운다.
/// 메뉴: 도전(Popup Colosseum_Challenge), 명예의 전당(Popup Colosseum_Ranking), 도전 미션(Popup Colosseum_Quest),
/// 상점(Popup Colosseum_Shop, 공용 상점 그룹 1200), 패스(Popup Colosseum_Pass). 출석 줄과 패스 진행도는 여기서 직접 그린다.
/// </summary>
public class ColosseumMainPopup : MonoBehaviour
{
    [SerializeField] private GameObject challengePopupPrefab;
    [SerializeField] private GameObject rankPopupPrefab;
    [SerializeField] private SMEventQuestPopup questPopupPrefab;
    [SerializeField] private GameObject shopPopupPrefab;
    [SerializeField] private PassPopup_Ruby passPopupPrefab;

    [Header("출석")]
    [SerializeField] private ItemIconUI[] attendanceRewardIcons;
    [SerializeField] private TextMeshProUGUI attendanceButtonText;
    [SerializeField] private UnityEngine.UI.Button attendanceButton;

    [Header("패스 진행도")]
    [SerializeField] private TextMeshProUGUI passLevelText;
    [SerializeField] private TextMeshProUGUI passProgressText;
    [SerializeField] private SlicedFilledImage passProgressBar;

    private PopupAgent popupAgent;
    private SceneLoadingSystem sceneLoadingSystem;
    private ColosseumEventSystem colosseum;

    // PopupAgent.PushPopupPrefab은 Instantiate(Awake·OnEnable) 뒤에 주입하므로 초기화는 주입 메서드에서 한다.
    [Inject]
    public void Construct(PopupAgent popupAgent, SceneLoadingSystem sceneLoadingSystem, ColosseumEventSystem colosseum)
    {
        this.popupAgent = popupAgent;
        this.sceneLoadingSystem = sceneLoadingSystem;
        this.colosseum = colosseum;
        colosseum.OnHubOpened();
        colosseum.OnChanged.Subscribe(_ => Refresh()).AddTo(this);
        colosseum.Pass.CurrentPass.OnExpSet.Subscribe(_ => Refresh()).AddTo(this);
        Refresh();
    }

    private void Refresh()
    {
        RefreshAttendance();
        RefreshPass();
    }

    private void RefreshAttendance()
    {
        var data = colosseum.Data;
        var rewards = colosseum.AttendanceRewards;
        // 받을 수 있는 첫날, 다 받았으면 다음 날 보상을 보여 준다.
        int showDay = Mathf.Clamp(data.claimedAttendDay + 1, 1, rewards.Count);
        var reward = rewards[showDay - 1];
        var items = new List<ItemArgs> { new ItemArgs(reward.reward_id, reward.reward_amount) };
        if (reward.reward_2_id != 0) items.Add(new ItemArgs(reward.reward_2_id, reward.reward_2_amount));
        for (int i = 0; i < attendanceRewardIcons.Length; i++)
        {
            attendanceRewardIcons[i].gameObject.SetActive(i < items.Count);
            if (i < items.Count) attendanceRewardIcons[i].SetItem(items[i]);
        }
        bool claimable = data.attendDay > data.claimedAttendDay;
        if (attendanceButton != null) attendanceButton.interactable = claimable;
        if (attendanceButtonText != null) attendanceButtonText.text = claimable ? "출석하기" : (data.claimedAttendDay >= rewards.Count ? "완료" : showDay + "일차");
    }

    private void RefreshPass()
    {
        var pass = colosseum.Pass.CurrentPass;
        int playDays = colosseum.Data.playDays;
        if (passLevelText != null) passLevelText.text = pass.CurrentLevel.ToString();
        if (passProgressText != null) passProgressText.text = Mathf.Min(playDays, pass.MaxLevel) + " / " + pass.MaxLevel + "일";
        if (passProgressBar != null) passProgressBar.fillAmount = pass.MaxLevel == 0 ? 0 : Mathf.Clamp01((float)playDays / pass.MaxLevel);
    }

    public void OnChallenge()
    {
        popupAgent.PushPopupPrefab(challengePopupPrefab);
    }

    public void OnRanking()
    {
        popupAgent.PushPopupPrefab(rankPopupPrefab);
    }

    public void OnMission()
    {
        popupAgent.PushPopupPrefab(questPopupPrefab).SetQuestSystem(colosseum.Quest, ColosseumConfig.EVENT_ID);
    }

    public void OnShop()
    {
        popupAgent.PushPopupPrefab(shopPopupPrefab);
    }

    public void OnPass()
    {
        popupAgent.PushPopupPrefab(passPopupPrefab).SetProduct("colosseum_pass", colosseum.Pass.CurrentPass, colosseum.Pass);
    }

    public void OnClaimAttendance()
    {
        var items = colosseum.ClaimAttendance();
        if (items.Count == 0) return;
        popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>().SetReward(items);
    }

    public void OnNotReady()
    {
        popupAgent.ShowMessage("준비 중입니다.");
    }

    /// <summary>콜로세움 스테이지(1200-1)로 들어간다. 길드레이드 입장(GuildRadeButton)과 같은 방식.</summary>
    public static void StartStage(SceneLoadingSystem loading)
    {
        NormalStageSystem.STAGE_KEY = ColosseumConfig.STAGE_KEY;
        NormalStageSystem.STAGE_TYPE = StageType.STAGE;
        NormalStageSystem.STAGE_SEED = Random.Range(0, int.MaxValue);
        StageFlowController.SetStageKey(ColosseumConfig.STAGE_KEY, ColosseumConfig.WORLD, ColosseumConfig.STAGE, ColosseumConfig.STAGE_KEY, new StageFlowData
        {
            stageInfoDatabase = DatabaseCenter.Get<StageInfoDatabase>(),
            targetStageDB = DatabaseCenter.Get<StageDB>(),
        });
        loading.StartLoad(2, 3);
    }
}
