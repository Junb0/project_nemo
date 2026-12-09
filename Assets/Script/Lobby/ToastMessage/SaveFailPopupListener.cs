using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using UniRx;
using Zenject;


public class SaveFailPopupListener : IDisposable
{
    private CompositeDisposable disposables = new CompositeDisposable();
    private bool isActivePopup = false; 

    private int failCount = 0;
    public SaveFailPopupListener()
    {
        disposables.Add(SaveDataManager.Instance.OnSaveFailed.Subscribe(_ =>
        {
            if(isActivePopup)
            {
                return;
            }
            ++failCount;

            if(failCount > 3)
            {
                NemoQuickPopup.Instance.SetActiveSaveFailingCanvas(true);
                isActivePopup = true;
            }
        }));

        disposables.Add(SaveDataManager.Instance.OnSaveSuccess
            .Where(_ => { return isActivePopup; }).Subscribe(_ =>
        {
            failCount = 0;
            NemoQuickPopup.Instance.SetActiveSaveFailingCanvas(false);
            isActivePopup = false;
        }));


        disposables.Add(SaveDataManager.Instance.GetPlayerDataManager().OnSaveTimeoutStart.Subscribe(_ =>
        {
            NemoQuickPopup.Instance.SetActiveInternetFailingCanvas(true);
        }));

        disposables.Add(SaveDataManager.Instance.GetPlayerDataManager().OnSaveTimeoutEnd.Subscribe(_ =>
        {
            NemoQuickPopup.Instance.SetActiveInternetFailingCanvas(false);
        }));
    }

    public void Dispose()
    {
        disposables.Clear();
    }
}
