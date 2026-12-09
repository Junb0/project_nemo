using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class PopupManagement : MonoBehaviour
{
    public class PopupObject
    {
        public GameObject popup;
        public bool isActiveButton;
        public bool isActiveBackSpace;
    }
    [SerializeField]
    private UnityEvent eventEscape;

    protected Stack<PopupObject> popupStack;
    protected Queue<PopupObject> popupQueue;

    [SerializeField] protected Transform parent;

    private void Awake()
    {
        popupStack = new Stack<PopupObject>();
        popupQueue = new Queue<PopupObject>();
    }

    private void Update()
    {
        if(popupStack.Count > 0 && popupStack.Peek().isActiveBackSpace)
        {
            if (Input.GetKeyDown(KeyCode.Escape))
                ClosePopup();
        }
    }

    public virtual void PushPopup(GameObject popup, bool isActiveButton = true, bool isActiveBackSpace = true)
    {
        // if the popup is already active, do nothing
        // if (popup.activeSelf)
        //     return;
        Debug.Log("PUshPopup" + popup.gameObject.name);
        PopupObject popupObject = new PopupObject();
        popupObject.popup = popup;
        popupObject.isActiveButton = isActiveButton;
        popupObject.isActiveBackSpace = isActiveBackSpace;
        popupObject.popup.SetActive(true);
        popupStack.Push(popupObject);

        popup.transform.SetParent(parent, false);
        popup.transform.SetAsLastSibling();
    }

    public void PushPopupQueued(GameObject popup, bool isActiveButton = true, bool isActiveBackSpace = true)
    {
        PopupObject popupObject = new PopupObject();
        popupObject.popup = popup;
        popupObject.isActiveButton = isActiveButton;
        popupObject.isActiveBackSpace = isActiveBackSpace;

        if (popupStack.Count > 0)
            popupQueue.Enqueue(popupObject);
        else
            PushPopup(popup, isActiveButton, isActiveBackSpace);
    }

    public virtual void ClosePopup()
    {
        if (popupStack.Count > 0)
        {
            PopupObject popup = popupStack.Pop();

            if(popup != null)
                popup.popup.SetActive(false);

            if (popupStack.Count == 0 && popupQueue.Count > 0)
            {
                PopupObject popupQueued = popupQueue.Dequeue();
                PushPopup(popupQueued.popup, popupQueued.isActiveButton, popupQueued.isActiveBackSpace);
            }
        }
        else
            eventEscape.Invoke();
    }

    public bool IsNothingPopup()
    {
        return popupStack.Count == 0 && popupQueue.Count == 0;
    }
}
