using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using UnityEngine.UI;

public class Tutorial003_Equip : TutorialSequnceBase
{
    private System.IDisposable disposable;

    [SerializeField] private Canvas mainCanvas;
    [SerializeField] private Button factoryButton;
    [SerializeField] private Button equipLevelTabButton;
    [SerializeField] private EquipmentReinforceUI equipmentReinforceUI;

    [SerializeField] private Button gachaTabButton;
    [SerializeField] private Button gachaButton;
    [SerializeField] private Button dogamButton;
    [SerializeField] private Button selectButton;

    [SerializeField] private DisplayUnitList displayUnitList;

    [SerializeField] private Button levelUpButton;

 
    [SerializeField] private bool isActiveTutorial = true;
    [SerializeField] private int id = 3;

    private TutorialBase currentTutorial;

    public void Awake()
    {
    }

    public void Start()
    {
        // 스팀판: 이 튜토리얼이 안내하는 기능(가챠 · 장비 · 보물 · 마을 · 공장 · 정원 · 승계)은 숨겼다(F2PCut).
        if (F2PCut.Enabled) return;
        if(isActiveTutorial)
        {
            UserEquipmentDB userEquipmentDB = DatabaseCenter.Get<UserEquipmentDB>();
            TutorialDB tutorialDB = DatabaseCenter.Get<TutorialDB>();
            ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();

            int equipCount = userEquipmentDB.GetHasEquipmentCount();

            if(!tutorialDB.IsClearedTutorial(id) && equipCount == 0)
            {
                userEquipmentDB.AddEquipmentData(5001);
                userEquipmentDB.AddEquipmentData(5011);
                
                itemsDB.AddItem(11, 500);

                StartTutoirial(1);
                base.StartTutorialMode();
            }
        }
    }

    public TutorialBase GetTutorial(int id)
    {
        switch(id)
        {
            case 1:
                return new MessageTutorial(0, 1).SetMessage("지금까지 파이터가 맨몸으로 싸우고 있었다고요? 파이터에게 장비를 지급해줘야겠어요!", TutorialMessagePosition.Bottom);
            case 2:
                return new ButtonClickTutorial(4, 5, mainCanvas, factoryButton);
            case 3:
                return new ButtonClickTutorial(4, 5, mainCanvas, equipLevelTabButton);
            case 4:
                return new MessageTutorial(2, 3).SetMessage("창고에 넣어둔 장비가 있네요! 강화까지 해봅시다!", TutorialMessagePosition.Bottom);
            case 5:
                return new ButtonClickTutorial(4, 5, mainCanvas, equipmentReinforceUI.EquipmentList.EquipmentIconList[0].gameObject.GetComponent<Button>());
            case 6:
                return new MessageTutorial(3, 4).SetMessage("골드를 사용해서 장비를 강화할 수 있어요!", TutorialMessagePosition.Bottom);
            case 7:
                return new ButtonClickTutorial(4, 5, mainCanvas, levelUpButton);
            case 8:
                return new MessageTutorial(4, 5).SetMessage("성공적이에요! 파이터에게 지급해줍시다!", TutorialMessagePosition.Bottom);
            case 9:
                return new ButtonClickTutorial(4, 5, mainCanvas, dogamButton);
            case 10:
                return new ButtonClickTutorial(4, 5, mainCanvas, displayUnitList.SpawnedDisplayUnitElements[0].gameObject.GetComponent<Button>());
            case 11:
                NemoInfoUI nemoInfoUI = FindObjectOfType<NemoInfoUI>();
                return new ButtonClickTutorial(4, 5, mainCanvas, nemoInfoUI.EquipmentIcons[0].gameObject.GetComponent<Button>());
            case 12:
                EquipmentSelectPopup equipmentSelectPopup = FindObjectOfType<EquipmentSelectPopup>();
                return new ButtonClickTutorial(4, 5, mainCanvas, equipmentSelectPopup.SpawnedEquipmentIcons[0].gameObject.GetComponent<Button>());
            case 13:
                return new MessageTutorial(4, 5).SetMessage("파이터가 훨씬 강해졌어요! 장비는 각종 상자에서 얻을 수 있어요!", TutorialMessagePosition.Bottom);
        }

        return null;
    }

    public void RegistStart(int id, TutorialBase tutorialBase)
    {
        switch(id)
        {
            case 9:
            ShopDrawMenu shopDrawMenu = FindObjectOfType<ShopDrawMenu>();

                shopDrawMenu.gameObject
                    .ObserveEveryValueChanged(x => shopDrawMenu.gameObject.activeSelf)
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
            StartTutoirial(index + 1);
        });
    }
}
