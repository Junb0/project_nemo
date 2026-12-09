using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using Zenject;
using UniRx;
using System.Linq;
using UnityEngine.UI;
using TMPro;

public class BingoEventPopup : MonoBehaviour
{
    [SerializeField] private BingoEventPopupElement[] popupElements;
    [SerializeField] private BingoEventPopupElement[] rowRewardElements;
    [SerializeField] private Button nextButton;

    [SerializeField] private BingoEventNowPatternUI nowPatternUI;

    [SerializeField] private TextMeshProUGUI ticketCountText;

    [Header("Now Pattern UI")]
    [SerializeField] private ItemIconUI nowWaveReward;
    [SerializeField] private SlicedFilledImage nowPatternGauge;
    [SerializeField] private TextMeshProUGUI nowPatternCountText;

    [Inject] private PopupAgent popupAgent;

    [SerializeField] private TextMeshProUGUI waveText;

    private BingoEventSystem bingoEventSystem;

    private CompositeDisposable clickDisposable = new CompositeDisposable();

    private bool isPlayingSound = false;

    public void Start()
    {
        popupElements.Select(x => x.OnClickElement).Merge().Subscribe(x =>
        {
            Debug.Log("Bingo Click Element : " + x.id);
            List<ItemArgs> rewards = bingoEventSystem.OnClickIndex(x.id);
        }).AddTo(this);

    }

    public void Init(BingoEventSystem bingoEventSystem)
    {
        this.bingoEventSystem = bingoEventSystem;
        SetData(bingoEventSystem);

        clickDisposable.Clear();

        clickDisposable.Add(bingoEventSystem.OnUnlockIndex.Subscribe(x =>
        {
            if(x < 0 || x >= popupElements.Length)
            {
                return;
            }
            popupElements[x].SetLock(false);
            SetWaveUI();
        }).AddTo(this));

        clickDisposable.Add(bingoEventSystem.OnTryUnlockIndex.Subscribe(x =>
        {
            if(x < 0 || x >= popupElements.Length)
            {
                return;
            }
            popupElements[x].UnlockEffect();
            PlayOpenSound();
        }).AddTo(this));

        clickDisposable.Add(bingoEventSystem.OnUnlockIndex.Subscribe(x =>
        {
            CheckButton();
        }).AddTo(this));

        clickDisposable.Add(bingoEventSystem.OnUnlockRowReward.Subscribe(x =>
        {
            if(x < 0 || x >= rowRewardElements.Length)
            {
                return;
            }
            RestoreRow();
            rowRewardElements[x].UnlockEffect();
        }).AddTo(this));

        nowPatternUI.Init(bingoEventSystem);

        SetTicketText();
        CheckButton();
        RestoreRow();

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        clickDisposable.Add(itemsDB.OnChangedItemValue.Subscribe(x =>
        {
            if(x != 115)
            {
                return;
            }
            SetTicketText();
        }).AddTo(this));
    }

    public void PlayOpenSound()
    {
        if(isPlayingSound)
        {
            return;
        }
        isPlayingSound = true;
        EventBroadcaster.Broadcast(new PlaySFX(101, Vector3.zero));
        Observable.Timer(System.TimeSpan.FromSeconds(0.5f)).Subscribe(_ =>
        {
            isPlayingSound = false;
        }).AddTo(this);
    }

    public void SetTicketText()
    {
        if(bingoEventSystem == null)
        {
            return;
        }
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        var item = itemsDB.GetItem(115);
        ticketCountText.text = string.Format("{0}/{1}", item.value, 1);
    }

    public void SetData(BingoEventSystem bingoEventSystem)
    {
        if(bingoEventSystem == null)
        {
            return;
        }

        for(int i = 0; i < popupElements.Length; i++)
        {
            BingoEventSystem.BingoBoardInfo boardInfo = bingoEventSystem.GetBingoBoardInfo(i);
            popupElements[i].SetData(boardInfo);
            popupElements[i].SetLock(bingoEventSystem.IsLock(i));
        }

        for(int i = 0; i < rowRewardElements.Length; i++)
        {
            BingoEventSystem.BingoBoardInfo boardInfo = bingoEventSystem.GetBingoRowRewardInfo(i);
            rowRewardElements[i].SetData(boardInfo);
            rowRewardElements[i].SetLock(bingoEventSystem.IsRewardedRow(i));
        }

        SetWaveUI();
    }

    public void RestoreRow()
    {
        if(bingoEventSystem == null)
        {
            return;
        }

        for(int i = 0; i < rowRewardElements.Length; i++)
        {
            rowRewardElements[i].SetLock(bingoEventSystem.IsRewardedRow(i));
        }
    }

    public void CheckButton()
    {
        nextButton.interactable = bingoEventSystem.IsAllClear() && !bingoEventSystem.IsEventEnd();
    }

    public void OnNextWave()
    {
        if(bingoEventSystem == null)
        {
            return;
        }
        if(!bingoEventSystem.IsAllClear())
        {
            return;
        }
        var waveInfo = bingoEventSystem.GetWaveInfo(bingoEventSystem.NowWave());

        bingoEventSystem.OnNextWave();
        SetData(bingoEventSystem);
        CheckButton();
        SetWaveUI();
    
        List<ItemArgs> itemArgs = new List<ItemArgs>();
        ItemArgs waveReward = new ItemArgs(waveInfo.rewardId, waveInfo.rewardValue);
        itemArgs.Add(waveReward);
        ItemRewardPopup itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
        itemRewardPopup.SetReward(itemArgs);

    }

    public void SetWaveUI()
    {
        if(bingoEventSystem == null)
        {
            return;
        }
        var waveInfo = bingoEventSystem.GetWaveInfo(bingoEventSystem.NowWave());

        nowWaveReward.SetItem(waveInfo.rewardId, waveInfo.rewardValue);
        nowPatternGauge.fillAmount = bingoEventSystem.GetBingoProgress();
        nowPatternCountText.text = string.Format("라운드 완료 보상 {0}%", (int)(bingoEventSystem.GetBingoProgress() * 100));
        waveText.text = string.Format("라운드 {0}/{1}", bingoEventSystem.NowWave() + 1, bingoEventSystem.GetMaxWave());
    }
    public void OnOpenQuest()
    {
        GameObject popup = popupAgent.PushPopup("Popup/BingoQuest");
        SMEventQuestPopup questPopup = popup.GetComponent<SMEventQuestPopup>();
        questPopup.SetQuestSystem(bingoEventSystem.SMEventQuestSystem, 5);
    }

    public void OnTryBuyTicket()
    {
        popupAgent.ShowYesOrNo("300 다이아를 소모하여 빙고 티켓을 구매하시겠습니까?", () =>
        {
            if(bingoEventSystem.OnBuyTicket())
            {
                SetTicketText();
            }
            else
            {
                popupAgent.ShowMessage("다이아가 부족합니다.");
            }
        }, null);
    }
}
