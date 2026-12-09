using UnityEngine;
using System.Collections.Generic;
using Zenject;
using UnityEngine.UI;
using TMPro;

public class StageFactorySkipPopup : MonoBehaviour
{
    [SerializeField] private List<ItemIconUI> itemIconUIs;
    [Inject] private StageFactorySystem stageFactorySystem;
    [Inject] private PopupAgent popupAgent;
    [SerializeField] private UnityEngine.UI.Button adsButton;
    [SerializeField] private TextMeshProUGUI leftAdsText;

    public void Start()
    {
        List<ItemArgs> rewards = stageFactorySystem.GetSkipAllReward(4*60);

        for(int i = 0; i < itemIconUIs.Count; ++i)
        {
            if(i < rewards.Count)
            {
                itemIconUIs[i].SetItem(rewards[i]);
                itemIconUIs[i].gameObject.SetActive(true);
            }
            else
            {
                itemIconUIs[i].gameObject.SetActive(false);
            }
        }

        SetAdsButton();
    }

    public void OnClickAdsButton()
    {
        AdjustManager.Instance.ShowAds(() => { 
            List<ItemArgs> rewards = stageFactorySystem.OnSkipAll(4*60);

            if(rewards != null)
            {
                ItemRewardPopup itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
                itemRewardPopup.SetReward(rewards);
            }

            SetAdsButton();
        }, "stage_factory_skip");
    }
    public void SetAdsButton()
    {
        int leftAdsCount = StageFactorySystem.MAX_ADS_COUNT - stageFactorySystem.GetAdsCount();
        adsButton.interactable = leftAdsCount > 0;
        leftAdsText.text = $"{leftAdsCount}/{StageFactorySystem.MAX_ADS_COUNT}";
    }
}
