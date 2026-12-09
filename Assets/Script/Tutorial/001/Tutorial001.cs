using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using BackEnd;
using System.Numerics;

public class Tutorial001 : TutorialSequnceBase
{
    private System.IDisposable disposable;

    [SerializeField] private Canvas mainCanvas;
    [SerializeField] private Button adventureButton;
    [SerializeField] private bool isActiveTutorial = true;

    [SerializeField] private int id = 1;
    [SerializeField] private TestLimitPackage testLimitPackage;

    private string nickName = "폐하";

    public void Awake()
    {
    }

    public void Start()
    {
        if(testLimitPackage.IsActiveIOSJOTButton())
        {
            return;
        }

        if(isActiveTutorial)
        {
            TutorialDB tutorialDB = DatabaseCenter.Get<TutorialDB>();
            if(!tutorialDB.IsClearedTutorial(id))
            {
                nickName = Backend.UserNickName;
                base.StartTutorialMode();
                StartTutoirial(1);
            }
        }
    }

    public TutorialBase GetTutorial(int id)
    {
        switch(id)
        {
            case 1:
                return new MessageTutorial(0, 1).SetAnimationType(TutorialAnimationType.Win).SetMessage($"처음 오신 대장님이시군요!", TutorialMessagePosition.Bottom);
            case 2:
                return new MessageTutorial(1, 2).SetAnimationType(TutorialAnimationType.Idle).SetMessage($"대장님의 세계 정복을 도와줄 페어리 라고 해요!", TutorialMessagePosition.Bottom);
            case 3:            
                return new MessageTutorial(2, 3).SetAnimationType(TutorialAnimationType.Idle).SetMessage($"일단 첫 스테이지에 도전 해 볼까요?", TutorialMessagePosition.Bottom);
            case 4:
                return new ButtonClickTutorial(3, 5, mainCanvas, adventureButton);
            case 5:
                ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
                BigInteger stamina = itemsDB.GetItem(16).value;
                itemsDB.AddItem(16, 120 - stamina);
                
                TutorialDB tutorialDB = DatabaseCenter.Get<TutorialDB>();
                tutorialDB.SetClearedTutorial(this.id);

                DisplayStageInformation displayStageInformation = GameObject.FindObjectOfType<DisplayStageInformation>();
                return new ButtonClickTutorial(4, 6, mainCanvas, displayStageInformation.StartButton);
        }

        return null;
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

        tutorialBase.StartTutorial();
        disposable = tutorialBase.OnTutorialEnd.Subscribe((_) =>
        {
            StartTutoirial(index + 1);
        });
    }
}
