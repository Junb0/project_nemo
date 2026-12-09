using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;

public class ArrowSetTutorial : TutorialBase
{
    private string _message;
    private TutorialMessagePosition _tutorialMessagePosition;
    private PopupAgent popupAgent;
    private MenuDeckFormation menuDeckFormation;
    private Canvas mainCanvas;

    public ArrowSetTutorial(int beforeTutorialId, int tutorialId, PopupAgent popupAgent, MenuDeckFormation menuDeckFormation, Canvas mainCanvas) : base(beforeTutorialId, tutorialId)
    {
        this.popupAgent = popupAgent;
        this.menuDeckFormation = menuDeckFormation;
        this.mainCanvas = mainCanvas;
    }

    public override void EndTutorial()
    {
        TutorialCanvas.Instance.DisableArrow();
        OnTutorialEnd.OnNext(_tutorialId);
    }

    public override void StartTutorial()
    {
        // popupAgent.PushPopup(menuDeckFormation.gameObject);
        // Button button = menuDeckFormation.UnitListScroll.NemoIcons[0].GetComponent<Button>();
        
        // Observable.Timer(System.TimeSpan.FromSeconds(1f)).Subscribe(_ =>
        // {
        //     RectTransform rectt = menuDeckFormation.UnitListScroll.NemoIcons[0].GetComponent<RectTransform>();
        //     TutorialCanvas.Instance.ShowArrow(RectTransformUtility.PixelAdjustRect(rectt, mainCanvas).position);
        // });

        Set1();
        // if(button != null)
        // {
        //     button.onClick.AddListener(() =>
        //     {
        //         EndTutorial();
        //     });
        // }
    }

    public void Set1()
    {
        TutorialCanvas.Instance.ShowMessage("새로운 동료 입니다.\n후열에서 공격을 가하는데 특화된 원거리 딜러군요.", TutorialMessagePosition.Bottom, Set2);
    }

    public void Set2()
    {
        TutorialCanvas.Instance.ShowMessage("바로 시험해봅시다!", TutorialMessagePosition.Bottom, EndTutorial);
    }

    public override void WaitTutorial()
    {
        EventBroadcaster.GetSubject<FlowDot.Events.OnGachaSceneEnd>().Subscribe(_ =>
        {
            StartTutorial();
        });
    }

    public override void DisableWait()
    {
        base.DisableWait();
    }
}
