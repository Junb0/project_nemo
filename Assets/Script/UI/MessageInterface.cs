using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;

public class MessageInterface : MonoBehaviour
{
    [SerializeField]
    private PopupManagement popupManagement;

    [SerializeField]
    private GameObject interfacePopup;
    [SerializeField]
    private GameObject messageButtonSet;
    [SerializeField]
    private GameObject messageWithConfirmButtonSet;

    [SerializeField]
    private TextMeshProUGUI messageText;

    [SerializeField]
    private Button singleConfirmButton;
    [SerializeField]
    private Button confirmButton;

    public void ShowMessageInterfaceWithConfirm(string message, UnityAction onConfirm)
    {
        popupManagement.PushPopup(interfacePopup);

        messageButtonSet.SetActive(false);
        messageWithConfirmButtonSet.SetActive(true);

        confirmButton.onClick.RemoveAllListeners();
        confirmButton.onClick.AddListener(onConfirm);

        messageText.text = message;
    }

    public void ShowMessageInterface(string message, UnityAction onConfirm = null)
    {
        popupManagement.PushPopup(interfacePopup);

        messageButtonSet.SetActive(true);
        messageWithConfirmButtonSet.SetActive(false);

        singleConfirmButton.onClick.RemoveAllListeners();
        if (onConfirm != null)
            singleConfirmButton.onClick.AddListener(onConfirm);

        messageText.text = message;
    }
}
