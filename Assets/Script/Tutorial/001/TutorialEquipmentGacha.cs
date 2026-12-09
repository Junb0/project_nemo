using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using UnityEngine.UI;
using System.Linq;
using Zenject;

public class TutorialEquipmentGacha : TutorialSequnceBase
{
    private System.IDisposable disposable;

    [SerializeField] private ShopCategory shopCategory;
    [SerializeField] private Canvas mainCanvas;
    [SerializeField] private Button shopButton;
    [SerializeField] private Button gachaButton;
    [SerializeField] private Button dogamButton;
    [SerializeField] private DisplayUnitList displayUnitList;
    [SerializeField] private ScrollRect shopScroll;
    
    private NemoInfoUI nemoInfoUI;
    private EquipmentSelectPopup equipmentSelectList;
    [Inject] private PopupAgent popupAgent;
    [SerializeField] private MainProgressOpenPopup.MainProgressData getDiaData;
 

 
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
            TutorialDB tutorialDB = DatabaseCenter.Get<TutorialDB>();

            StageDB stageDB = DatabaseCenter.Get<StageDB>();

            var lastCleared = stageDB.GetLastClearStageData();

            if(lastCleared.world == 1 && lastCleared.stage == 2)
            {
                if(!tutorialDB.IsClearedTutorial(id))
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
                return new MessageTutorial(0, 1).SetMessage("네모들이 착용할 수 있는 장비가 있다고 해요.\n바로 얻으러 갈까요?", TutorialMessagePosition.Bottom);
            case 2:
                return new ButtonClickTutorial(1, 2, mainCanvas, shopButton);
            case 3:
                TutorialDB tutorialDB = DatabaseCenter.Get<TutorialDB>();
                tutorialDB.SetClearedTutorial(this.id);
                ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
                itemsDB.AddItem(12, 300);
                EquipmentGachaButton nemoGachaButton = gachaButton.GetComponent<EquipmentGachaButton>();
                int[] ids = new int[] { 5003 };
                nemoGachaButton.SetConstResult(ids);
                nemoGachaButton.SetWaitingSave(false);
                ButtonClickTutorial buttonClickTutorial = new ButtonClickTutorial(2, 3, mainCanvas, gachaButton);

                shopScroll.verticalNormalizedPosition = 0.35f;
                shopScroll.velocity = Vector2.zero;
                
                buttonClickTutorial.OnTutorialEnd.Take(1).Subscribe((_) =>
                {
                    nemoGachaButton.SetConstResult(null);
                    nemoGachaButton.SetWaitingSave(true);
                });
                return buttonClickTutorial;

            case 4:
                return new MessageTutorial(3, 4).SetMessage("희귀 장비를 획득했네요! 바로 네모에게 장착해봐요.", TutorialMessagePosition.Bottom);
            case 5:
                return new ButtonClickTutorial(4, 5, mainCanvas, dogamButton);
            case 6:
                DisplayUnitElement nemo = null;
                for(int i = 0; i < displayUnitList.SpawnedDisplayUnitElements.Count; ++i)
                {
                    Debug.Log(displayUnitList.SpawnedDisplayUnitElements[i].ID);
                    if(displayUnitList.SpawnedDisplayUnitElements[i].ID == 1015)
                    {
                        nemo = displayUnitList.SpawnedDisplayUnitElements[i];
                        break;
                    }
                }
            
                Button nemoButton = nemo.GetComponent<Button>();
                return new ButtonClickTutorial(5, 6, mainCanvas, nemoButton);
            case 7:
                nemoInfoUI = FindObjectOfType<NemoInfoUI>();
                var target = nemoInfoUI.EquipmentShortRowList.EquipmentShortRows[0];
                Button equipIcon = target.GetComponent<Button>();
                return new ButtonClickTutorial(6, 7, mainCanvas, equipIcon);
            case 8:
                equipmentSelectList = FindObjectOfType<EquipmentSelectPopup>();
                var target2 = equipmentSelectList.SpawnedEquipmentIcons[0];
                Button equipIcon2 = target2.GetComponent<Button>();
                return new ButtonClickTutorial(7, 8, mainCanvas, equipIcon2);
            case 9:
                return new MessageTutorial(8, 9).SetMessage("각 네모는 최대 두 개의 장비를 장착 할 수 있어요.", TutorialMessagePosition.Bottom);
            case 10:
                SaveDataManager.Instance.SetLock(false);
                return new MessageTutorial(9, 10).SetMessage("앞으로 여정을 위해 강력한 장비들을 모아두는게 좋을 것 같네요.", TutorialMessagePosition.Bottom);
        }

        return null;
    }

    public void RegistStart(int id, TutorialBase tutorialBase)
    {
        switch(id)
        {
            case 3:
                MainProgressOpenPopup mainProgressOpenPopup = popupAgent.PushPopup("Popup/MainProgressOpenPopup", false).GetComponent<MainProgressOpenPopup>();
                mainProgressOpenPopup.Open(getDiaData);
                mainProgressOpenPopup.OnEndSubject.Take(1).Subscribe(_ =>
                {
                    shopScroll.verticalNormalizedPosition = 0.35f;
                    shopScroll.velocity = Vector2.zero;
                    tutorialBase.StartTutorial();
                });
                // Observable.NextFrame().Subscribe(_ =>
                // {
                //     shopCategory.Change(1);
                // });
                break;
            case 4:
            ShopDrawMenu shopDrawMenu = FindObjectOfType<ShopDrawMenu>();

                shopDrawMenu.gameObject
                    .ObserveEveryValueChanged(x => shopDrawMenu.gameObject.activeSelf)
                    .Where(x => !x)
                    .Take(1).Subscribe((_) =>
                    {
                        tutorialBase.StartTutorial();
                    });
                break;
            case 8:
                Observable.EveryUpdate().Where(_ => equipmentSelectList != null).Take(1).Subscribe(_ =>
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
            // if(index + 1 == 6 || index + 1 == 7 || )
            // {
                Observable.Timer(System.TimeSpan.FromSeconds(0.05f)).Subscribe(_ =>
                {
                    StartTutoirial(index + 1);
                });
            // }
            // else
            //    StartTutoirial(index + 1);
        });
    }
}
