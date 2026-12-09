using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;
using Zenject;

public class MainProgressButton : MonoBehaviour
{
    [SerializeField] private Button lockButton;
    [SerializeField] private GameObject[] lockObject;
    [SerializeField] private GameObject[] unlockObject;
    [SerializeField] private int openWorld;
    [SerializeField] private int openStage;

    [SerializeField] private Button button;
    [Inject] private ToastMessage toastMessage;

    public void Start()
    {
        // MainProgressDB mainProgressDB = DatabaseCenter.Get<MainProgressDB>();
        // mainProgressDB.OnUnlockMainProgress.Subscribe(id =>
        // {
        //     if(id >= openId)
        //     {
        //         SetLock(false);
        //     }
        // }).AddTo(this);

        StageDB stageDB = DatabaseCenter.Get<StageDB>();
        var lastClearStage = stageDB.GetLastClearStageData();

        stageDB.OnLastClearStageChanged.Subscribe(_ =>
        {
            lastClearStage = stageDB.GetLastClearStageData();

            if(lastClearStage.world > openWorld)
            {
                SetLock(false);
            }
            else if(lastClearStage.world == openWorld && lastClearStage.stage >= openStage)
            {
                SetLock(false);
            }
            else
            {
                SetLock(true);
            }
        }).AddTo(this);

        if(lastClearStage.world > openWorld)
        {
            SetLock(false);
        }
        else if(lastClearStage.world == openWorld && lastClearStage.stage >= openStage)
        {
            SetLock(false);
        }
        else
        {
            SetLock(true);
        }

        // SetLock(mainProgressDB.MainProgress < openId);
    }   

    public void SetLock(bool isLock)
    {
        lockButton.enabled = !isLock;
        foreach (var item in lockObject)
        {
            item.SetActive(isLock);
        }

        foreach (var item in unlockObject)
        {
            item.SetActive(!isLock);
        }

        button.enabled = isLock;
    }

    public void SpawnToast()
    {
        toastMessage.DoMessage($"[{openWorld} - {openStage}] 클리어 시 잠금 해제됩니다.");
    }
}
