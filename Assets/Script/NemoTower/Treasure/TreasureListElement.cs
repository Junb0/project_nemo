using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UniRx;
using Unity.VisualScripting;
using System.Numerics;

public class TreasureListElement : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI treasureNameText;
    [SerializeField] private Image treasureIconImage;
    [SerializeField] private TextMeshProUGUI treasureCountText;
    [SerializeField] private SlicedFilledImage treasureLevelGaugeImage;
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private GameObject upgradeAvailableIcon;
    [SerializeField] private Image backgroundImage;

    public Subject<TreasureDB.TreasureData> OnClick = new Subject<TreasureDB.TreasureData>();
    private TreasureDB.TreasureData currentTreasureData;
    public TreasureDB.TreasureData CurrentTreasureData => currentTreasureData;

    private System.IDisposable treasureUpdateDisposable;

    public void SetTreasureData(TreasureDB.TreasureData treasureData)
    {
        currentTreasureData = treasureData;
        TreasureInfoDatabase treasureInfo = DatabaseCenter.Get<TreasureInfoDatabase>();
        TreasureDB treasureDB = DatabaseCenter.Get<TreasureDB>();

        TreasureInfo info = treasureInfo.GetTreasureInfo(treasureData.id);

        treasureNameText.text = info.name;

        BigInteger nowPiece = treasureDB.GetPiece(treasureData.id);
        int needPiece = treasureInfo.GetLevelUpReq(treasureData.level);
        treasureCountText.text = $"{nowPiece} / {needPiece}";
        treasureLevelGaugeImage.fillAmount = (float)nowPiece / needPiece;

        upgradeAvailableIcon.SetActive(nowPiece >= needPiece);

        treasureIconImage.sprite = AddressableLoader.Load<Sprite>("Item/" + treasureData.id);

        levelText.text = $"Lv.{treasureData.level}";

        if(treasureUpdateDisposable != null)
        {
            treasureUpdateDisposable.Dispose();
        }

        treasureUpdateDisposable = treasureDB.OnTreasureUpdated
            .Where(id => id == treasureData.id)
            .Subscribe(_ => {
                SetTreasureData(treasureDB.GetTreasureData(treasureData.id));
            }).AddTo(this);
    }

    public void OnClickButton()
    {
        OnClick.OnNext(currentTreasureData);
    }

    public void SetHasTreasure(bool hasTreasure)
    {
        if(hasTreasure)
        {
            backgroundImage.color = Color.white;
            treasureIconImage.color = Color.white;
        }
        else
        {
            backgroundImage.color = Color.gray;
            treasureIconImage.color = Color.gray;
        }
    }
}
