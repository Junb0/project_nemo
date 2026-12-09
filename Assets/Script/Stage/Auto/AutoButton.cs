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
            toastMessage.DoMessage("1-3 스테이지 클리어 후 이용할 수 있습니다.");
            return;
        }
#endif
        AutoSystem.GetAutoIngameSystem().OnOffAuto();
        OnAuto(AutoSystem.IsAuto());
    }   

}