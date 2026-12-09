using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using BigNumber;
using System.Numerics;
using UniRx;

public class NemoLevelSuccessionSlot : MonoBehaviour
{
    [SerializeField] private Button selectButton;
    [SerializeField] private NemoIcon nemoIcon;
    [Header("LEVEL GROUP")]
    [SerializeField] private GameObject levelGroup;
    [SerializeField] private TextMeshProUGUI originalLevelText;
    [SerializeField] private TextMeshProUGUI currentLevelText;
    [Header("Slot")]
    [SerializeField] private GameObject lockImage;
    [SerializeField] private TextMeshProUGUI slotLeftTimeText;

    [SerializeField] private Button unblockButton;
    [SerializeField] private Image unlockGraphic;
    [SerializeField] private Sprite uasableUnlockSprite;
    [SerializeField] private Sprite unusableUnlockSprite;
    [SerializeField] private GameObject unlockButtonGraphic;
    [SerializeField] private TextMeshProUGUI unblockButtonText;

    [Header("Reset Time")]
    [SerializeField] private Button resetTimeText;
    [SerializeField] private TextMeshProUGUI resetCostText;
    [SerializeField] private Button resetTimeButton;
    private PopupAgent popupAgent;
    private NemoLevelSuccessionDB.SuccessionSlot slotData;

    public void Start()
    {
        NemoLevelSuccessionDB nemoLevelSuccessionDB = DatabaseCenter.Get<NemoLevelSuccessionDB>(); 
        nemoLevelSuccessionDB.OnSlotUpdated
            .Subscribe(_ => RestoreUI())
            .AddTo(this);
    }
    public void SetSlot(NemoLevelSuccessionDB.SuccessionSlot slot, PopupAgent popupAgent)
    {
        this.slotData = slot;
        this.popupAgent = popupAgent;

        RestoreUI();
    }

    public void RestoreUI()
    {
        NemoLevelSuccessionDB nemoLevelSuccessionDB = DatabaseCenter.Get<NemoLevelSuccessionDB>();

        nemoIcon.SetId(slotData.targetNemo);
        nemoIcon.gameObject.SetActive(slotData.targetNemo != 0);
        levelGroup.SetActive(slotData.targetNemo != 0);
        
        lockImage.SetActive(!slotData.isUnlocked);
        selectButton.interactable = slotData.isUnlocked;
        unblockButton.gameObject.SetActive(!slotData.isUnlocked);
        if(!slotData.isUnlocked)
        {
            if (HasCost())
            {
                unlockGraphic.sprite = uasableUnlockSprite;
            }
            else
            {
                unlockGraphic.sprite = unusableUnlockSprite;
            }

            unlockButtonGraphic.gameObject.SetActive(nemoLevelSuccessionDB.IsCanActiveUnlockButton(slotData));
            unblockButtonText.text = BigIntegerManager.GetUnit(nemoLevelSuccessionDB.GetUnlockCost(nemoLevelSuccessionDB.GetIndex(slotData)).value);
        }

        if(slotData.targetNemo != 0)
        {
            UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
            int originalLevel = userNemoDB.GetNemoData(slotData.targetNemo).level;
            int nowLevel = userNemoDB.GetLevel(slotData.targetNemo);

            originalLevelText.text = "LV." + originalLevel.ToString();
            currentLevelText.text = "LV." + nowLevel.ToString();
        }
    }

    public bool HasCost()
    {
        NemoLevelSuccessionDB nemoLevelSuccessionDB = DatabaseCenter.Get<NemoLevelSuccessionDB>();
        BigInteger cost = nemoLevelSuccessionDB.GetUnlockCost(nemoLevelSuccessionDB.GetIndex(slotData)).value;
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        BigInteger nowDia = itemsDB.GetItem(12).value;
        if (nowDia >= cost)
        {
            return true;
        }
        return false;
    }

    public void Update()
    {
        System.TimeSpan leftTime = slotData.GetOpenTime() - BackEndManager.Instance.GetCurrentServerTime();
        if (leftTime.TotalSeconds <= 0)
        {
            slotLeftTimeText.text = "00:00:00";
            slotLeftTimeText.gameObject.SetActive(false);
            resetTimeText.gameObject.SetActive(false);
            return;
        }

        slotLeftTimeText.gameObject.SetActive(true);
        resetTimeText.gameObject.SetActive(true);
        slotLeftTimeText.text = string.Format("{0:D2}:{1:D2}:{2:D2}", (int)leftTime.TotalHours, leftTime.Minutes, leftTime.Seconds);

        SetResetTimeButton();
    }

    public void SetResetTimeButton()
    {
        NemoLevelSuccessionDB nemoLevelSuccessionDB = DatabaseCenter.Get<NemoLevelSuccessionDB>();
        ItemArgs resetCost = nemoLevelSuccessionDB.GetResetTimeCost(slotData);
        resetCostText.text = BigIntegerManager.GetUnit(resetCost.value);
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        BigInteger nowDia = itemsDB.GetItem(12).value;

        if (nowDia >= resetCost.value)
        {
            resetTimeButton.interactable = true;
        }
        else
        {
            resetTimeButton.interactable = false;
        }
    
    }

    public void OnSelect()
    {
        if(!slotData.IsCanRegistSlot())
        {
            return;
        }
        if(slotData.targetNemo == 0)
        {
            NemoSelectList nemoSelectList = popupAgent.PushPopup("Popup/NemoSelect").GetComponent<NemoSelectList>();
            NemoLevelSuccessionDB nemoLevelSuccessionDB = DatabaseCenter.Get<NemoLevelSuccessionDB>();

            nemoSelectList.OpenPopup(nemoLevelSuccessionDB.GetSelectableNemos(), selectedNemoId =>
            {
                if (selectedNemoId == 0) return; // 선택된 네모가 없을 경우
                
                var successionDB = DatabaseCenter.Get<NemoLevelSuccessionDB>();
                
                if (slotData.isUnlocked)
                {
                    slotData.targetNemo = selectedNemoId;
                    nemoIcon.SetId(selectedNemoId);
                    nemoIcon.gameObject.SetActive(true);

                    SaveDataManager.Instance.Save();
                }
                RestoreUI();
            });
        }
        else
        {
            popupAgent.ShowYesOrNo("선택된 네모를 해제하시겠습니까?\n재등록에는 24시간이 필요합니다.", () =>
            {
                var successionDB = DatabaseCenter.Get<NemoLevelSuccessionDB>();
                successionDB.ReleaseNemoSlot(slotData);
                RestoreUI();
            }, null);
        }
    }

    public void OnUnlock()
    {
        NemoLevelSuccessionDB nemoLevelSuccessionDB = DatabaseCenter.Get<NemoLevelSuccessionDB>();
        if(!nemoLevelSuccessionDB.IsCanActiveUnlockButton(slotData))
        {
            popupAgent.ShowYesOrNo("이전 슬롯을 해제해야 합니다.", null, null).SetNoButtonActive(false);

            return;
        }

        if(!HasCost())
        {
            return;
        }

        popupAgent.ShowYesOrNo("해제하시겠습니까?", () =>
        {
            var successionDB = DatabaseCenter.Get<NemoLevelSuccessionDB>();
            successionDB.UnlockSlot(slotData);
            RestoreUI();
        }, null);
    }

    public void OnResetTime()
    {
        popupAgent.ShowYesOrNo("대기시간을 초기화하시겠습니까?", () =>
        {
            NemoLevelSuccessionDB nemoLevelSuccessionDB = DatabaseCenter.Get<NemoLevelSuccessionDB>();
            ItemArgs usedCost = nemoLevelSuccessionDB.GetResetTimeCost(slotData);
            ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
            BigInteger nowDia = itemsDB.GetItem(12).value;
            if (nowDia < usedCost.value)
            {
                popupAgent.ShowYesOrNo("다이아가 부족합니다.", null, null).SetNoButtonActive(false);
                return;
            }

            itemsDB.AddItem(usedCost.id, -usedCost.value);
            
            var successionDB = DatabaseCenter.Get<NemoLevelSuccessionDB>();
            successionDB.ResetTime(slotData);
            RestoreUI();
        }, null);
    }
}
