using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Zenject;
using BackEnd;

public class CouponButton : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI buttonText;
    [Inject] private PopupAgent popupAgent;

    private void Start()
    {
        #if UNITY_ANDROID
        buttonText.text = "쿠폰";
        #elif UNITY_IOS
        buttonText.text = "웹 쿠폰";
        #else
        buttonText.text = "쿠폰";
        #endif
    }

    public void OnClick()
    {
        #if UNITY_ANDROID
        popupAgent.PushPopup("Popup/CouponPopup");
        #elif UNITY_IOS
        string url = "https://storage.thebackend.io/1ea3f14d34e89530ea88b3245bc82dc17d5f52ce1554049f19fce9219a847cfce18bb88918cdfe92e761b8b9a3bdd68565c5513c1dd200ae9e080da6ec80a0b8123e6d2d2533d04ee09c7141/coupon.html?lng=ko";
        url += $"&uid={Backend.UID}";
        Application.OpenURL(url);
        #else
        popupAgent.PushPopup("Popup/CouponPopup");
        #endif
    }
}
