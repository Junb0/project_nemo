using BackEnd;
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
    {
#if UNITY_IOS
        appleLogin.Login((isSuccess, token) => AppleLoginCallback(isSuccess, token));
#endif
    }

    public void AppleLoginCallback(bool isSuccess, string token)
    {
        if (isSuccess)
        {
            StartAppleLogin(token);
        }
        else
        {
            YesOrNoPopup yesOrNoPopup = popupAgent.ShowYesOrNo("애플 로그인에 실패하였습니다.\n", null, null);
            yesOrNoPopup.SetNoButtonActive(false);
        }
    }

    public void StartAppleLogin(string token)
    {

        // TheBackend.ToolKit.GoogleLogin.Android.GoogleLogin(true, GoogleLoginCallback);
        BackendReturnObject bro = Backend.BMember.ChangeCustomToFederation(token, FederationType.Apple);
        if(bro.IsSuccess())
        {
            YesOrNoPopup yesOrNoPopup = popupAgent.ShowYesOrNo("계정 연동에 성공하였습니다.\n게임을 재시작 해주세요.", () => 
            {
                // Handle success (e.g., show a message to the user)
                Debug.Log("Guest account successfully changed to Google account.");
                
                Application.Quit();
            }, null);

            yesOrNoPopup.SetNoButtonActive(false);
        }
        else
        {
            YesOrNoPopup yesOrNoPopup = popupAgent.ShowYesOrNo("계정 연동에 실패하였습니다.\n이미 등록된 계정인지 확인하여 주세요.", null, null);

            yesOrNoPopup.SetNoButtonActive(false);
        }
    }
}
