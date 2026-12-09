using UnityEngine;
using System.Collections.Generic;
using Zenject;
using UniRx;
using UnityEngine.UI;
using TMPro;

public class OneYearEventAttandanceUI : MonoBehaviour
{
    [System.Serializable]
    public class SaveData
    {
        public bool isAttended = false;
    }

    private List<ItemArgs> rewardList = new List<ItemArgs>()
    {
        new ItemArgs(115, 10),
        new ItemArgs(155, 10),
    };

    public class RedDotChecker
    {
        public RedDotChecker()
        {
            RestoreRedDot();
        }

        public void RestoreRedDot()
        {
            SaveData saveData = SaveDataManager.Instance.Get<SaveData>(OneYearEventAttandanceUI.saveKey);
            
            if(!saveData.isAttended)
            {
                RedDotController.ActiveRedDot(OneYearEventAttandanceUI.REDDOT_KEY);
            }
            else
            {
                RedDotController.DisableRedDot(OneYearEventAttandanceUI.REDDOT_KEY);
            }
        }
    }

    [SerializeField] private ItemIconUI[] rewardItem;
    [Inject] private PeriodicResetHandler periodicResetHandler;
    [Inject] private PopupAgent popupAgent;
    [Inject] private RedDotChecker redDotChecker;
    [SerializeField] private TextMeshProUGUI buttonText;

    [SerializeField] private Button claimButton;

    private SaveData saveData = new SaveData();

    private static string saveKey = "one_year_att";

    public static string REDDOT_KEY = "NobleEvent/Attendance";

    public void Start()
    {
        saveData = SaveDataManager.Instance.Get<SaveData>(saveKey);
        for (int i = 0; i < rewardList.Count; i++)
        {
            rewardItem[i].SetItem(rewardList[i]);
        }

        periodicResetHandler.AddResetCallback(ResetPeriod.Daily, "SpringPAtt2", ResetSave);
        claimButton.interactable = !saveData.isAttended;
        buttonText.text = saveData.isAttended ? "출석완료" : "출석하기";

        claimButton.onClick.AddListener(OnClaimReward);
    }

    public void ResetSave()
    {
        saveData.isAttended = false;
        claimButton.interactable = !saveData.isAttended;
        buttonText.text = saveData.isAttended ? "출석완료" : "출석하기";
    }

    public void OnClaimReward()
    {
        if (saveData.isAttended)
        {
            return;
        }

        saveData.isAttended = true;

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        for (int i = 0; i < rewardList.Count; i++)
        {
            itemsDB.AddItem(rewardList[i].id, rewardList[i].value);
        }

        ItemRewardPopup itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
        itemRewardPopup.SetReward(rewardList);
        claimButton.interactable = !saveData.isAttended;
        buttonText.text = saveData.isAttended ? "출석완료" : "출석하기";

        redDotChecker.RestoreRedDot();
    }
}
