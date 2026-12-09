using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;

public class BackEndSaveWaiter
{
    private static BackEndSaveWaiter instance;
    public static BackEndSaveWaiter Instance
    {
        get
        {
            return instance;
        }
    }
    private List<System.Action> callList = new List<System.Action>();

    private SaveDataManager saveDataManager;

    public BackEndSaveWaiter(SaveDataManager saveDataManager)
    {
        instance = this;
        this.saveDataManager = saveDataManager;

        saveDataManager.RemoteSaveDataSaver.OnSaveSuccess.Subscribe(_ => SaveComplete());
    }

    public void WaitCall(System.Action call, bool isShowWaitCanvas = true)
    {
        callList.Add(call);
        NemoQuickPopup.Instance.SetActiveSaveWaitingCanvas(isShowWaitCanvas);
    }

    public void SaveComplete()
    {
        foreach(var call in callList)
        {
            call?.Invoke();
        }
        callList.Clear();
        NemoQuickPopup.Instance.SetActiveSaveWaitingCanvas(false);
    }
}
