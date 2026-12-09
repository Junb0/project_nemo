using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;

public class ToTutorialStageTutorial : TutorialBase
{
    private string _message;
    private TutorialMessagePosition _tutorialMessagePosition;
    private DisplayStageInformation displayStageInformation;
    private PopupAgent popupAgent;
    private Canvas mainCanvas;
    private int world;
    private int stage;

    public ToTutorialStageTutorial(int beforeTutorialId, int tutorialId, PopupAgent popupAgent,
        DisplayStageInformation displayStageInformation, Canvas mainCanvas,
        int world, int stage) : base(beforeTutorialId, tutorialId)
    {
        this.popupAgent = popupAgent;
        this.mainCanvas = mainCanvas;
        this.displayStageInformation = displayStageInformation;
        this.world = world;
        this.stage = stage;
    }

    public override void EndTutorial()
    {
        TutorialCanvas.Instance.DisableArrow();
        OnTutorialEnd.OnNext(_tutorialId);
    }

    public override void StartTutorial()
    {
        popupAgent.ClosePopup();
        popupAgent.PushPopup(displayStageInformation.gameObject);

        DisplayStageInformation.StagePopupInfo stagePopupInfo = new DisplayStageInformation.StagePopupInfo()
        {
            world = world,
            stage = stage,
            infoString = string.Format("{0}-{1}", world, stage),
            stageDB = DatabaseCenter.Get<StageDB>(),
            stageInfoDatabase = DatabaseCenter.Get<StageInfoDatabase>(),
            costId = 16
        };

        displayStageInformation.Initialize(stagePopupInfo);
        // Button button = menuDeckFormation.UnitListScroll.NemoIcons[0].GetComponent<Button>();
        
        // Observable.Timer(System.TimeSpan.FromSeconds(1f)).Subscribe(_ =>
        // {
        //     RectTransform rectt = menuDeckFormation.UnitListScroll.NemoIcons[0].GetComponent<RectTransform>();
        //     TutorialCanvas.Instance.ShowArrow(RectTransformUtility.PixelAdjustRect(rectt, mainCanvas).position);
        // });

        // if(button != null)
        // {
        //     button.onClick.AddListener(() =>
        //     {
        //         EndTutorial();
        //     });
        // }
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
