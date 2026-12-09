using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Zenject;
using UniRx;
using TMPro;
public class NemoLandCoinShopLockSystem : MonoBehaviour
{
    [SerializeField] private Button normalButton;
    [SerializeField] private Button hardButton;
    [SerializeField] private Button hellButton;

    [SerializeField] private SMEventCoinShopPopup coinShopPopup;

    [SerializeField] private int normalStage = 0;
    [SerializeField] private int hardStage = 10;
    [SerializeField] private int hellStage = 20;

    [SerializeField] private bool isHardLock = true;
    [SerializeField] private bool isHellLock = true;

    [SerializeField] private string hardLockMessage = "추후 오픈됩니다.";
    [SerializeField] private string hellLockMessage = "추후 오픈됩니다.";

    [SerializeField] private GameObject lockObj;
    [SerializeField] private TextMeshProUGUI lockText;

    [Inject] private AnotherWorldEventSystem anotherWorldEventSystem;
    [Inject] private ToastMessage toastMessage;

    private AnotherWorldStageSystem stageSystem;
    private void Start()
    {
        stageSystem = anotherWorldEventSystem.StageSystem;

        normalButton.onClick.AddListener(() => coinShopPopup.SetUI(0));
        hardButton.onClick.AddListener(() => coinShopPopup.SetUI(1));
        hellButton.onClick.AddListener(() => coinShopPopup.SetUI(2));

        RestorePageState(coinShopPopup.CurrentPage);
        coinShopPopup.OnChangePage.Subscribe(page =>
        {
            RestorePageState(page);
        }).AddTo(this);
    }

    public void RestorePageState(int page)
    {
        normalButton.interactable = page != 0;
        hardButton.interactable = page != 1;
        hellButton.interactable = page != 2;

        if (page == 0)
        {
            lockObj.SetActive(false);
        }
        else if (page == 1)
        {
            bool isLocked = IsLocked(hardStage);
            lockObj.SetActive(isLocked);

            if(isLocked && isHardLock)
            {
                lockText.text = hardLockMessage;
                toastMessage.DoMessage(hardLockMessage);
                return;
            }

            lockText.text = "어나더 월드 " + hardStage + " 스테이지 클리어 시 오픈됩니다.";
            if(isLocked)
                toastMessage.DoMessage("어나더 월드 " + hardStage + " 스테이지 클리어 시 오픈됩니다.");
        }
        else if (page == 2)
        {
            bool isLocked = IsLocked(hellStage);
            lockObj.SetActive(isLocked);
            if(isLocked && isHellLock)
            {
                lockText.text = hellLockMessage;
                toastMessage.DoMessage(hellLockMessage);
                return;
            }
            lockText.text = "어나더 월드 " + hellStage + " 스테이지 클리어 시 오픈됩니다.";
            if(isLocked)
                toastMessage.DoMessage("어나더 월드 " + hellStage + " 스테이지 클리어 시 오픈됩니다.");
        }
    }

    public bool IsLocked(int openStage)
    {
        return stageSystem.GetLastClearStage() < openStage || 
               (openStage == hardStage && isHardLock) || 
               (openStage == hellStage && isHellLock);
    }
}
