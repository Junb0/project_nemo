using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UniRx;
using Zenject;

public class MainQuestPanel : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI progressText;

    [SerializeField] private ItemIconUI rewardImage;

    [SerializeField] private Button clearButton;
    [SerializeField] private SlicedFilledImage progressImage;

    [Inject] private PopupAgent popupAgent;

    public void Start()
    {
        MainQuestDB mainQuestDB = DatabaseCenter.Get<MainQuestDB>();
        SetQuest(mainQuestDB.SaveData); 

        mainQuestDB.OnChangeProgress.Subscribe(progress =>
        {
            SetQuest(mainQuestDB.SaveData);
        }).AddTo(this);  
    }

    public void SetQuest(MainQuestDB.MainQuestSaveData mainQuestSaveData)
    {
        MainQuestInfoDatabase mainQuestInfoDatabase = DatabaseCenter.Get<MainQuestInfoDatabase>();
        MainQuestInfoDatabase.MainQuestInfoData questInfo = mainQuestInfoDatabase.GetMainQuestInfo(mainQuestSaveData.currentId);
        titleText.text = questInfo.mainquestName + " ";

        progressText.text = mainQuestSaveData.progress + "/" + questInfo.mainQuestGoalValue;
        progressImage.fillAmount = (float)mainQuestSaveData.progress / questInfo.mainQuestGoalValue;
        // progressText.text = mainQuestSaveData.progress + "/" + questInfo.mainQuestGoldValue;

        rewardImage.SetItem(questInfo.mainquestReward, questInfo.mainquestRewardAmount);

        clearButton.interactable = mainQuestSaveData.progress >= questInfo.mainQuestGoalValue;
    }

    public void OnReward()
    {
        MainQuestDB mainQuestDB = DatabaseCenter.Get<MainQuestDB>();

        List<ItemArgs> itemArgs = mainQuestDB.SetClear();
        SetQuest(mainQuestDB.SaveData); 
        ItemRewardPopup itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
        itemRewardPopup.SetReward(itemArgs);
    }

    public void OnImmediateClear()
    {
        MainQuestDB mainQuestDB = DatabaseCenter.Get<MainQuestDB>();

        mainQuestDB.SetClear(true);
        SetQuest(mainQuestDB.SaveData);
    }
}
