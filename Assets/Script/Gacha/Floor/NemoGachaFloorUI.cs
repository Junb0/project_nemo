using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UniRx;
using UnityEngine.UI;
using Zenject;
using BackEnd;

public class NemoGachaFloorUI : MonoBehaviour
{
    [SerializeField] private SlicedFilledImage progressBar;
    [SerializeField] private ItemIconUI rewardIcon;
    [SerializeField] private TextMeshProUGUI gachaCountText;
    [SerializeField] private GameObject canClaimObject;

    [Inject] private NemoGachaFloorSystem nemoGachaFloorSystem;
    [Inject] private PopupAgent popupAgent;

    [SerializeField] private int floorStar = 3;

    public void Start()
    {
        nemoGachaFloorSystem.OnGachaCountChanged.Subscribe(_ =>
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

        progressBar.fillAmount = (float)(gachaCount % NemoGachaFloorSystem.GetRewardGachaCount(floorStar)) / NemoGachaFloorSystem.GetRewardGachaCount(floorStar);
        rewardIcon.SetItem(NemoGachaFloorSystem.REWARD_ID, nowRewardCount);

        canClaimObject.gameObject.SetActive(nowRewardCount > 0);
    }

    public void OnReward()
    {
        List<ItemArgs> items = nemoGachaFloorSystem.GetGachaReward(floorStar);

        if(items.Count > 0)
        {
            ItemRewardPopup itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
            itemRewardPopup.SetReward(items);
        }

        SetUI();

        Param param = new Param();
        for (int i = 0; i < items.Count; ++i)
        {
            param.Add("item" + i, items[i].id);
            param.Add("count" + i, items[i].value.ToString());
        }
        Backend.GameLog.InsertLogV2("NemoGachaFloorReward", param);
        SaveDataManager.Instance.SaveImmediately();
    }
}
