using UnityEngine;
using UnityEngine.UI;
using BackEnd;
using Zenject;
using TMPro;
using System.Collections.Generic;

public class CouponUI : MonoBehaviour
{
    [SerializeField] private TMP_InputField couponInputField;
    [SerializeField] private Button confirmButton;
    [Inject] private PopupAgent popupAgent;

    private void Start()
    {
        confirmButton.onClick.AddListener(OnConfirm);
    }
    public void OnConfirm()
    {
        string couponCode = couponInputField.text;

        if (string.IsNullOrEmpty(couponCode))
        {
            popupAgent.ShowMessage("쿠폰 코드를 입력해주세요.");
            return;
        }

        BackendReturnObject response = Backend.Coupon.UseCoupon(couponCode);

        if (response.IsSuccess())
        {
            List<ItemArgs> itemArgs = new List<ItemArgs>();
            foreach (LitJson.JsonData item in response.GetReturnValuetoJSON()["itemObject"])
            {
                if (item["item"].ContainsKey("item_id"))
                {
                    int itemId = int.Parse(item["item"]["item_id"].ToString());
                    int itemValue = int.Parse(item["itemCount"].ToString());
                    itemArgs.Add(new ItemArgs(itemId, itemValue));
                }
                else if (item["item"].ContainsKey("title_id"))
                {
                    int titleId = int.Parse(item["item"]["title_id"].ToString());
                    PlayerTitleDB playerTitleDB = DatabaseCenter.Get<PlayerTitleDB>();
                    playerTitleDB.AddTitle(titleId);
                }
            }
            if (itemArgs.Count == 0)
            {
                SaveDataManager.Instance.SaveImmediately();
                return;
            }
            ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
            itemsDB.AddItem(itemArgs);

            ItemRewardPopup itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
            itemRewardPopup.SetReward(itemArgs);

            SaveDataManager.Instance.SaveImmediately();
            // 추가적인 로직: 예를 들어, 아이템 지급 등
        }
        else
        {
            popupAgent.ShowMessage("쿠폰 사용에 실패했습니다: " + response.GetMessage());
        }
    }
}