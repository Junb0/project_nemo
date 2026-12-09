using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Coffee.UIExtensions;
using Zenject;

public class TreasureInfoPopup : MonoBehaviour
{
    [SerializeField] private TreasureListElement treasureListElement;
    [SerializeField] private TextMeshProUGUI treasureDescriptionText;
    [SerializeField] private Button levelUpButton;
    public Button LevelUpButton => levelUpButton;

    [SerializeField] private TreasureStatRow nowStatusText;
    [SerializeField] private TreasureStatRow nextStatusText;

    [SerializeField] private UIParticle levelUpEffect;

    [Inject] private PopupAgent popupAgent;
    [SerializeField] private TreasureStatInfoPopup TreasureStatInfoPopupPrefab;

    [SerializeField] private GameObject[] maxLevelActiveObjects;
    [SerializeField] private GameObject[] maxLevelDisableObjects;

    private TreasureDB.TreasureData currentTreasureData;
    
    public void SetTreasureData(TreasureDB.TreasureData treasureData)
    {
        currentTreasureData = treasureData;
        TreasureDB treasureDB = DatabaseCenter.Get<TreasureDB>();
        TreasureInfoDatabase treasureInfo = DatabaseCenter.Get<TreasureInfoDatabase>();
        treasureListElement.SetTreasureData(treasureData);

        levelUpButton.interactable = treasureDB.CanLevelUp(treasureData.id);

        OutGameValueInfoDatabase outGameValueInfoDatabase = DatabaseCenter.Get<OutGameValueInfoDatabase>();
        TreasureInfo info = treasureInfo.GetTreasureInfo(treasureData.id);
        int nowLevel = treasureDB.GetLevel(treasureData.id);

        if(treasureData.level == 0)
        {
            nowStatusText.SetRow(0, "미적용");
        }
        else
        {
            nowStatusText.SetRow(nowLevel, outGameValueInfoDatabase.GetOutGameValueText(info.key_world, treasureDB.GetValue(treasureData.id)));
        }
        if(treasureData.level == TreasureInfoDatabase.MAX_LEVEL)
        {
            nextStatusText.SetRow(nowLevel + 1, "추후 업데이트 예정");
        }
        else
        {
            nextStatusText.SetRow(nowLevel + 1, outGameValueInfoDatabase.GetOutGameValueText(info.key_world, treasureDB.GetValue(treasureData.id, nowLevel + 1)));
        }
        treasureDescriptionText.text = info.desc;

        bool isMaxLevel = treasureData.level >= TreasureInfoDatabase.MAX_LEVEL;

        foreach (GameObject obj in maxLevelActiveObjects)
        {
            obj.SetActive(isMaxLevel);
        }

        foreach (GameObject obj in maxLevelDisableObjects)
        {
            obj.SetActive(!isMaxLevel);
        }
    }

    public void OnClickStatInfo()
    {
        TreasureStatInfoPopup popup = popupAgent.PushPopupPrefab(TreasureStatInfoPopupPrefab.gameObject).GetComponent<TreasureStatInfoPopup>();
        popup.SetTreasure(currentTreasureData.id);
    }

    public void OnLevelUp()
    {
        TreasureDB treasureDB = DatabaseCenter.Get<TreasureDB>();
        treasureDB.LevelUp(currentTreasureData.id);

        SetTreasureData(currentTreasureData);

        levelUpEffect.Play();
    }
}
