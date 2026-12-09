using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System;

public class InventoryUsePopup : MonoBehaviour
{
    private ItemsData itemsData;
    
    [SerializeField] private InventoryItemInfo inventoryItemInfo;

    [SerializeField] private Slider useSlider;
    [SerializeField] private TextMeshProUGUI countText;

    [SerializeField] private Button useButton;
    [SerializeField] private Button addButton;
    [SerializeField] private Button minusButton;
    [SerializeField] private PopupAgent popupAgent;
    private int count;
    private int maxCount;

    private IUseableItem useableItem;

    private int id;
    
    public void Start()
    {
        useSlider.onValueChanged.AddListener(SliderValueChanged);
    }

    public void SliderValueChanged(float value)
    {
        count = (int)(value);
        SetCountText();
    }

    public void SetItem(int id, ItemsData itemsData, IUseableItem useableItem)
    {
        this.id = id;
        this.itemsData = itemsData;
        useSlider.maxValue = (int)itemsData.value;
        useSlider.value = 1;
        count = 1;
        maxCount = (int)itemsData.value;

        useSlider.value = 1;

        this.useableItem = useableItem;

        if(itemsData.value == 1)
        {
            useSlider.minValue = 0;
        }
        else
        {
            useSlider.minValue = 1;
        }

        inventoryItemInfo.SetItem(id, itemsData);
        SetCountText();
    }

    public void SetCountText()
    {
        countText.text = count.ToString() + "/" + maxCount.ToString();

        minusButton.gameObject.SetActive(count > 1);
        addButton.gameObject.SetActive(count < maxCount);

        useButton.interactable = count > 0 && count <= maxCount;
    }

    public void OnUse()
    {
        popupAgent.ClosePopup();

        KeyValuePair<int, ItemsData>[] rewards = useableItem.Use(count);
        if(rewards == null)
        {
            return;
        }
        if(useableItem is IUseableDelayUseItem)
        {
            // Handle delay use item logic here if needed
            return;
        }
        ItemRewardPopup itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
        itemRewardPopup.SetReward(rewards);

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        itemsDB.AddItem(id, -count);
    }

    public void OnAddUseCount()
    {
        if(count < maxCount)
        {
            count++;
            useSlider.value = count;
            SetCountText();
        }
    }

    public void OnMinusUseCount()
    {
        if(count > 1)
        {
            count--;
            useSlider.value = count;
            SetCountText();
        }
    }
}
