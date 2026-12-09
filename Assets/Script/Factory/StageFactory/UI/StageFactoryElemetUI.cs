using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using DG.Tweening;
using UnityEngine.UI;
using UniRx;

public class StageFactoryElemetUI : MonoBehaviour
{
    [SerializeField] private ItemIconUI itemIconUI;
    [SerializeField] private ItemIconUI diviceIconUI;
    [SerializeField] private SlicedFilledImage progressImage;
    [SerializeField] private TextMeshProUGUI progressText;

    [SerializeField] private TextMeshProUGUI hourText;

    [SerializeField] private Image[] railsIconUI;
    [SerializeField] private Sprite[] railsIconSprites;
    [SerializeField] private Transform iconStartPos;
    [SerializeField] private Transform iconEndPos;

    [SerializeField] private int targetId;
    public int TargetId
    {
        get{ return targetId; }
    }
    private StageFactoryElement stageFactoryElement;

    public void SetData(StageFactoryElement stageFactoryElement)
    {
        this.stageFactoryElement = stageFactoryElement;
        itemIconUI.SetItem(this.stageFactoryElement.FactoryData.item_id, 0);
        diviceIconUI.SetItem(this.stageFactoryElement.FactoryData.item_id, 0);

        hourText.text = $"1시간 당 {stageFactoryElement.GetAmountPerHour()}개 획득";

        for(int i = 0; i < railsIconUI.Length; ++i)
        {
            // railsIconUI[i].SetItem(this.stageFactoryElement.FactoryData.item_id, 0);
            railsIconUI[i].sprite = railsIconSprites[Random.Range(0, railsIconSprites.Length)];
            railsIconUI[i].SetNativeSize();
        }
    }

    public void OnEnable()
    {
        for(int i = 0; i < railsIconUI.Length; ++i)
        {
            railsIconUI[i].transform.DOKill();
            railsIconUI[i].transform.localPosition = iconStartPos.localPosition;
            railsIconUI[i].transform.DOLocalMove(iconEndPos.localPosition, 3f).SetEase(Ease.Linear).SetDelay(i * 1f).SetLoops(-1, LoopType.Restart);
        }
    }

    public void Update()
    {
        int maxCount = stageFactoryElement.GetMaxCount();
        float nowCount = stageFactoryElement.GetRealItemCount();
        progressImage.fillAmount = nowCount / maxCount;
        progressText.text = $"{nowCount.ToString("F2")}/{maxCount}";
        
    }
}
