using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using UnityEngine.SceneManagement;
using Zenject;
using UniRx;

public class AutoButton : MonoBehaviour
{
   [Inject] private ToastMessage toastMessage;
    [SerializeField] private Button autoButton;
    [SerializeField] private Animator autoAnimator;


    private void Start()
    {
        if(NormalStageSystem.STAGE_RULE.UseAutoButton)
        {
        }
        else
        {
            autoButton.gameObject.SetActive(false);
        }
        OnAuto(AutoSystem.IsAuto());
    }

    private void OnAuto(bool isAuto)
    {
        if (isAuto)
        {
            autoAnimator.SetBool("toggle", true);
        }
        else
        {
            autoAnimator.SetBool("toggle", false);
        }
    }
    public void OnOffAuto()
    {
        StageDB stageDB = DatabaseCenter.Get<StageDB>();
#if UNITY_EDITOR
        //없음
#else
        // 스팀판에는 "1-3 스테이지"가 없다. 처음부터 쓸 수 있다.
        if(!SteamMode.Enabled && stageDB.GetLastClearStageData().world == 1 && stageDB.GetLastClearStageData().stage < 3)
        {
            toastMessage.DoMessage(SteamText.T("stage.AutoButton.1"));
            return;
        }
#endif
        AutoSystem.GetAutoIngameSystem().OnOffAuto();
        OnAuto(AutoSystem.IsAuto());
    }   

}