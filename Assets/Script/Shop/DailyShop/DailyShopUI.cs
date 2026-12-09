using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Linq;
using Zenject;

public class DailyShopUI : MonoBehaviour
{
    [SerializeField] private DailyShopButton[] dailyShopButtons;
    [Inject] private PopupAgent popupAgent;

    public void Start()
    {
        DailyShopDB dailyShopDB = DatabaseCenter.Get<DailyShopDB>();
        DailyShopInfoDatabase dailyShopInfoDatabase = DatabaseCenter.Get<DailyShopInfoDatabase>();
        DailyShopElementInfo[] dailyShopElementInfos = dailyShopDB.GetNowElements();

        for (int i = 0; i < dailyShopButtons.Length; i++)
        {
            if(dailyShopElementInfos[i] == null)
            {
                continue;
            }
            dailyShopButtons[i].SetIndex(i);
            dailyShopButtons[i].SetInfoData(dailyShopElementInfos[i]);
            dailyShopButtons[i].SetIsPurchased(dailyShopDB.isPurchased(i));
        }

        dailyShopButtons.Select((x) => x.OnClickSubject).Merge().Subscribe(index =>
        {
            List<ItemArgs> itemArgs = dailyShopDB.Purchase(index);
            if(popupAgent != null)
            {
                ItemRewardPopup itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
                itemRewardPopup.SetReward(itemArgs);
            }
        });

        dailyShopDB.PurchaseSubject.Subscribe(index =>
        {
            dailyShopButtons[index].SetInfoData(dailyShopElementInfos[index]);
            dailyShopButtons[index].SetIsPurchased(true);
        });

        dailyShopDB.RecycleSubject.Subscribe(_ =>
        {
            ResetElements();
        });
    }   

    public void ResetElements()
    {
        DailyShopDB dailyShopDB = DatabaseCenter.Get<DailyShopDB>();
        DailyShopElementInfo[] dailyShopElementInfos = dailyShopDB.GetNowElements();

        for (int i = 0; i < dailyShopButtons.Length; i++)
        {
            dailyShopButtons[i].SetInfoData(dailyShopElementInfos[i]);
            dailyShopButtons[i].SetIsPurchased(false);
        }
    }
}
