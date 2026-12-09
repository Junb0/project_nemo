using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System;
using UniRx;
using DG.Tweening;
using System.Numerics;

public class PlantElement : MonoBehaviour
{
    [SerializeField] private Image plantImage;
    [SerializeField] private TextMeshProUGUI plantName;
    [SerializeField] private TextMeshProUGUI leapCount;
    [SerializeField] private TextMeshProUGUI leftTime;
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private TextMeshProUGUI unlockCostText;

    [SerializeField] private SlicedFilledImage waterBar;
    [SerializeField] private GameObject lockObject;
    [SerializeField] private GameObject unlockObject;
    [SerializeField] private Button unlockButton;
    public Button UnlockButton => unlockButton;
    [SerializeField] private Button addWaterButton;
    public Button AddWaterButton => addWaterButton;

    [SerializeField] private int id;
    private GardenDatabase.PlantData plantData;
    public GardenDatabase.PlantData PlantData => plantData;

    public Subject<GardenDatabase.PlantData> OnClickPlant = new Subject<GardenDatabase.PlantData>();

    [SerializeField] private RedDot waterRedDot;
    [SerializeField] private RedDot levelUpRedDot;

    public void Awake()
    {
        GardenDatabase gardenDatabase = DatabaseCenter.Get<GardenDatabase>();
        GardenInfoDatabase gardenInfoDatabase = DatabaseCenter.Get<GardenInfoDatabase>();
        plantData = gardenDatabase.GetPlantData(id);
        if(plantData != null)
        {
            SetPlantData(plantData);

            if(plantData.saveData.level == 0)
            {
                SetUnlockCost();

                ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
                itemsDB.OnChangedItemValue
                .Where(item => item == 50)
                .Subscribe(_ =>
                {
                    SetUnlockCost();
                }).AddTo(this);
            }
        }

        // GardenInfoDatabase.PlantInfo plantInfo = gardenInfoDatabase.GetPlantInfo(id);

        plantImage.sprite = AddressableLoader.GetSprite("Plant/" + id);
        plantImage.SetNativeSize();

        waterRedDot.SetPath(GardenDatabase.PlantWaterRedDotPath + id);
        levelUpRedDot.SetPath(GardenDatabase.PlantLevelRedDotPath + id);
    }

    public void SetUnlockCost()
    {
        GardenInfoDatabase gardenInfoDatabase = DatabaseCenter.Get<GardenInfoDatabase>();
        BigInteger req = gardenInfoDatabase.GetUpgradeCost(id, 1);
        unlockCostText.text = BigNumber.BigIntegerManager.GetUnitAlphabet(req);
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        BigInteger leapCount = itemsDB.GetItem(50).value;
        unlockButton.interactable = req <= leapCount;
    }
    

    public void SetPlantData(GardenDatabase.PlantData plantData)
    {
        GardenInfoDatabase gardenInfoDatabase = DatabaseCenter.Get<GardenInfoDatabase>();
        this.plantData = plantData;
        plantName.text = gardenInfoDatabase.GetName(plantData.saveData.id);
        leapCount.text = BigNumber.BigIntegerManager.GetUnitAlphabet(plantData.saveData.leapStack);
        SetWaterText();
        waterBar.fillAmount = (float)plantData.saveData.water / plantData.GetMaxTime();
        SetLevelText();

        if(plantData.saveData.water > 0)
        {
            SetActiveTween();
        }

        plantData.OnChangeLeap.Subscribe(_ =>
        {
            leapCount.text = BigNumber.BigIntegerManager.GetUnitAlphabet(plantData.saveData.leapStack);
        }).AddTo(this);

        plantData.OnChangeWater.Subscribe(_ =>
        {
            SetWaterText();
            waterBar.fillAmount = (float)plantData.saveData.water / plantData.GetMaxTime();
        }).AddTo(this);

        plantData.OnChangeLevel.Subscribe(_ =>
        {
            SetLevelText();

            lockObject.SetActive(plantData.saveData.level == 0);
            unlockObject.SetActive(plantData.saveData.level > 0);
        }).AddTo(this);
        lockObject.SetActive(plantData.saveData.level == 0);
        unlockObject.SetActive(plantData.saveData.level > 0);
    }

    public void SetLevelText()
    {
        levelText.text = "LV " + plantData.saveData.level.ToString();
    }

    public void SetActiveTween()
    {
        plantImage.transform.DOScaleY(1.1f, 1f).SetLoops(-1, LoopType.Yoyo);
    }

    public void SetWaterText()
    {
        System.TimeSpan timeSpan = System.TimeSpan.FromSeconds(plantData.saveData.water);
        leftTime.text = timeSpan.ToString("hh\\:mm\\:ss");
    }

    public void OnUnlock()
    {
        GardenDatabase gardenDatabase = DatabaseCenter.Get<GardenDatabase>();
        gardenDatabase.OpenPlant(id);
        waterRedDot.SetPath(GardenDatabase.PlantWaterRedDotPath + id);
        levelUpRedDot.SetPath(GardenDatabase.PlantLevelRedDotPath + id);
    }

    public void OnAddWater()
    {
        plantData.AddWater();
        EventBroadcaster.Broadcast<PlaySFX>(new PlaySFX(31, UnityEngine.Vector3.zero));
        SaveDataManager.Instance.SaveImmediately();
    }

    public void OnHarvest()
    {
        GardenDatabase gardenDatabase = DatabaseCenter.Get<GardenDatabase>();
        gardenDatabase.Harvest(id);
        EventBroadcaster.Broadcast(new FlowDot.Events.QuestAction(MainQuestInfoDatabase.MainQuestGoalType.HarvestGarden, 1));
    }

    public void OnOpenPlant()
    {
        OnClickPlant.OnNext(plantData);
    }
}
