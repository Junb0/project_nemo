using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using UniRx;
using TMPro;
using Zenject;
using System.Numerics;

public class NemoGarden : MonoBehaviour
{
    [SerializeField] private PlantElement[] plantElements;
    public PlantElement[] PlantElements => plantElements;
    [SerializeField] private PlantPopup plantPopup;
    [Inject] private PopupAgent popupAgent;

    [SerializeField] private TextMeshProUGUI allHarvestText;

    private System.DateTime lastSaveTime = System.DateTime.MinValue;

    public void Start()
    {
        plantElements.Select(x => x.OnClickPlant).Merge().Subscribe(plantData =>
        {
            plantPopup.SetPlantData(plantData);
            plantPopup.gameObject.SetActive(true);
        }).AddTo(this);
        SetAllHarvestText();

        plantElements.Select(x => x.PlantData.OnChangeLeap).Merge().Subscribe(_ =>
        {
            SetAllHarvestText();
        }).AddTo(this);
        EventBroadcaster.Broadcast(new FlowDot.Events.QuestAction(MainQuestInfoDatabase.MainQuestGoalType.EnterGarden, 1));
    }

    public void OnDisable()
    {
        GardenDatabase gardenDatabase = DatabaseCenter.Get<GardenDatabase>();

        if(lastSaveTime == System.DateTime.MinValue)
        {
            // gardenDatabase.SaveAll();
            lastSaveTime = System.DateTime.Now;
        }
        else if(System.DateTime.Now - lastSaveTime > System.TimeSpan.FromMinutes(1))
        {
            // gardenDatabase.SaveAll();
            lastSaveTime = System.DateTime.Now;
        }
    }
    public void OnHarvestAll()
    {
        BigInteger count = 0;
        GardenDatabase gardenDatabase = DatabaseCenter.Get<GardenDatabase>();

        for (int i = 0; i < plantElements.Length; i++)
        {
            count += plantElements[i].PlantData.saveData.leapStack;
        }
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        itemsDB.AddItem(50, count);
        for (int i = 0; i < plantElements.Length; i++)
        {
            gardenDatabase.GetPlantData(plantElements[i].PlantData.id).ClearLeap();
            // gardenDatabase.SaveData(plantElements[i].PlantData);
        }
        SetAllHarvestText();
        EventBroadcaster.Broadcast(new FlowDot.Events.QuestAction(MainQuestInfoDatabase.MainQuestGoalType.HarvestGarden, 1));

        // ItemRewardPopup itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
        // List<ItemArgs> itemArgs = new List<ItemArgs>
        // {
        //     new ItemArgs(50, count)
        // };
        // itemRewardPopup.SetReward(itemArgs);
    }

    public void SetAllHarvestText()
    {
        BigInteger count = 0;

        for (int i = 0; i < plantElements.Length; i++)
        {
            if(plantElements[i].PlantData != null)
                count += plantElements[i].PlantData.saveData.leapStack;
        }

        allHarvestText.text = BigNumber.BigIntegerManager.GetUnitAlphabet(count);
    }

    public void AllAddWater()
    {
        for (int i = 0; i < plantElements.Length; i++)
        {
            plantElements[i].OnAddWater();
        }
    }
}
