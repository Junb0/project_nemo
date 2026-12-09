using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using UnityEngine.UI;
using BackEnd;
using Zenject;

public class Tutorial102 : MonoBehaviour
{
    private System.IDisposable disposable;

    [Inject] private StageTimeManager stageTimeManager;
    [SerializeField] private Canvas mainCanvas;
    [SerializeField] private bool isActiveTutorial = true;
    [SerializeField] private int id = 102;

    private TutorialBase currentTutorial;
    private string nickName = "폐하";

    private int count = 0;

    public void Awake()
    {
    }


    [Inject]
    public void Construct()
    {

        if (isActiveTutorial && NormalStageSystem.GetStageLevel() == 2  && NormalStageSystem.GetStageWorld() == 1)
        {
            UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
            TutorialDB tutorialDB = DatabaseCenter.Get<TutorialDB>();


            if (!tutorialDB.IsClearedTutorial(id))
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
                return new MessageTutorial(0, 1).SetMessage("스테이지 안에서의 능력치에 대해 알려드릴게요!", TutorialMessagePosition.Bottom);
            case 2:
                return new MessageTutorial(1, 2).SetMessage("각 네모의 <sprite=0>공격력을 높이면 네모가 가하는 데미지가 증가해요!", TutorialMessagePosition.Bottom);
            case 3:
                return new MessageTutorial(2, 3).SetMessage("각 네모의 <sprite=2>체력을 높이면 네모의 최대체력이 증가해서 더 오래 살아남죠.", TutorialMessagePosition.Bottom);
            case 4:
                return new MessageTutorial(3, 4).SetMessage("이 두 가지 수치는 최대 300%까지만 증가시킬 수 있으니 유의하세요!", TutorialMessagePosition.Bottom);
            case 5:
                return new MessageTutorial(4, 5).SetMessage("<sprite=1>근력과 <sprite=3>생명력은 각각 <sprite=0>공격력과 <sprite=2>체력에 한번 더 곱해져요. 더욱 네모를 강하게 만들죠!", TutorialMessagePosition.Bottom);
            case 6:
                return new MessageTutorial(5, 6).SetMessage("<sprite=1>근력과 <sprite=3>생명력은 무제한으로 증가시킬 수 있어요. 어려운 스테이지를 클리어 하려면 반드시 챙겨야해요!", TutorialMessagePosition.Bottom);
            case 7:
                return new MessageTutorial(6, 7).SetMessage("설명은 끝! 새로 참전한 나이트로드와 함께 계속 나아가 볼까요?", TutorialMessagePosition.Bottom);
            case 8:
                StageBinder.normalStageSystem.OnNextWaveSubject.Take(2).Subscribe((_) =>
                {
                    if (count == 1)
                    {
                        nickName = Backend.UserNickName;
                        StartTutoirial(9);
                    }
                    count++;
                    return;
                });
                stageTimeManager.Resume(TimeStopReason.Pause);
                return null;
            case 9:
                stageTimeManager.Stop(TimeStopReason.Pause);
                return new MessageTutorial(0, 1).SetMessage("대장! 속성 시스템이 해금되었어요.", TutorialMessagePosition.Bottom);
            case 10:
                return new MessageTutorial(1, 2).SetMessage("각 속성은 최대 3레벨까지 올릴 수 있어요. 각 레벨마다 강력한 효과를 제공하죠.", TutorialMessagePosition.Bottom);
            case 11:
                return new MessageTutorial(2, 3).SetMessage("일단 3가지 속성중 하나를 골라볼까요?", TutorialMessagePosition.Bottom);
            case 12:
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
