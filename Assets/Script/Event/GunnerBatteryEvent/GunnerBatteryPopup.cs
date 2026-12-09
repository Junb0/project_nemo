using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;
using TMPro;
using UnityEngine.UI;

public class GunnerBatteryPopup : MonoBehaviour
{
    [Inject(Id = "2")] private GunnerBatteryEventSystem gunnerBatteryEventSystem;

    [SerializeField] private SlicedFilledImage batteryImage;
    [SerializeField] private TextMeshProUGUI batteryText;

    [SerializeField] private Image gunnerImage;
    [SerializeField] private Sprite lowImage;
    [SerializeField] private Sprite middleImage;
    [SerializeField] private Sprite highImage;

    [SerializeField] private TextMeshProUGUI descriptionText;

    [SerializeField] private SMEventCoinShopPopup coinShopPopup;

    [TextArea] [SerializeField] private string descriptionFormat = "스태미나를 {0}소모할 때 배터리가 {1}씩 충천되며, 행운의 총알을 {2}개 획득할 수 있습니다.\n 배터리가 100%가 되면 행운의 총알을 획득할 수 없습니다.\n배터리는 하루에 한번 초기화 됩니다.";

    public void Start()
    {
        // Initialize the popup with the event system data
        UpdateBatteryUI();

        coinShopPopup.SetCoinShop(gunnerBatteryEventSystem.CoinShopSystem);

        descriptionText.text = string.Format(descriptionFormat,
            gunnerBatteryEventSystem.EventInfo.addBatteryUnit,
            gunnerBatteryEventSystem.EventInfo.addBatteryPercent,
            gunnerBatteryEventSystem.EventInfo.addCoinMultiplier);
    }

    public void UpdateBatteryUI()
    {
        batteryImage.fillAmount = gunnerBatteryEventSystem.GetBattery() / 100f;
        batteryText.text = $"{gunnerBatteryEventSystem.GetBattery()}%";

        int battery = gunnerBatteryEventSystem.GetBattery();

        if (battery < 30)
        {
            gunnerImage.sprite = lowImage;
            // descriptionText.text = "Battery is low. Use items to recharge.";
        }
        else if (battery < 70)
        {
            gunnerImage.sprite = middleImage;
            // descriptionText.text = "Battery is at a moderate level. Keep it up!";
        }
        else
        {
            gunnerImage.sprite = highImage;
            // descriptionText.text = "Battery is high! You're ready for action!";
        }
    }
}
