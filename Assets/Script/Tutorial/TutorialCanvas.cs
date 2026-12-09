using System.Collections;
using System.Collections.Generic;
using Coffee.UIExtensions;
using UnityEngine;
using UnityEngine.UI;

public class TutorialCanvas : MonoBehaviour
{
    [SerializeField] private TutorialMessage tutorialMessage;
    [SerializeField] private TutorialArrow tutorialArrow;
    [SerializeField] private Canvas canvas;
    [SerializeField] private Button tutorialButton;
    [SerializeField] private GameObject dimImage;
    [SerializeField] private Unmask tutorialButtonMask;
    [SerializeField] private UIParticle tutorialButtonParticle;

    private Button _targetButton;

    private static TutorialCanvas _instance;
    public static TutorialCanvas Instance
    {
        get
        {
            return _instance;
        }
    }

    private bool _isCameraCanvas = true;
    
    public void Awake()
    {
        _instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public TutorialMessage ShowMessage(string message, TutorialMessagePosition position, System.Action callback, TutorialAnimationType animationType = TutorialAnimationType.Idle)
    {
        tutorialMessage.gameObject.SetActive(true);
        tutorialMessage.ShowMessage(message, position, callback, animationType);
        return tutorialMessage;
    }

    public void DisableArrow()
    {
        tutorialArrow.gameObject.SetActive(false);
    }

    public void ShowArrow(Vector3 position, bool isLocal)
    {
        tutorialArrow.gameObject.SetActive(true);
        tutorialArrow.ShowArrow(position, canvas, isLocal);
    }

    public void SetUnmaskButton(Button rect, bool isCameraCanvas)
    {
        _isCameraCanvas = isCameraCanvas;
        _targetButton = rect;

        tutorialButton.image.rectTransform.sizeDelta = rect.image.rectTransform.sizeDelta;
        tutorialButton.image.sprite = rect.image.sprite;
        tutorialButton.onClick = rect.onClick;
        tutorialButtonMask.fitTarget = tutorialButton.image.rectTransform;
        if(isCameraCanvas)
            tutorialButton.image.rectTransform.localPosition = RectTransformToScreenSpace(rect.image.rectTransform, canvas, Camera.main).position;
        else
            tutorialButton.image.rectTransform.position = rect.image.rectTransform.position;
        dimImage.gameObject.SetActive(true);
    }

    public void Update()
    {
        if(_targetButton != null)
        {
            
            if(_isCameraCanvas)
            {
                tutorialButton.image.rectTransform.localPosition = RectTransformToScreenSpace(_targetButton.image.rectTransform, canvas, Camera.main).position;
                tutorialButton.image.rectTransform.sizeDelta = _targetButton.image.rectTransform.sizeDelta;
                tutorialButtonParticle.transform.localPosition = tutorialButton.image.rectTransform.localPosition;
            }
            else
            {
                tutorialButton.image.rectTransform.position = _targetButton.image.rectTransform.position;
                tutorialButton.image.rectTransform.sizeDelta = _targetButton.image.rectTransform.sizeDelta;
                tutorialButtonParticle.transform.position = tutorialButton.image.rectTransform.position;
            }
        }
    }

    public void CloseUnmask()
    {
        _targetButton = null;
        tutorialButton.onClick = null;
        dimImage.gameObject.SetActive(false);
    }

    public static Rect RectTransformToScreenSpace(RectTransform targetRect, Canvas canvas, Camera cam, bool cutDecimals = false)
    {
        var worldCorners = new Vector3[4];
        var screenCorners = new Vector3[4];

        Vector3 center = new Vector3();

        targetRect.GetWorldCorners(worldCorners);

        // RectTransformUtility.ScreenPointToWorldPointInRectangle(canvas.transform as RectTransform, worldCorners[0], cam, out screenCorners[0]);

        for (int i = 0; i < 4; i++)
        {
            screenCorners[i] = cam.WorldToScreenPoint(worldCorners[i] / canvas.scaleFactor);
            if (cutDecimals)
            {
                screenCorners[i].x = (int)screenCorners[i].x;
                screenCorners[i].y = (int)screenCorners[i].y;
            }
        }

        Rect newRect = new Rect(screenCorners[0].x + targetRect.sizeDelta.x / 2,
                        screenCorners[0].y  + targetRect.sizeDelta.y / 2,
                        targetRect.sizeDelta.x,
                        targetRect.sizeDelta.y);

        newRect.position -= new Vector2(Screen.width / 2, Screen.height / 2);
        // newRect.position += new Vector2(transform.sizeDelta.x / 2, transform.sizeDelta.y/ 2);

        return newRect;
    }
}
