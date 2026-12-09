using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using Zenject;

public class PopupAgent : MonoBehaviour
{
    private PopupManagement management;
    public PopupManagement Management
    {
        get { return management; }
    }
    [SerializeField] private bool isFindManagementInGeneral = false;

    private static Dictionary<string, GameObject> popupCache = new Dictionary<string, GameObject>();

    private DiContainer container;

    private void Awake()
    {
        if (isFindManagementInGeneral)
        {
            management = GameObject.FindObjectOfType<PopupManagement>();
        }
        else
        {
            management = GetComponentInParent<PopupManagement>();
        }
    }


    public void Start()
    {
        SceneContext[] sceneContexts = FindObjectsOfType<SceneContext>();

        for (int i = 0; i < sceneContexts.Length; ++i)
        {
            if (sceneContexts[i].ContractNames.First() == "Lobby")
            {
                container = sceneContexts[i].Container;
                break;
            }
            if (sceneContexts[i].ContractNames.First() == "Stage")
            {
                container = sceneContexts[i].Container;
                break;
            }
        }
    }

    public void PushPopup(GameObject popup, bool isActiveButton, bool isActiveBackSpace = true)
    {
        management.PushPopup(popup, isActiveButton, isActiveBackSpace);
    }

    public void PushPopup(GameObject popup)
    {
        management.PushPopup(popup, true);
    }

    // Only Button Click Event
    public void PushPopupAddress(string addressable)
    {
        PushPopup(addressable);
    }

    public GameObject PushPopupPrefab(GameObject gameObject)
    {
        GameObject popup = Instantiate(gameObject, management.transform);
        if (container != null) container.InjectGameObject(popup);
        PushPopup(popup);

        return popup;
    }

    public T PushPopupPrefab<T>(T prefab) where T : MonoBehaviour
    {
        GameObject popup = PushPopupPrefab(prefab.gameObject);
        return popup.GetComponent<T>();
    }

    public void PushPopupPrefabButton(GameObject gameObject)
    {
        PushPopupPrefab(gameObject);
    }

    public GameObject PushPopup(string addressable, bool isActiveButton = true, bool isActiveBackSpace = true)
    {
        if (popupCache.ContainsKey(addressable))
        {
            if (popupCache[addressable] != null)
            {
                PushPopup(popupCache[addressable], isActiveButton, isActiveBackSpace);
                return popupCache[addressable];
            }
            else
            {
                popupCache.Remove(addressable);
            }
        }

        GameObject parent = null;
        parent = GameObject.Find("Popup Menu");
        GameObject gameObject = AddressableLoader.Load<GameObject>(addressable);
        Debug.Log("Load Popup : " + addressable + " / " + gameObject);
        GameObject instanceObject = Instantiate(gameObject, parent == null ? management.transform : parent.transform);
        if (container != null) container.InjectGameObject(instanceObject);
        popupCache.Add(addressable, instanceObject);
        PushPopup(instanceObject, isActiveButton, isActiveBackSpace);

        return instanceObject;
    }

    public void PushPopupQueued(GameObject popup)
    {
        management.PushPopupQueued(popup);
    }

    public void ClosePopup()
    {
        management.ClosePopup();
    }

    public void ShowMessage(string message, UnityAction onClose = null)

    {
        var obj = PushPopup("Popup/Message");
        obj.GetComponent<MessagePopup>().SetMessage(message, onClose);

    }
    public YesOrNoPopup ShowYesOrNo(string message, UnityAction yes, UnityAction no)
    {
        var obj = PushPopup("Popup/YesOrNo");
        YesOrNoPopup popup = obj.GetComponent<YesOrNoPopup>();
        popup.Init(yes, no, message);
        return popup;
    }
    public InputPopup ShowInput(string message, UnityAction<string> yes)
    {
        var obj = PushPopup("Popup/InputPopup");
        InputPopup popup = obj.GetComponent<InputPopup>();
        popup.Init(yes, message);
        return popup;
    }
    
}
