using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.Events;

public class YesOrNoPopup : MonoBehaviour
{
    [SerializeField] private TMP_Text message;
    [SerializeField] private Button yesButton;
    [SerializeField] private Button noButton;
    [SerializeField] private PopupAgent popupAgent;
    public virtual void Init(UnityAction yes, UnityAction no, string message)
    {
        yesButton.gameObject.SetActive(true);
        noButton.gameObject.SetActive(true);
        yesButton.onClick.RemoveAllListeners();
        noButton.onClick.RemoveAllListeners();
        if(popupAgent != null)
        {
            yesButton.onClick.AddListener(popupAgent.ClosePopup);
            noButton.onClick.AddListener(popupAgent.ClosePopup);
        }
        else
        {
            yesButton.onClick.AddListener(() => { Destroy(this.gameObject); });
            noButton.onClick.AddListener(() => { Destroy(this.gameObject); });
        }
        this.message.text = message;
        if(yes!=null)
        {
            yesButton.onClick.AddListener(() =>
            {
                yesButton.onClick.RemoveAllListeners();
                noButton.onClick.RemoveAllListeners();
                yes();
            });
        }
        if(no!=null)
        {
            noButton.onClick.AddListener(() =>
            {
                yesButton.onClick.RemoveAllListeners();
                noButton.onClick.RemoveAllListeners();
                no();
            });
        }
    }

    public void SetNoButtonActive(bool active)
    {
        noButton.gameObject.SetActive(active);
    }
}
