using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EquipmentIconWithNemo : EquipmentIcon
{
    [SerializeField] private NemoIcon nemoIcon;
    [SerializeField] private Button button;
    [SerializeField] private TextMeshProUGUI nemoLevelText;
    [SerializeField] private GameObject nemoLevelObject;

    public void SetNemo(int id)
    {
        if(id <= 0)
        {
            nemoIcon.gameObject.SetActive(false);
            return;
        }

        nemoIcon.gameObject.SetActive(true);
        nemoIcon.SetId(id);
    }

    public override void SetEquipmentData(EquipmentData equipmentData)
    {
        base.SetEquipmentData(equipmentData);

        if(equipmentData != null)
        {
            SetNemo(equipmentData.equipmentingNemo);
        }
        else
        {
            SetNemo(0);
        }
    }

    public void SetInteractable(bool isInteractable)
    {
        button.interactable = isInteractable;
    }

    public void SetActiveNemoLevel(bool isActive)
    {
        nemoLevelObject.SetActive(isActive);
    }

    public void SetTargetNemoLevel(int level)
    {
        nemoLevelText.text = "네모 LV." + level.ToString() + "\n필요";
    }
}
