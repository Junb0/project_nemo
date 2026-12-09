using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using Zenject;
using TMPro;
using UnityEngine.UI;
using DG.Tweening;

public class NemoExchangePopup : MonoBehaviour
{
    [SerializeField] private NemoSelectList nemoSelectList;
    [SerializeField] private NemoIcon targetNemoIcon;
    [Inject] private NemoPeiceChangeHandler nemoPeiceChangeHandler;
    [Inject] private PopupAgent popupAgent;
    [SerializeField] private NemoPieceText originPieceText;
    [SerializeField] private NemoPieceText nextPieceText;
    [SerializeField] private ItemIconUI rewardItemIcon;
    [SerializeField] private Button changeButton;
    [SerializeField] private GameObject arrow;
    private int targetNemoId;
    private int maxRewardCount;
    [SerializeField] private Slider slider;
    private int rewardCount;
    private int originPieceCount;
    
    public void Start()
    {
        nemoSelectList.OnClickSubject
            .Subscribe(nemoId => 
            {
                SetNemo(nemoId);
            })
            .AddTo(this);

        slider.onValueChanged.AddListener(OnSliderValueChanged);
    }

    public void OnEnable()
    {
        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        int[] hasIds = userNemoDB.GetHasNemoIds();
        hasIds = System.Array.FindAll(hasIds, id => userNemoDB.GetNemoGrade(id) >= 10);
        nemoSelectList.OpenPopup(hasIds, SetNemo);
        ResetState();
        changeButton.interactable = false;

        Observable.NextFrame()
            .Subscribe(_ => 
            {
                SetNemo(0);
            })
            .AddTo(this);
    }

    public void SetNemo(int nemoId)
    {
        targetNemoId = nemoId;
        targetNemoIcon.SetId(nemoId, false);
        maxRewardCount = nemoPeiceChangeHandler.GetMaxRewardCount(nemoId);
        originPieceText.SetNemo(targetNemoId);
        originPieceText.SetPieceCount(0);
        nextPieceText.SetNemo(targetNemoId);
        nextPieceText.SetPieceCount(0);

        slider.maxValue = maxRewardCount;

        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        originPieceCount = userNemoDB.GetNemoData(nemoId).piece;

        slider.value = 0;

        RestoreRewardUI();

        if(nemoId > 0)
        {
            AppearTween();
        }
    }

    public void AppearTween()
    {
        targetNemoIcon.gameObject.SetActive(true);
        arrow.SetActive(true);
        rewardItemIcon.gameObject.SetActive(true);

        originPieceText.gameObject.SetActive(true);
        nextPieceText.gameObject.SetActive(true);

        targetNemoIcon.transform.localScale = Vector3.zero;
        targetNemoIcon.transform.DOScale(Vector3.one * 0.8f, 0.2f).SetEase(Ease.OutBack);
        arrow.transform.localScale = Vector3.zero;
        arrow.transform.DOScale(Vector3.one, 0.2f).SetEase(Ease.OutBack);
        rewardItemIcon.transform.localScale = Vector3.zero;
        rewardItemIcon.transform.DOScale(Vector3.one, 0.2f).SetEase(Ease.OutBack);
        originPieceText.transform.localScale = Vector3.zero;
        originPieceText.transform.DOScale(Vector3.one, 0.2f).SetEase(Ease.OutBack);
        nextPieceText.transform.localScale = Vector3.zero;
        nextPieceText.transform.DOScale(Vector3.one, 0.2f).SetEase(Ease.OutBack);
    }

    public void OnSliderValueChanged(float value)
    {
        rewardCount = Mathf.RoundToInt(value);
        if (rewardCount > maxRewardCount)
        {
            rewardCount = maxRewardCount;
        }

        RestoreRewardUI();
    }

    public void AddRewardCount()
    {
        slider.value += 1;
    }

    public void SubtractRewardCount()
    {
        slider.value -= 1;
    }

    public void ResetState()
    {
        targetNemoId = 0;
        targetNemoIcon.gameObject.SetActive(false);
        maxRewardCount = 0;
        rewardCount = 0;
        originPieceCount = 0;

        slider.value = 0;
        slider.maxValue = 0;

        originPieceText.gameObject.SetActive(false);
        nextPieceText.gameObject.SetActive(false);
        rewardItemIcon.gameObject.SetActive(false);
        
        changeButton.interactable = false;
        arrow.SetActive(false);
    }

    public void RestoreRewardUI()
    {
        if(nemoPeiceChangeHandler == null)
        {
            changeButton.interactable = false;
            return;
        }
        originPieceText.SetPieceCount(originPieceCount);
        nextPieceText.SetPieceCount(originPieceCount - rewardCount * nemoPeiceChangeHandler.GetReqPeice(targetNemoId));
        rewardItemIcon.SetItem(new ItemArgs(27, rewardCount));
        
        changeButton.interactable = rewardCount > 0 && originPieceCount >= rewardCount * nemoPeiceChangeHandler.GetReqPeice(targetNemoId);
    }

    public void OnClickChange()
    {
        ItemArgs itemArgs = nemoPeiceChangeHandler.ChangePeice(targetNemoId, rewardCount * nemoPeiceChangeHandler.GetReqPeice(targetNemoId));
        // popupAgent.ClosePopup();
        
        ItemRewardPopup itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
        itemRewardPopup.SetReward(new List<ItemArgs> { itemArgs });
        
        // SetNemo(0);
        ResetState();
    }
}
