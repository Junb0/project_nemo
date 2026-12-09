using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System;

public class PlantStatRow : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI levelText;

    [SerializeField] private Image backgroundImage;

    private GardenInfoDatabase.PlantInfo plantLevelInfo;

    public int level
    {
        get
        {
            return plantLevelInfo.level;
        }
    }
    
    public void SetData(GardenInfoDatabase.PlantInfo plantInfo)
    {
        OutGameValueInfoDatabase outGameValueInfoDatabase = DatabaseCenter.Get<OutGameValueInfoDatabase>();
        this.plantLevelInfo = plantInfo;
        if(string.IsNullOrEmpty(plantLevelInfo.addPower))
        {
            return;
        }
        
        if(Enum.TryParse(plantLevelInfo.addPower, out OutGameValueDatabase.OutGameValueType outGameValueType))
        {
            if(outGameValueType == OutGameValueDatabase.OutGameValueType.WaterMaxTime)
            {
                nameText.text = string.Format("물주기 지속시간 + {0}%", GetWaterValue(plantInfo));
                levelText.text = "Lv." +plantLevelInfo.level.ToString();
            }
            else
            {
                nameText.text = outGameValueInfoDatabase.GetOutGameValueText(outGameValueType, plantLevelInfo.addPowerValue);
                levelText.text = "Lv." +plantLevelInfo.level.ToString();
            }
        }
        else
        {
        }
    }

    public int GetWaterValue(GardenInfoDatabase.PlantInfo plantInfo)
    {
        int value = 0;

        GardenInfoDatabase gardenInfoDatabase = DatabaseCenter.Get<GardenInfoDatabase>();
        GardenInfoDatabase.PlantInfo[] plantInfos = gardenInfoDatabase.GetPlantInfo(plantInfo.id); 

        for(int i = 0; i < plantInfos.Length; ++i)
        {
            if(plantInfos[i].level == plantInfo.level)
            {
                if(plantInfos[i].addPower == OutGameValueDatabase.OutGameValueType.WaterMaxTime.ToString())
                    value += (int)plantInfos[i].addPowerValue;
            }
        }

        return value;   
    }

    public void SetActive(bool active)
    {
        backgroundImage.color = active ? Color.white : Color.gray;
    }
}
