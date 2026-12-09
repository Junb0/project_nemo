using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UniRx;

public class DailyShopRecycleButton : MonoBehaviour
{
    [SerializeField] private Button recycleButton;
    [SerializeField] private TextMeshProUGUI recycleText;

    public void Start()
    {
        SetText();

        DailyShopDB dailyShopDB = DatabaseCenter.Get<DailyShopDB>();
        dailyShopDB.RecycleSubject.Subscribe(_ =>
        {
            SetText();
        });
    }

    public void SetText()
    {
        DailyShopDB dailyShopDB = DatabaseCenter.Get<DailyShopDB>();
        recycleText.text = "재설정\n" + (2 - dailyShopDB.GetRecycleCount()) + "/2";

        recycleButton.interactable = dailyShopDB.GetRecycleCount() < 2;
    }

    public void OnClick()
    {
        AdjustManager.Instance.ShowAds(() =>
        {
            DailyShopDB dailyShopDB = DatabaseCenter.Get<DailyShopDB>();
            dailyShopDB.Recycle();
        }, "daily_shop_recycle");
    }
}
