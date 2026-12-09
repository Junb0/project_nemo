using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.Events;
public class MessagePopup : MonoBehaviour
{
    [SerializeField]
    private TMP_Text message;
    [SerializeField]
    private UnityEngine.UI.Button closeButton;

    private UnityAction onCloseAction;
    public void SetMessage(string msg, UnityAction onClose = null)
    {
        onCloseAction = onClose;
        if (onClose != null)
        {
            //GetComponentInChildren<UnityEngine.UI.Button>().onClick.RemoveAllListeners();
            //GetComponentInChildren<UnityEngine.UI.Button>().onClick.AddListener(onClose);
        }
        message.text = msg;
    }
   private void OnDisable() {
        if (onCloseAction != null)
        {
            onCloseAction.Invoke();
            onCloseAction = null;
        }
    }
}
