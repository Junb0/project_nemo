using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using UnityEngine.UI;
using BackEnd;
using Zenject;

public class Tutorial103 : MonoBehaviour
{
    private System.IDisposable disposable;

    [SerializeField] private Canvas mainCanvas;
    [Inject] private StageTimeManager stageTimeManager;
 
    [SerializeField] private bool isActiveTutorial = true;
    [SerializeField] private int id = 103;

    private TutorialBase currentTutorial;
    private string nickName = "폐하";

    public void Awake()
    {
    }

    [Inject]
    public void Construct()
    {
        if(isActiveTutorial && NormalStageSystem.GetStageLevel() == 3  && NormalStageSystem.GetStageWorld() == 1)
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
                return new MessageTutorial(0, 1).SetMessage("대장! 속성 시스템이 해금되었어요.", TutorialMessagePosition.Bottom);
            case 2:
                return new MessageTutorial(1, 2).SetMessage("각 속성은 최대 3레벨까지 올릴 수 있어요. 각 레벨마다 강력한 효과를 제공하죠.", TutorialMessagePosition.Bottom);
            case 3:
                return new MessageTutorial(2, 3).SetMessage("일단 3가지 속성중 하나를 골라볼까요?", TutorialMessagePosition.Bottom);
            case 4:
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
