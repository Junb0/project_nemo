using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.Events;

public class InputPopup : MonoBehaviour
{
    [SerializeField] private Button yesButton;
    [SerializeField] private TMP_InputField inputField;
    [SerializeField] private PopupAgent popupAgent;
    public virtual void Init(UnityAction<string> yes, string message)
    {
        yesButton.gameObject.SetActive(true);
        yesButton.onClick.RemoveAllListeners();
        yesButton.onClick.AddListener(popupAgent.ClosePopup);

        inputField.text = message;
        if (yes != null)
            yesButton.onClick.AddListener(() => yes(inputField.text));

    }
}
