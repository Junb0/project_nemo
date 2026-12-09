using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class AnotherWorldStageLockButton : MonoBehaviour
{
    [Inject] private AnotherWorldEventSystem anotherWorldEventSystem;
    [Inject] private ToastMessage toastMessage;
    private AnotherWorldStageSystem stageSystem;

    [SerializeField] private Button lockButton;
    [SerializeField] private GameObject lockObj;
   
    [SerializeField] private int openStage;
    public void Start()
    {
        stageSystem = anotherWorldEventSystem.StageSystem;

        lockButton.onClick.AddListener(OnClickLockButton);
        lockButton.gameObject.SetActive(IsLocked());
    }

    public bool IsLocked()
    {
        return stageSystem.GetLastClearStage() < openStage;
    }

    public void OnClickLockButton()
    {
        if (IsLocked())
        {
            toastMessage.DoMessage("어나더 월드 " + openStage + " 스테이지 클리어 시 오픈됩니다.");
        }
    }
}
