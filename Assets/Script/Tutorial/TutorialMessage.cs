using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UniRx;
using DG.Tweening;
using Febucci.UI;

public enum TutorialMessagePosition
{
    Top,
    Bottom
}

public enum TutorialAnimationType
{
    Idle,
    Win,
    Down
}
public class TutorialMessage : MonoBehaviour
{
    [SerializeField] private Transform topPosition;
    [SerializeField] private Transform bottomPosition;
    [SerializeField] private GameObject messageBox;

    [SerializeField] private TextMeshProUGUI text;
    private System.Action _callback;
    [SerializeField] private Button nextButton;
    [SerializeField] private TypewriterByCharacter typewriterByCharacter;
    [SerializeField] private Animator animator;

    [SerializeField] private Image tutorialImage;

    private bool isCanClose = false;

    private CompositeDisposable _disposable = new CompositeDisposable();
    
    public void ShowMessage(string message, TutorialMessagePosition position, System.Action callback, TutorialAnimationType animationType = TutorialAnimationType.Idle)
    {
        // text.text = message;
        // text.do
        _callback = callback;

        switch (position)
        {
            case TutorialMessagePosition.Top:
                messageBox.transform.position = topPosition.position;
                break;
            case TutorialMessagePosition.Bottom:
                messageBox.transform.position = bottomPosition.position;
                break;
        }

        nextButton.image.raycastTarget = callback != null;
        isCanClose = false;

        typewriterByCharacter.ShowText(message);
        typewriterByCharacter.StartShowingText(false);
        
        _disposable.Add(Observable.Timer(System.TimeSpan.FromSeconds(1f)).Subscribe(_ => 
        {
            isCanClose = true;
        }).AddTo(this));

        animator.SetTrigger(animationType.ToString());
    }

    public void OnClickNextButton()
    {
        if(!isCanClose)
        {
            typewriterByCharacter.SkipTypewriter();
            isCanClose = true;
            _disposable.Clear();
            return;
        }
        Close();
        _callback?.Invoke();
    }

    public void SetTutorialImage(string adressable)
    {
        if(string.IsNullOrEmpty(adressable))
        {
            tutorialImage.gameObject.SetActive(false);
            return;
        }

        Sprite targetSprite = AddressableLoader.GetSprite(adressable);
        if(targetSprite != null)        
        {
            SetTutorialImage(targetSprite);
        }
    }

    public void SetTutorialImage(Sprite sprite)
    {
        if(sprite == null)
        {
            tutorialImage.gameObject.SetActive(false);
            return;
        }
        tutorialImage.gameObject.SetActive(true);
        tutorialImage.sprite = sprite;
    }

    public void Open()
    {
        gameObject.SetActive(true);
    }

    public void Close()
    {
        gameObject.SetActive(false);
    }
}
