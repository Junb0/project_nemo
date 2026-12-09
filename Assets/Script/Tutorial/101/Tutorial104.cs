using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using UnityEngine.UI;
using BackEnd;
using Zenject;

public class Tutorial104 : MonoBehaviour
{
    private System.IDisposable disposable;

    [SerializeField] private Canvas mainCanvas;
    [Inject] private StageTimeManager stageTimeManager;
 
    [SerializeField] private bool isActiveTutorial = true;
    [SerializeField] private int id = 104;

    private TutorialBase currentTutorial;
    private string nickName = "폐하";

    public void Awake()
    {
    }


    [Inject]
    public void Construct()
    {
        if(isActiveTutorial && NormalStageSystem.GetStageLevel() == 4  && NormalStageSystem.GetStageWorld() == 1)
        {
            UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
            TutorialDB tutorialDB = DatabaseCenter.Get<TutorialDB>();


            if(!tutorialDB.IsClearedTutorial(id))
            {
                nickName = Backend.UserNickName;
                StartTutoirial(1);
            }
        }
    }

    public TutorialBase GetTutorial(int id)
    {
        switch (id)
        {
            case 1:
                stageTimeManager.Stop(TimeStopReason.Pause);
                return new MessageTutorial(0, 1).SetMessage("점점 강해지는 적들을 상대하려면 좋은 장비로 네모들을 강화해야해요!", TutorialMessagePosition.Bottom);
            case 2:
                return new MessageTutorial(1, 2).SetMessage("이번에도 마찬가지로 원하는 속성을 선택하며 적들을 처치해봅시다.", TutorialMessagePosition.Bottom);
            case 3:
                stageTimeManager.Resume(TimeStopReason.Pause);
                return null;
        }

        return null;
    }

    public void RegistStart(int id, TutorialBase tutorialBase)
    {
        switch(id)
        {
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
            return;
        }

        RegistStart(index, tutorialBase);

        disposable = tutorialBase.OnTutorialEnd.Subscribe((_) =>
        {
            StartTutoirial(index + 1);
        });
    }
}
