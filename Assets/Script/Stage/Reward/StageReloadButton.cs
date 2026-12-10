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
        if (SteamMode.Enabled)
        {
            // 스팀판은 광고로 더 하는 재설정이 없다: 설계 "판당 2번 기본, 마법 속성으로 늘어남". 원정 등급 6부터 하나 적다.
            freeReloadCount -= SteamMission.RerollPenalty;
            reloadCount = freeReloadCount;
        }
        if (StageSpecialStat.adsCount >= freeReloadCount && !SteamMode.Enabled)
        {
            reloadButton.transform.GetChild(1).gameObject.SetActive(true);
            reloadButton.transform.GetChild(0).GetComponent<RectTransform>().anchoredPosition = new Vector2(23.1f,0);
            reloadButton.transform.GetChild(0).GetComponent<TMP_Text>().text = SteamText.T("stage.StageReloadButton.1") + (reloadCount - StageSpecialStat.adsCount) + "/" + (reloadCount - freeReloadCount) + ")";
            reloadButton.image.sprite = AddressableLoader.Load<Sprite>("Sprite/Button/Blue");
        }
        else
        {
            reloadButton.transform.GetChild(1).gameObject.SetActive(false);
            reloadButton.transform.GetChild(0).GetComponent<RectTransform>().anchoredPosition = new Vector2(0,0);
            reloadButton.transform.GetChild(0).GetComponent<TMP_Text>().text = SteamText.T("stage.StageReloadButton.1") + (freeReloadCount - StageSpecialStat.adsCount) + "/" + freeReloadCount + ")";
            reloadButton.image.sprite = AddressableLoader.Load<Sprite>("Sprite/Button/Green");
        }
        if (StageSpecialStat.adsCount >= reloadCount)
        {
            reloadButton.interactable = false;
        }
        else if (SteamMode.Enabled) reloadButton.interactable = true; // 마법 속성으로 다시 생겼을 때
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