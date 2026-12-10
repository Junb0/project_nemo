using UnityEngine;
using UnityEngine.UI;
using Zenject;
using TMPro;
using System.Collections.Generic;

public class CouponUI : MonoBehaviour
{
    [SerializeField] private TMP_InputField couponInputField;
    [SerializeField] private Button confirmButton;
    [Inject] private PopupAgent popupAgent;

    private void Start()
    {
        confirmButton.onClick.AddListener(OnConfirm);
    }
    public void OnConfirm()
    { }
}