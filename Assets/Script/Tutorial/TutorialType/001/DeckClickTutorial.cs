using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;
public class DeckClickTutorial : TutorialBase
{
    private string _message;
    private TutorialMessagePosition _tutorialMessagePosition;
    private PopupAgent popupAgent;
    private MenuDeckFormation menuDeckFormation;
    private Canvas mainCanvas;

    public DeckClickTutorial(int beforeTutorialId, int tutorialId, PopupAgent popupAgent, 
        MenuDeckFormation menuDeckFormation, Canvas mainCanvas, string message) : base(beforeTutorialId, tutorialId)
    {
        this.popupAgent = popupAgent;
        this.menuDeckFormation = menuDeckFormation;
        this.mainCanvas = mainCanvas;
        _message = message;
    }

    public override void EndTutorial()
    {
        TutorialCanvas.Instance.DisableArrow();
        OnTutorialEnd.OnNext(_tutorialId);
    }

    public override void StartTutorial()
    {
        popupAgent.PushPopup(menuDeckFormation.gameObject);
        Button button = menuDeckFormation.UnitListScroll.NemoIcons[0].GetComponent<Button>();
        
        Observable.Timer(System.TimeSpan.FromSeconds(1f)).Subscribe(_ =>
        {
            RectTransform rectt = menuDeckFormation.UnitListScroll.NemoIcons[0].GetComponent<RectTransform>();
            TutorialCanvas.Instance.ShowArrow(TutorialCanvas.RectTransformToScreenSpace(rectt, mainCanvas, Camera.main).position, true);
        });

        TutorialCanvas.Instance.ShowMessage(_message, TutorialMessagePosition.Bottom, null);

        if(button != null)
        {
            button.onClick.AddListener(() =>
            {
                EndTutorial();
            });
        }
    }

    public override void WaitTutorial()
    {
        StartTutorial();
    }

    public override void DisableWait()
    {
        base.DisableWait();
    }
}
