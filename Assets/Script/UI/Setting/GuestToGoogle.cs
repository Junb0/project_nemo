using BackEnd;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class GuestToGoogle : MonoBehaviour
{
    [Inject] private PopupAgent popupAgent;
    public void OnClick()
    {
#if UNITY_IOS
        TheBackend.ToolKit.GoogleLogin.iOS.GoogleLoginCallback loginCallback
            = new TheBackend.ToolKit.GoogleLogin.iOS.GoogleLoginCallback(GoogleLoginCallback);

        TheBackend.ToolKit.GoogleLogin.iOS.GoogleLogin(loginCallback);
        #else

        TheBackend.ToolKit.GoogleLogin.Android.GoogleSignOut(true, null);
        TheBackend.ToolKit.GoogleLogin.Android.GoogleLogin(true, 
        (bool isSuccess, string errorMessage, string token) => GoogleLoginCallback(isSuccess, errorMessage, token));
        #endif
    }

    public void GoogleLoginCallback(bool isSuccess, string errorMessage, string token)
    {
        if (isSuccess)
        {
            StartGoogleLogin(token);
        }
        else
        {
            YesOrNoPopup yesOrNoPopup = popupAgent.ShowYesOrNo("구글 로그인에 실패하였습니다.\n" + errorMessage, null, null);
            yesOrNoPopup.SetNoButtonActive(false);
        }
    }
    
    public void StartGoogleLogin(string token)
    {

        // TheBackend.ToolKit.GoogleLogin.Android.GoogleLogin(true, GoogleLoginCallback);
        BackendReturnObject bro = Backend.BMember.ChangeCustomToFederation(token, FederationType.Google);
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
