using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UniRx;
using UnityEngine.UI;
using System.Numerics;

public class PlantPopup : MonoBehaviour
{
    [SerializeField] private Image plantImage;
    [SerializeField] private TextMeshProUGUI plantName;
    [SerializeField] private TextMeshProUGUI plantLevelText;

    [Header("Button")]
    [SerializeField] private Button levelUpButton;
    [SerializeField] private Button maxLevelUpButton;
    [SerializeField] private TextMeshProUGUI plantLevelUpCostText;
    [SerializeField] private TextMeshProUGUI plantMaxLevelUpCostText;
    [SerializeField] private TextMeshProUGUI plantMaxAddText;
    
    [Header("Other")]
    [SerializeField] private SlicedFilledImage waterBar;
    [SerializeField] private TextMeshProUGUI leftTime;
    [SerializeField] private PlantStatRow plantStatRowPrefab;
    [SerializeField] private Transform rowParent;

    [SerializeField] private TextMeshProUGUI spawnCountText;
    private List<PlantStatRow> plantStatRows = new List<PlantStatRow>();

    private GardenDatabase.PlantData plantData;

    private CompositeDisposable disposables = new CompositeDisposable();

    public void SetPlantData(GardenDatabase.PlantData plantData)
    {
        GardenInfoDatabase gardenInfoDatabase = DatabaseCenter.Get<GardenInfoDatabase>();
        this.plantData = plantData;
        plantName.text = gardenInfoDatabase.GetName(plantData.id);
        //  plantData.plantInfo.plantName;
        plantLevelText.text = "LV." + plantData.saveData.level.ToString();

        plantImage.sprite = AddressableLoader.GetSprite("Plant/" + plantData.id);
        plantImage.SetNativeSize();

        SetProdText();
        SetLevelUpCostText();

        disposables.Add(plantData.OnChangeLevel.Subscribe(_ =>
        {
            // plantName.text = plantData.plantInfo.plantName;
            plantLevelText.text = "LV." + plantData.saveData.level.ToString();

            SetLevelUpCostText();
            SetProdText();
            for(int i = 0; i < plantStatRows.Count; ++i)
            {
                if(plantData.saveData.level >= plantStatRows[i].level)
                {
                    plantStatRows[i].SetActive(true);
                }
            }
        }));

        disposables.Add(plantData.OnChangeWater.Subscribe(_ =>
        {
            SetWaterText();
            waterBar.fillAmount = (float)plantData.saveData.water / plantData.GetMaxTime();
        }));
        SetWaterText();

        GardenInfoDatabase.PlantInfo[] plantInfos = gardenInfoDatabase.GetAddPowerInfo(plantData.id);
    
        for(int i = 0; i < plantStatRows.Count; i++)
        {
            plantStatRows[i].SetActive(false);
        }

        for (int i = 0; i < plantInfos.Length; i++)
        {
            PlantStatRow plantStatRow = GetPlantStatRow(i);
            plantStatRow.SetData(plantInfos[i]);
            plantStatRow.SetActive(plantData.saveData.level >= plantInfos[i].level);
            plantStatRow.gameObject.SetActive(true);
        }
    }

    public void OnDisable()
    {
        disposables.Clear();
    }

    public void SetProdText()
    {
        spawnCountText.text = "초당 나뭇잎 생산량: ";
        spawnCountText.text += plantData.GetLeafCountPerSecond().ToString();
    }

    public PlantStatRow GetPlantStatRow(int index)
    {
        if(plantStatRows.Count > index)
        {
            return plantStatRows[index];
        }
        else
        {
            PlantStatRow plantStatRow = Instantiate(plantStatRowPrefab, rowParent);
            plantStatRows.Add(plantStatRow);
            return plantStatRow;
        }
    }

    public void SetLevelUpCostText()
    {
        GardenInfoDatabase gardenInfoDatabase = DatabaseCenter.Get<GardenInfoDatabase>();
        GardenDatabase gardenDatabase = DatabaseCenter.Get<GardenDatabase>();
        BigInteger req = gardenInfoDatabase.GetUpgradeCost(plantData.id, plantData.saveData.level + 1);
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();

        BigInteger leapCount = itemsDB.GetItem(50).value;

        levelUpButton.interactable = gardenDatabase.IsCanLevelUp(plantData.id);

        plantLevelUpCostText.text = BigNumber.BigIntegerManager.GetUnitAlphabet(leapCount) + "/" + BigNumber.BigIntegerManager.GetUnitAlphabet(req);

        (int level, BigInteger cost) maxLevelData = gardenDatabase.GetMaxUpgrade(plantData.id);
        plantMaxAddText.text = "레벨업 +" + maxLevelData.level.ToString();
        if(maxLevelData.level == plantData.saveData.level || maxLevelData.level == 0)
        {
            maxLevelUpButton.interactable = false;
            // plantMaxLevelUpCostText.color = Color.red;
        }
        else
        {
            maxLevelUpButton.interactable = true;
            // plantMaxLevelUpCostText.color = Color.black;
        }

        plantMaxLevelUpCostText.text = BigNumber.BigIntegerManager.GetUnitAlphabet(leapCount) + "/" + BigNumber.BigIntegerManager.GetUnitAlphabet(maxLevelData.cost);

    }

    public void OnLevelUp()
    {
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        BigInteger leapCount = itemsDB.GetItem(50).value;

        GardenInfoDatabase gardenInfoDatabase = DatabaseCenter.Get<GardenInfoDatabase>();
        BigInteger req = gardenInfoDatabase.GetUpgradeCost(plantData.id, plantData.saveData.level + 1);

        if(leapCount < req)
        {
            return;
        }
        GardenDatabase gardenDatabase = DatabaseCenter.Get<GardenDatabase>();
        gardenDatabase.AddLevel(plantData.id);

        SetPlantData(plantData);
        EventBroadcaster.Broadcast(new PlaySFX(30, UnityEngine.Vector2.zero));
    }

    public void OnMaxLevelUP()
    {
        GardenDatabase gardenDatabase = DatabaseCenter.Get<GardenDatabase>();
        gardenDatabase.AddMaxLevel(plantData.id);
        SetPlantData(plantData);
        EventBroadcaster.Broadcast(new PlaySFX(30, UnityEngine.Vector2.zero));
    }

    public void SetWaterText()
    {
        System.TimeSpan timeSpan = System.TimeSpan.FromSeconds(plantData.saveData.water);
        leftTime.text = timeSpan.ToString("hh\\:mm\\:ss");
    }

}
