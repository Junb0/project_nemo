using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DeckSetButton : MonoBehaviour
{
    Button button;
    public void Awake()
    {        
        button = GetComponent<Button>();
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() =>{
            GetComponent<PopupAgent>().PushPopup(GameObject.Find("Popup Menu").transform.Find("Popup Menu Deck Formation").gameObject);
            });
    }
    public void OnEnable()
    {
        button = GetComponent<Button>();
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() =>{
            GetComponent<PopupAgent>().PushPopup(GameObject.Find("Popup Menu").transform.Find("Popup Menu Deck Formation").gameObject);
            });
    }
}
