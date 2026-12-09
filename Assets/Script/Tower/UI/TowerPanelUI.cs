using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UniRx;
using UnityEngine;
using Zenject;
using UnityEngine.UI;

public class TowerPanelUI : MonoBehaviour
{

    [Inject] private SceneLoadingSystem sceneLoadingSystem;
    [Inject] private PopupAgent popupAgent;
    [SerializeField] private TMP_Text towerName;
    [SerializeField] private ItemIconUI[] rewardIcon;

    [SerializeField] private Sprite clearedSprite;
    [SerializeField] private Sprite unclearedSprite;
    [SerializeField] private Sprite currentSprite;
    [SerializeField] private Image backgroundImage;
    [SerializeField] private NemoIcon nemoIcon;
    [SerializeField] private Button button;
    [SerializeField] private TMP_Text buttonText;
    [SerializeField] private Sprite lockButtonSprite;
    [SerializeField] private Sprite unlockButtonSprite;
    [SerializeField] private Sprite clearButtonSprite;
    public void Init(string id)
    {
        TowerInfoDataBase towerDB = DatabaseCenter.Get<TowerInfoDataBase>();
        var towerData = towerDB.GetTowerData(id);
        int floor = int.Parse(id);
        towerName.text = id.ToString() + "층";
        TowerDB towerProgressDB = DatabaseCenter.Get<TowerDB>();
        int lastClearFloor = towerProgressDB.GetTowerLastClearFloor() + 1;

        nemoIcon.SetId(towerData.bossID);
        if (floor < lastClearFloor)
        {
            backgroundImage.sprite = clearedSprite;
        }
        else if (floor == lastClearFloor)
        {
            backgroundImage.sprite = currentSprite;
        }
        else
        {
            backgroundImage.sprite = unclearedSprite;
        }
        for (int i = 0; i < rewardIcon.Length; i++)
        {
            if (i < towerData.rewardItem.Count)
            {
                rewardIcon[i].SetItem(towerData.rewardItem[i]);
                rewardIcon[i].gameObject.SetActive(true);
            }
            else
            {
                rewardIcon[i].gameObject.SetActive(false);
            }
        }


        button.interactable = true;
        if (floor < lastClearFloor)
        {
            button.image.sprite = clearButtonSprite;
            buttonText.text = "클리어";
        }
        else if (floor == lastClearFloor)
        {
            button.image.sprite = unlockButtonSprite;
            buttonText.text = "도전";
        }
        else
        {
            button.image.sprite = lockButtonSprite;
            buttonText.text = "잠김";
            button.interactable = false;
        }
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(OnClickPanel);
    }
    public void OnClickPanel()
    {
        popupAgent.PushPopup("Popup/TowerInfo").GetComponent<DisplayTowerInformation>().Initialize(int.Parse(towerName.text.Replace("층", "")), towerName.text.Replace("층", "")+"Tower");

    }
}