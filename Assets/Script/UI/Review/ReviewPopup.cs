using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using UniRx;
using System.Text.RegularExpressions;
using BackEnd;
using Zenject;
using System;
public class ReviewPopup : MonoBehaviour
{
    [Inject] private PopupAgent popupAgent;
    [SerializeField] private String playStoreURL = "https://play.google.com/store/apps/details?id=com.dipper.namokiugi";
    [SerializeField] private string appstoreURL = "https://apps.apple.com/app/id6748607768";

    private void Start()
    {

    }
    public void YesButton()
    {
        #if UNITY_IOS
        Application.OpenURL(appstoreURL);
        #else
        Application.OpenURL(playStoreURL);
        #endif
        popupAgent.ClosePopup();
    }
    public void NoButton()
    {
        popupAgent.ClosePopup();
    }
}