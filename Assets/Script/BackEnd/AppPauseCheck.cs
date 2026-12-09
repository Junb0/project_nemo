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

    // PC는 창을 닫을 때 OnApplicationPause가 오지 않는다. 로컬 저장은 동기라 종료 직전에 바로 쓴다.
    private void OnApplicationQuit()
    {
        SaveDataManager.Instance?.SaveNow();
    }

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
            // 스팀판은 오프라인이라 서버 상태·버전 확인 없이 시간만 다시 맞추고 저장을 푼다(docs/steam/PLAN.md 1-2).
            BackEndManager.Instance.LoadTime();
            SaveDataManager.Instance.SetPause(false);
            NemoQuickPopup.Instance.SetActivePauseLoadingCanvas(false);
        }
    }
}
