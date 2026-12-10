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
        if(stageDB.GetLastClearStageData().world == 1 && stageDB.GetLastClearStageData().stage < 3)
        {
            toastMessage.DoMessage(SteamText.T("stage.AutoButton.1"));
            return;
        }
#endif
        AutoSystem.GetAutoIngameSystem().OnOffAuto();
        OnAuto(AutoSystem.IsAuto());
    }   

}