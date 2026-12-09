
using UnityEngine;
using UnityEngine.UI;
using UniRx;
using Unity.VisualScripting;

public class ClickShopTutorial : TutorialBase
{
    private string _message;
    private TutorialMessagePosition _tutorialMessagePosition;
    private PopupAgent popupAgent;
    private MenuDeckFormation menuDeckFormation;
    private Canvas mainCanvas;

    private Button toShopButton;
    private Button toGachaButton;
    private GachaButton gachaButton;

    public ClickShopTutorial(int beforeTutorialId, int tutorialId, 
     Button toShopButton, Button toGachaButton, GachaButton gachaButton, Canvas mainCanvas) : base(beforeTutorialId, tutorialId)
    {
        this.popupAgent = popupAgent;
        this.menuDeckFormation = menuDeckFormation;
        this.mainCanvas = mainCanvas;
        this.toShopButton = toShopButton;
        this.toGachaButton = toGachaButton;
        this.gachaButton = gachaButton;
    }

    public override void EndTutorial()
    {
        TutorialCanvas.Instance.DisableArrow();
        OnTutorialEnd.OnNext(_tutorialId);
    }

    public override void StartTutorial()
    {
        TutorialCanvas.Instance.ShowMessage("새로운 동료를 구하러 가봅시다!", TutorialMessagePosition.Bottom, null);

        GuideToShop();
    }

    public void GuideToShop()
    {
        RectTransform rectt = toShopButton.GetComponent<RectTransform>();
        TutorialCanvas.Instance.ShowArrow(TutorialCanvas.RectTransformToScreenSpace(rectt, mainCanvas, Camera.main).position, true);
        
        toShopButton.onClick.AddListener(() =>
        {
            GuideToGacha();
        });
    }

    public void GuideToGacha()
    {
        RectTransform rectt = toGachaButton.GetComponent<RectTransform>();
        TutorialCanvas.Instance.ShowArrow(TutorialCanvas.RectTransformToScreenSpace(rectt, mainCanvas, Camera.main).position, true);

        toGachaButton.onClick.AddListener(() =>
        {
            OnGahcaButton();
        });
    }

    public void OnGahcaButton()
    {
        TutorialCanvas.Instance.DisableArrow();
        TutorialCanvas.Instance.ShowMessage("이번만큼은 무료에요!", TutorialMessagePosition.Bottom, null);

        gachaButton.SetConstResult(new int[] { 1002 });

        Observable.Timer(System.TimeSpan.FromSeconds(1f)).Subscribe(_ =>
        {
            RectTransform rectt = gachaButton.GetComponent<RectTransform>();
            TutorialCanvas.Instance.ShowArrow(TutorialCanvas.RectTransformToScreenSpace(rectt, mainCanvas, Camera.main).position, true);
        });

        gachaButton.GetComponent<Button>().onClick.AddListener(() =>
        {
            gachaButton.SetNoneConstResult();
            EndTutorial();
        });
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
