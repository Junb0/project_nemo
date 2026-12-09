using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using UnityEngine.UI;
using BackEnd;
using Zenject;

public class TutorialLobbyGoStage : TutorialSequnceBase
{
    private System.IDisposable disposable;
    [Inject] private PopupAgent popupAgent;

 
    [SerializeField] private bool isActiveTutorial = true;
    [SerializeField] private int id = 2;
    [SerializeField] private MainProgressOpenPopup.MainProgressData quest;
    [SerializeField] private MainProgressOpenPopup.MainProgressData inventory;

    private TutorialBase currentTutorial;
    private string nickName = "폐하";

    public void Awake()
    {
        
    }

    public void Start()
    {
        if(isActiveTutorial)
        {
            TutorialDB tutorialDB = DatabaseCenter.Get<TutorialDB>();

            StageDB stageDB = DatabaseCenter.Get<StageDB>();

            var lastCleared = stageDB.GetLastClearStageData();

            if (lastCleared.world == 1 && lastCleared.stage == 2)
            {
                if (!tutorialDB.IsClearedTutorial(id))
                {
                    nickName = Backend.UserNickName;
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
                return new MessageTutorial(0, 1).SetMessage("스테이지 내에 전투를 도와줄 새로운 기능이 해금되었어요!", TutorialMessagePosition.Bottom);
            case 2:
                return new MessageTutorial(1, 2).SetMessage($"바로 도전해볼까요?", TutorialMessagePosition.Bottom);
        }

        return null;
    }

    public void RegistStart(int id, TutorialBase tutorialBase)
    {
        switch(id)
        {
            case 1:
                MainProgressOpenPopup mainProgressOpenPopup = popupAgent.PushPopup("Popup/MainProgressOpenPopup", false).GetComponent<MainProgressOpenPopup>();
                mainProgressOpenPopup.Open(quest);
                mainProgressOpenPopup.OnEndSubject.Take(1).Subscribe(_ =>
                {
                    MainProgressOpenPopup inventoryPopup = popupAgent.PushPopup("Popup/MainProgressOpenPopup", false).GetComponent<MainProgressOpenPopup>();
                    inventoryPopup.Open(inventory);
                    inventoryPopup.OnEndSubject.Take(1).Subscribe(__ =>
                    {
                        tutorialBase.StartTutorial();
                    });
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
