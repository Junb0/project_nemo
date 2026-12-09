using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class GuestToApple : MonoBehaviour
{
    [SerializeField] private AppleLogin appleLogin;
    [Inject] private PopupAgent popupAgent;
    public void Start()
    {
        Debug.Log("INJECT " + popupAgent.name);
    }
    public void OnClick()
    { }


}
