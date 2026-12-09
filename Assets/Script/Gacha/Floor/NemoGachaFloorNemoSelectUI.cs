using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UniRx;
using UnityEngine.UI;
using Zenject;

public class NemoGachaFloorNemoSelectUI : MonoBehaviour
{
    [SerializeField] private SlicedFilledImage progressBar;
    [SerializeField] private ItemIconUI rewardIcon;
    [SerializeField] private TextMeshProUGUI gachaCountText;
    [SerializeField] private TextMeshProUGUI reward4StarText;
    [SerializeField] private GameObject canClaimObject;

    [Inject] private NemoGachaFloorSystem nemoGachaFloorSystem;
    [Inject] private PopupAgent popupAgent;

    [SerializeField] private int floorStar = 3;

    public void Start()
    {
        // nemoGachaFloorSystem.OnGachaCountChanged.Subscribe(_ =>
        // {
        //     SetUI();
        // }).AddTo(this);

        SaveDataManager.Instance.OnSaveSuccess.Subscribe(_ =>
        {
            SetUI();
        }).AddTo(this);

        SetUI();
    }

    public void SetUI()
    {
        int nowRewardCount = nemoGachaFloorSystem.GetNowGachaReward(floorStar);
        int gachaCount = nemoGachaFloorSystem.GetGachaCount(floorStar);

        gachaCountText.text = string.Format("뽑기 횟수: {0}/{1}회", gachaCount, NemoGachaFloorSystem.GetRewardGachaCount(floorStar));
        int rewardCount = nemoGachaFloorSystem.GetNowGachaReward(floorStar);

        progressBar.fillAmount = (float)(gachaCount % NemoGachaFloorSystem.GetRewardGachaCount(floorStar)) / NemoGachaFloorSystem.GetRewardGachaCount(floorStar);
        // rewardIcon.SetItem(NemoGachaFloorSystem.REWARD_ID, nowRewardCount);
        reward4StarText.text = string.Format("4성 선택 {0}회", rewardCount);
        rewardIcon.SetItem(1040, rewardCount);

        canClaimObject.gameObject.SetActive(nowRewardCount > 0);
    }

    public void OnReward()
    {
        ItemArgs item = nemoGachaFloorSystem.Get4StarSelectReward(floorStar);

        int count = (int)item.value;
        popupAgent.PushPopup("Popup/GradeSelect").GetComponent<NemoGradeSelectPopup>().Init(GachaRatioInfoDatabase.Rarity.Unique, (int)count, 0, (selectedIds) =>
        {
            nemoGachaFloorSystem.Discount4StarSelectReward(floorStar, count);
            SetUI();
        });
        SetUI();
    }
}
