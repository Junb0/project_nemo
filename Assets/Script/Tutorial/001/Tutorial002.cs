using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using UnityEngine.UI;
using System.Linq;
using Zenject;

public class Tutorial002 : TutorialSequnceBase
{
    private System.IDisposable disposable;

    [SerializeField] private ShopCategory shopCategory;
    [SerializeField] private Canvas mainCanvas;
    [SerializeField] private Button shopButton;
    [SerializeField] private Button gachaButton;
    [SerializeField] private Button dogamButton;
    [SerializeField] private Button selectButton;
    [SerializeField] private Button homeButton;
    [SerializeField] private Button waveRewardButton;
    [SerializeField] private Button worldButton;
    [Inject] private PopupAgent popupAgent;
    [SerializeField] private MainProgressOpenPopup.MainProgressData getDiaData;
    [SerializeField] private ScrollRect shopScroll;
 
    [SerializeField] private bool isActiveTutorial = true;
    [SerializeField] private int id = 2;

    private TutorialBase currentTutorial;
    private string nickName = "폐하";

    public void Awake()
    {
    }

    public void Start()
    {
        // 스팀판: 이 튜토리얼이 안내하는 기능(가챠 · 장비 · 보물 · 마을 · 공장 · 정원 · 승계)은 숨겼다(F2PCut).
        if (F2PCut.Enabled) return;
        if(isActiveTutorial)
        {
            UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
            TutorialDB tutorialDB = DatabaseCenter.Get<TutorialDB>();

            UserNemoDB.NemoData naroData = userNemoDB.GetNemoData(1015);

            StageDB stageDB = DatabaseCenter.Get<StageDB>();

            var lastCleared = stageDB.GetLastClearStageData();

            if(lastCleared.world == 1 && lastCleared.stage == 1)
            {
                if(!tutorialDB.IsClearedTutorial(id) && naroData.level == 0)
                {
                    nickName = OfflinePlayer.NickName;
                    StartTutoirial(1);
                    base.StartTutorialMode();
                }
            }
        }
    }

    public TutorialBase GetTutorial(int id)
    {
        switch(id)
        {
            case 1:
                SaveDataManager.Instance.SetLock(true);
                return new MessageTutorial(0, 1).SetAnimationType(TutorialAnimationType.Win).SetMessage("멋진 전투였어요!", TutorialMessagePosition.Bottom);
            case 2:
                return new MessageTutorial(1, 2).SetMessage($"더욱 강력한 동료를 모집해 볼까요?", TutorialMessagePosition.Bottom);
            case 3:
                return new ButtonClickTutorial(2, 3, mainCanvas, shopButton);
            case 4:
                ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
                itemsDB.SetItem(12, 300);
                NemoGachaButton nemoGachaButton = gachaButton.GetComponent<NemoGachaButton>();
                int[] ids = new int[] { 1015 };
                nemoGachaButton.SetConstResult(ids);
                nemoGachaButton.SetWaitingSave(false);
                ButtonClickTutorial buttonClickTutorial = new ButtonClickTutorial(3, 4, mainCanvas, gachaButton);
                Observable.Timer(System.TimeSpan.FromSeconds(0.01f)).Subscribe(_ =>
                    {
                    shopScroll.verticalNormalizedPosition = 0.7f;
                    shopScroll.velocity = Vector2.zero;
                    });
                
                buttonClickTutorial.OnTutorialEnd.Take(1).Subscribe((_) =>
                {
                    nemoGachaButton.SetConstResult(null);
                    nemoGachaButton.SetWaitingSave(true);
                });
                return buttonClickTutorial;
            case 5:
                return new MessageTutorial(4, 5).SetMessage("획득한 네모들은 “네모 도감”에서 확인 할 수 있어요.", TutorialMessagePosition.Bottom);
            case 6:
                return new ButtonClickTutorial(5, 6, mainCanvas, dogamButton);
            case 7:
                return new ButtonClickTutorial(6, 7, mainCanvas, selectButton);
            case 8:
                MenuDeckFormation menuDeckFormation = FindObjectOfType<MenuDeckFormation>();
                List<NemoIconDetail> nemoIcons = menuDeckFormation.SelectedNemoDetails.ToList();
                Button targetButton = null;
                for(int i = 0; i < nemoIcons.Count; ++i)
                {
                    // if(nemoIcons[i].Id == 1015)
                    // {
                    //     nemoIcons[i].transform.SetAsFirstSibling();
                    // }

                    if(nemoIcons[i].Id == 1024)
                    {
                        // nemoIcons[i].transform.SetSiblingIndex(2);
                        targetButton = nemoIcons[i].GetComponent<Button>();
                        targetButton.image.rectTransform.sizeDelta = new Vector2(160, 160);
                    }
                }
                return new ButtonClickTutorial(7, 8, mainCanvas, targetButton);
            case 9:
                MenuDeckFormation mdf = FindObjectOfType<MenuDeckFormation>();
                List<NemoIconDetail> nis = mdf.UnitListScroll.NemoIcons.ToList();
                Button targetB = null;
                for(int i = 0; i < nis.Count; ++i)
                {
                    if(nis[i].Id == 1015)
                    {
                        nis[i].transform.SetAsFirstSibling();
                        targetB = nis[i].GetComponent<Button>();
                        targetB.image.rectTransform.sizeDelta = new Vector2(160, 160);
                    }
                }
                return new ButtonClickTutorial(8, 9, mainCanvas, targetB);
            case 10:
                return new MessageTutorial(9, 10).SetAnimationType(TutorialAnimationType.Win).SetMessage("좋아요 대장! 어서 다음 스테이지를 시작해보죠.", TutorialMessagePosition.Bottom);
            case 11:
                MenuDeckFormation menuDeckFormation1 = FindObjectOfType<MenuDeckFormation>();
                Button deckCloseButton = menuDeckFormation1.DeckCloseButton;
                if(deckCloseButton != null)
                {
                    return new ButtonClickTutorial(10, 11, mainCanvas, deckCloseButton);
                }
                else
                {
                    Debug.LogError("DeckCloseButton is null in MenuDeckFormation.");
                }
                break;

            case 12:
                return new ButtonClickTutorial(11, 12, mainCanvas, homeButton);

            case 13:
                return new ButtonClickTutorial(12, 13, mainCanvas, worldButton);
            case 14:
                return new MessageTutorial(13, 14).SetMessage("스테이지를 클리어 하거나, 특정 웨이브에 도달하면 보상을 획득할 수 있어요!", TutorialMessagePosition.Bottom);
            case 15:
                StageRewardPopup stageRewardPopup = FindObjectOfType<StageRewardPopup>();

                return new ButtonClickTutorial(14, 15, mainCanvas, stageRewardPopup.AllRewardClaimButton);
            case 16:
                return new MessageTutorial(15, 16).SetMessage("훈련 티켓을 획득하셨네요! 원하는 네모의 레벨을 높여줄 수 있는 유용한 아이템이에요!", TutorialMessagePosition.Bottom);
            case 17:
                SaveDataManager.Instance.SetLock(false);
                return new MessageTutorial(16, 17).SetMessage("스테이지가 어렵다고 느껴질 때 사용 해 보면 좋을 거에요.", TutorialMessagePosition.Bottom);
        }

        return null;
    }

    public void RegistStart(int id, TutorialBase tutorialBase)
    {
        switch(id)
        {
            case 4:
                MainProgressOpenPopup mainProgressOpenPopup = popupAgent.PushPopup("Popup/MainProgressOpenPopup", false).GetComponent<MainProgressOpenPopup>();
                mainProgressOpenPopup.Open(getDiaData);
                mainProgressOpenPopup.OnEndSubject.Take(1).Subscribe(_ =>
                {
                    shopScroll.verticalNormalizedPosition = 0.7f;
                    shopScroll.velocity = Vector2.zero;
                    tutorialBase.StartTutorial();
                });
                break;
            case 5:
            ShopDrawMenu shopDrawMenu = FindObjectOfType<ShopDrawMenu>();

                shopDrawMenu.gameObject
                    .ObserveEveryValueChanged(x => shopDrawMenu.gameObject.activeSelf)
                    .Where(x => !x)
                    .Take(1).Subscribe((_) =>
                    {
                        tutorialBase.StartTutorial();
                    });
                break;
            case 16:
                ItemRewardPopup itemRewardPopup = FindObjectOfType<ItemRewardPopup>();
                itemRewardPopup.ObserveEveryValueChanged(x => itemRewardPopup.gameObject.activeSelf)
                    .Where(x => !x)
                    .Take(1).Subscribe((_) =>
                    {
                        tutorialBase.StartTutorial();
                    });
                break;


            default:
                tutorialBase.StartTutorial();
                break;
        }
    }

    public void StartTutoirial(int index)
    {
        if(disposable != null)
        {
            disposable.Dispose();
        }

        TutorialBase tutorialBase = GetTutorial(index);
        if(tutorialBase == null)
        {
            TutorialDB tutorialDB = DatabaseCenter.Get<TutorialDB>();
            tutorialDB.SetClearedTutorial(id);
            base.EndTutorialMode();
            return;
        }
        
        RegistStart(index, tutorialBase);

        disposable = tutorialBase.OnTutorialEnd.Subscribe((_) =>
        {
            if(index == 9 || index == 8)
            {
                Observable.Timer(System.TimeSpan.FromSeconds(0.05f)).Subscribe(_ =>
                {
                    StartTutoirial(index + 1);
                });
            }
            else
               StartTutoirial(index + 1);
        });
    }
}
