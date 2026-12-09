using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using UnityEngine.UI;
using BackEnd;
using Zenject;

public class Tutorial105 : MonoBehaviour
{
    private System.IDisposable disposable;

    [SerializeField] private Canvas mainCanvas;
    [Inject] private StageTimeManager stageTimeManager;
 
    [SerializeField] private bool isActiveTutorial = true;
    [SerializeField] private int id = 105;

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
                return new MessageTutorial(0, 1).SetMessage("아티팩트 시스템이 해금되었어요!", TutorialMessagePosition.Bottom);
            case 2:
                return new MessageTutorial(1, 2).SetMessage("아티팩트는 장착한 네모에게 강력한 힘을 부여해요. 강해지는 적에 맞서기 위해 좋은 아티팩트를 갖출 필요가 있어요.", TutorialMessagePosition.Bottom);
            case 3:
                return new MessageTutorial(2, 3).SetMessage("네모들은 각자 3개의 아티팩트까지 장착할 수 있어요.", TutorialMessagePosition.Bottom);
            case 4:
                return new MessageTutorial(3, 4).SetMessage("네모는 아티팩트 카드에 적힌 수치 만큼 <sprite=0><sprite=1><sprite=2><sprite=3>등의 능력치를 획득한답니다.", TutorialMessagePosition.Bottom);
            case 5:
                return new MessageTutorial(4, 5).SetMessage("일부 아티팩트는 아주 강력한 특수효과를 부여하죠.", TutorialMessagePosition.Bottom);
            case 6:
                return new MessageTutorial(5, 6).SetMessage("네모 한명에게 같은 아티팩트를 여러개 장착해도 특수효과는 중복 적용되지 않으니 주의하세요!", TutorialMessagePosition.Bottom);
            case 7:
                return new MessageTutorial(7, 8).SetMessage("아티팩트를 장착해, 네모를 폭발적으로 성장시켜보세요!", TutorialMessagePosition.Bottom);
            case 8:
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
