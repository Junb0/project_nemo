using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UniRx;
using BigNumber;
using System.Numerics;
using Zenject;

public class GardenShopElement : MonoBehaviour
{
    private GardenShopInfo gardenShopInfo;
    private GardenShopInfo nextGardenShopInfo;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private TextMeshProUGUI nowValueText;
    [SerializeField] private TextMeshProUGUI nextValueText;
    [SerializeField] private GameObject arrowObject;
    [SerializeField] private TextMeshProUGUI costText;
    [SerializeField] private Button upgradeButton;

    [Inject] private PopupAgent popupAgent;

    private GardenShopSystem gardenShopSystem;

    private int _maxLevel;

    public void Start()
    {
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        itemsDB.OnChangedItemValue.Subscribe(_ =>
        {
            SetButton();
        }).AddTo(this);   
    }

    public void SetInfo(GardenShopSystem gardenShopSystem, GardenShopInfo gardenShopInfo, GardenShopInfo nextGardenShopInfo, int maxLevel)
    {
        this.gardenShopSystem = gardenShopSystem;
        this.nextGardenShopInfo = nextGardenShopInfo;
        this.gardenShopInfo = gardenShopInfo;
        _maxLevel = maxLevel;
        nameText.text = gardenShopInfo.name;
        levelText.text = "LV." + gardenShopInfo.level.ToString() + "/" + _maxLevel.ToString();
        nowValueText.text = gardenShopInfo.value.ToString() + "%";
        SetButton();   
        if(nextGardenShopInfo != null)
        {
            nextValueText.text = nextGardenShopInfo.value.ToString() + "%";
            costText.text = BigIntegerManager.GetUnitAlphabet(nextGardenShopInfo.cost);
        }
    }

    public void SetButton()
    {
        if (gardenShopInfo.level >= _maxLevel)
        {
            upgradeButton.interactable = false;
            costText.text = "최대 레벨 도달";
            arrowObject.SetActive(false);
            nextValueText.gameObject.SetActive(false);
            return;
        }
        arrowObject.SetActive(true);
        nextValueText.gameObject.SetActive(true);

        if(nextGardenShopInfo == null)
        {
            upgradeButton.interactable = false;
            return;
        }

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();

        upgradeButton.interactable = (BigInteger)itemsDB.GetItem(50).value >= (BigInteger)nextGardenShopInfo.cost;
    }

    public void OnClick()
    {
        popupAgent.ShowYesOrNo($"[{gardenShopInfo.name}]를 업그레이드 하시겠습니까?", () =>
        {
            if(gardenShopSystem.TryLevelUp(gardenShopInfo.id))
            {
                Restore();
            }
        }, null);
    }

    public void Restore()
    {
        int level = gardenShopSystem.GetLevel(gardenShopInfo.id);
        GardenShopInfo now = gardenShopSystem.GetShopInfo(gardenShopInfo.id, level);
        GardenShopInfo next = gardenShopSystem.GetShopInfo(gardenShopInfo.id, level + 1);

        SetInfo(gardenShopSystem, now, next, _maxLevel);
    }
}
