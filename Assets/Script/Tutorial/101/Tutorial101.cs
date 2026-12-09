using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using UnityEngine.UI;
using BackEnd;
using Zenject;

public class Tutorial101 : MonoBehaviour
{
    private System.IDisposable disposable;


    [SerializeField] private Canvas mainCanvas;
    [Inject] private StageTimeManager stageTimeManager;
 
    [SerializeField] private bool isActiveTutorial = true;
    [SerializeField] private int id = 101;

    private TutorialBase currentTutorial;
    private string nickName = "폐하";

    public void Awake()
    {
    }
    int count = 0;

    [Inject]
    public void Construct()
    {
        if (isActiveTutorial && NormalStageSystem.GetStageLevel() == 1 && NormalStageSystem.GetStageWorld() == 1)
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
        switch(id)
        {
            case 1:
                stageTimeManager.Stop(TimeStopReason.Pause);
                return new MessageTutorial(0, 1).SetMessage("안녕하세요 대장님! 대장님을 도와드릴 페어리라고 해요!", TutorialMessagePosition.Bottom);
            case 2:
                return new MessageTutorial(1, 2).SetMessage($"곧 전투가 벌어질거에요! 우선 전투를 도와줄 아티팩트를 뽑아볼까요?", TutorialMessagePosition.Bottom).SetTutorialImage("Tutorial/ArtifactImage");
            case 3:
                return new MessageTutorial(2, 3).SetMessage($"원하는 아티팩트를 선택하고 장착할 네모를 선택하세요!", TutorialMessagePosition.Bottom).SetTutorialImage("Tutorial/ArtifactImage");
            case 4:
                stageTimeManager.Resume(TimeStopReason.Pause);
                StageBinder.normalStageSystem.OnNextWaveSubject.Take(1).Subscribe((_) =>
                {
                    if (count == 0)
                    {
                        nickName = Backend.UserNickName;
                        StartTutoirial(5);
                        count++;
                    }
                    return;
                });
                return null;
            case 5:
                stageTimeManager.Stop(TimeStopReason.Pause);
                return new MessageTutorial(0, 1).SetMessage($"좋아요! 각 네모들은 최대 4개의 아티팩트를 착용 가능해요. 아티팩트 착용슬롯을 늘리면 더 많이 장착할 수 있어요.", TutorialMessagePosition.Bottom).SetTutorialImage("Tutorial/ArtifactImage");
            case 6:
                return new MessageTutorial(1, 2).SetMessage($"아티팩트를 잘 조합하면 최강의 네모를 만들 수 있어요!", TutorialMessagePosition.Bottom).SetTutorialImage("Tutorial/ArtifactImage");
            case 7:
                return new MessageTutorial(2, 3).SetMessage($"적을 포착했습니다. 전투를 진행하죠!", TutorialMessagePosition.Bottom);
            case 8:
                stageTimeManager.Resume(TimeStopReason.Pause);
                StageBinder.normalStageSystem.OnNextWaveSubject.Take(1).Subscribe((_) =>
                {
                    if (count == 1)
                    {
                        nickName = Backend.UserNickName;
                        StartTutoirial(9);
                        count++;
                    }
                    return;
                });
                return null;
            case 9:
                stageTimeManager.Stop(TimeStopReason.Pause);
                return new MessageTutorial(0, 1).SetMessage($"축복은 모든 아군 네모에게 이로운 효과를 부여합니다.", TutorialMessagePosition.Bottom).SetTutorialImage("Tutorial/BlessImage");
            case 10:
                return new MessageTutorial(1, 2).SetMessage($"시험삼아 원하는 축복을 골라볼까요?", TutorialMessagePosition.Bottom).SetTutorialImage("Tutorial/BlessImage");
            case 11:
                stageTimeManager.Resume(TimeStopReason.Pause);
                StageBinder.normalStageSystem.OnNextWaveSubject.Take(3).Subscribe((_) =>
                {
                    count++;
                    if (count == 5)
                    {
                        nickName = Backend.UserNickName;
                        StartTutoirial(12);
                    }
                    return;
                });
                return null;
            case 12:
                stageTimeManager.Stop(TimeStopReason.Pause);
                return new MessageTutorial(0, 1).SetMessage($"속성을 획득하셨네요! 속성은 종류에 따라 게임에 도움되는 특수효과를 부여해요.", TutorialMessagePosition.Bottom).SetTutorialImage("Tutorial/TraitImage");
            case 13:
                return new MessageTutorial(1, 2).SetMessage($"이미 보유중인 속성을 얻으면 해당 속성의 레벨이 올라가요. 각 속성은 최대 3레벨까지 강화할 수 있어요!", TutorialMessagePosition.Bottom).SetTutorialImage("Tutorial/TraitImage");
            case 14:
                stageTimeManager.Resume(TimeStopReason.Pause);
                StageBinder.normalStageSystem.OnNextWaveSubject.Take(1).Subscribe((_) =>
                {
                    count++;
                    if (count == 6)
                    {
                        nickName = Backend.UserNickName;
                        StartTutoirial(15);
                    }
                    return;
                });
                return null;
            case 15:
                stageTimeManager.Stop(TimeStopReason.Pause);
                return new MessageTutorial(0, 1).SetMessage($"아 참, 화면 중앙의 <sprite=0>, <sprite=2> 아이콘 보이시나요? 대장님의 현재 원정대 공격력과 원정대 체력이에요.", TutorialMessagePosition.Bottom).SetTutorialImage("Tutorial/StatImage");
            case 16:
                return new MessageTutorial(1, 2).SetMessage($"현재 원정대 공격력과 원정대 체력은 모든 아군 네모의 공격력, 체력에 곱해지는 수치에요!", TutorialMessagePosition.Bottom).SetTutorialImage("Tutorial/StatImage");
            case 17:
                return new MessageTutorial(2, 3).SetMessage($"아티팩트나 축복, 기타 선택지를 통해 얻을 수 있어요.", TutorialMessagePosition.Bottom).SetTutorialImage("Tutorial/StatImage");
            case 18:
                return new MessageTutorial(3, 4).SetMessage($"무탈한 여정 되세요!", TutorialMessagePosition.Bottom);
            case 19:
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
