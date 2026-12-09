using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MessageTutorial : TutorialBase
{
    private string _message;
    private TutorialMessagePosition _tutorialMessagePosition;

    private TutorialAnimationType animationType = TutorialAnimationType.Idle;
    private string messageImageAddressable = string.Empty;
    public MessageTutorial(int beforeTutorialId, int tutorialId) : base(beforeTutorialId, tutorialId)
    {
    }

    public MessageTutorial SetMessage(string message, TutorialMessagePosition tutorialMessagePosition)
    {
        _message = message;
        _tutorialMessagePosition = tutorialMessagePosition;
        return this;
    }
    
    public MessageTutorial SetAnimationType(TutorialAnimationType type)
    {
        animationType = type;
        return this;
    }

    public MessageTutorial SetTutorialImage(string addressable)
    {
        messageImageAddressable = addressable;
        return this;
    }

    public override void EndTutorial()
    {
        messageImageAddressable = string.Empty;
        OnTutorialEnd.OnNext(_tutorialId);
    }

    public override void StartTutorial()
    {
        TutorialMessage tutorialMessage = TutorialCanvas.Instance
            .ShowMessage(_message, _tutorialMessagePosition, EndTutorial, animationType);
        tutorialMessage.SetTutorialImage(messageImageAddressable);
        animationType = TutorialAnimationType.Idle;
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
