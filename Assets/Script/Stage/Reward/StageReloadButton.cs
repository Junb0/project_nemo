using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class StageReloadButton : MonoBehaviour
{
    private int reloadCount = 5;
    private int freeReloadCount = 2;
    private StageRewardUI stageRewardUI;
    private Button reloadButton;

    public void UpdateButton()
    {
        // 스팀판 연구소 "물류폭주": 판당 무료 재설정 +1(docs/steam/PLAN.md 2-9)
        int labExtra = SteamLab.IntValue(OutGameValueDatabase.OutGameValueType.ShopRefreshCount);
        freeReloadCount = 2 + labExtra;
        reloadCount = 5 + labExtra;
        if (StageSpecialStat.adsCount >= freeReloadCount)
        {
            reloadButton.transform.GetChild(1).gameObject.SetActive(true);
            reloadButton.transform.GetChild(0).GetComponent<RectTransform>().anchoredPosition = new Vector2(23.1f,0);
            reloadButton.transform.GetChild(0).GetComponent<TMP_Text>().text = "재설정\n(" + (reloadCount - StageSpecialStat.adsCount) + "/" + (reloadCount - freeReloadCount) + ")";
            reloadButton.image.sprite = AddressableLoader.Load<Sprite>("Sprite/Button/Blue");
        }
        else
        {
            reloadButton.transform.GetChild(1).gameObject.SetActive(false);
            reloadButton.transform.GetChild(0).GetComponent<RectTransform>().anchoredPosition = new Vector2(0,0);
            reloadButton.transform.GetChild(0).GetComponent<TMP_Text>().text = "재설정\n(" + (freeReloadCount - StageSpecialStat.adsCount) + "/" + freeReloadCount + ")";
            reloadButton.image.sprite = AddressableLoader.Load<Sprite>("Sprite/Button/Green");
        }
        if (StageSpecialStat.adsCount >= reloadCount)
        {
            reloadButton.interactable = false;
        }
    }
    public void Init(StageRewardUI stageRewardUI, string message)
    {
        this.stageRewardUI = stageRewardUI;
        reloadButton = GetComponent<Button>();

        UpdateButton();

        reloadButton.onClick.RemoveAllListeners();
        reloadButton.onClick.AddListener(() =>
        {
            if (StageSpecialStat.adsCount < freeReloadCount)
            {
                ReloadReward();
            }
            else
            {
                AdjustManager.Instance.ShowAds(() =>
                {
                    ReloadReward();
                }, message);
            }
        });
    }
    private void ReloadReward()
    {
        stageRewardUI.Reload();
        StageSpecialStat.adsCount++;
        UpdateButton();
    }
    private void OnReloadButtonClick()
    {
        // Handle reload button click
    }

    private void OnRejectButtonClick()
    {
        // Handle reject button click
    }
}