using UnityEngine;
using UnityEngine.UI;
using UniRx;
using System;

public class ButtonClickTutorial : TutorialBase
{    
    private TutorialMessagePosition _tutorialMessagePosition;
    private Canvas mainCanvas;
    private Button targetButton;

    private bool isCameraCanvas = true;
    private IDisposable disposable;
    public ButtonClickTutorial(int beforeTutorialId, int tutorialId, Canvas mainCanvas, Button button) : base(beforeTutorialId, tutorialId)
    {
        this.targetButton = button;
        this.mainCanvas = mainCanvas;
    }

    public ButtonClickTutorial SetIsCameraCanvas(bool isCameraCanvas)
    {
        this.isCameraCanvas = isCameraCanvas;
        return this;
    }

    public override void EndTutorial()
    {
        TutorialCanvas.Instance.DisableArrow();
        OnTutorialEnd.OnNext(_tutorialId);
    }

    public override void StartTutorial()
    {
        disposable?.Dispose();
        disposable = Observable.Timer(TimeSpan.FromSeconds(0.2f)).Subscribe(_ =>
        {
            if(isCameraCanvas)
            {
                TutorialCanvas.Instance.ShowArrow(TutorialCanvas.RectTransformToScreenSpace(targetButton.image.rectTransform, mainCanvas, Camera.main).position, true);
            }
            else
            {
                TutorialCanvas.Instance.ShowArrow(targetButton.image.rectTransform.position, false);
            }
        });
        TutorialCanvas.Instance.SetUnmaskButton(targetButton, isCameraCanvas);
        // TutorialCanvas.Instance.ShowMessage(_message, TutorialMessagePosition.Bottom, null);

        if(targetButton != null)
        {
            targetButton.onClick.AddListener(() =>
            {
                TutorialCanvas.Instance.CloseUnmask();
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
