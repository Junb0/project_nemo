using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using Zenject;

public class AppPauseCheck : MonoBehaviour
{
    [Inject] private BackEndCoherencyChecker backEndCoherencyChecker;
    [SerializeField] private string appstoreURL = "itms-apps://itunes.apple.com/app/idYOUR_APP_ID";
    [SerializeField] private string playstoreURL = "market://details?id=YOUR_APP_ID";

    private bool isCanReCheckInternet = true;
    private float internetCheckCounter = 5f;

    public void OnApplicationPause(bool isPause)
    {
        if(backEndCoherencyChecker == null)
        {
            return;
        }
        if (isPause)
        {
            // 백그라운드에서 앱이 종료되면 마지막 진행이 사라지므로, 멈추기 전에 바로 저장한다(decisions.md 16).
            SaveDataManager.Instance.SaveNow();
            SaveDataManager.Instance.SetPause(true);
            // NemoQuickPopup.Instance.SetActivePauseLoadingCanvas(true);
        }
        else
        {
            SaveDataManager.Instance.SetPause(true);

            if(!backEndCoherencyChecker.CheckServerState())
            {
                NemoQuickPopup.Instance.SetActivePauseLoadingCanvas(true);
                NemoQuickPopup.Instance.SetActiveYesOrNoPopup("서버 접속이 원활하지 않습니다.\n잠시 후 다시 접속해주세요.", () =>
                {
                    Application.Quit();
                }).SetNoButtonActive(false);
                return;
            }

            if(backEndCoherencyChecker.CheckVersion())
            {
                BackEndManager.Instance.LoadTime();
                SaveDataManager.Instance.SetPause(false);
                NemoQuickPopup.Instance.SetActivePauseLoadingCanvas(false);
            }
            else
            {
                NemoQuickPopup.Instance.SetActivePauseLoadingCanvas(true);
                NemoQuickPopup.Instance.SetActiveYesOrNoPopup("새로운 버전이 출시되었습니다.", () =>
                {
                    #if UNITY_ANDROID
                    Application.OpenURL(playstoreURL);
                    #elif UNITY_IOS
                    Application.OpenURL(appstoreURL);
                    #endif
                }).SetNoButtonActive(false);
            }

        }
    }
}
