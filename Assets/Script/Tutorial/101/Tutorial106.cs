using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using UnityEngine.UI;
using BackEnd;
using Zenject;

public class Tutorial106 : MonoBehaviour
{
    private System.IDisposable disposable;

    [SerializeField] private Canvas mainCanvas;
    [Inject] private StageTimeManager stageTimeManager;
 
    [SerializeField] private bool isActiveTutorial = true;
    [SerializeField] private int id = 106;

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
                return new MessageTutorial(0, 1).SetMessage("축복 시스템이 해금되었네요!", TutorialMessagePosition.Bottom);
            case 2:
                return new MessageTutorial(1, 2).SetMessage("축복은 아티팩트와 달리 모든 네모에게 보너스 효과를 부여해요.", TutorialMessagePosition.Bottom);
            case 3:
                return new MessageTutorial(2, 3).SetMessage("모험을 완수하기 위해 속성, 아티팩트, 축복을 수집해 강력한 원정대를 완성해보세요!", TutorialMessagePosition.Bottom);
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
