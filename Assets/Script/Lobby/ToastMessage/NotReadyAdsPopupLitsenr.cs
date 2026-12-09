using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using UniRx;
using Zenject;

public class NotReadyAdsPopupLitsenr : IDisposable
{
    private CompositeDisposable disposables = new CompositeDisposable();
    public NotReadyAdsPopupLitsenr(PopupAgent popupAgent)
    {
        disposables.Add(AdjustManager.Instance.OnNotReadyAdsOnTryAds.Subscribe(_ =>
        {
            if (popupAgent != null)
            {
                popupAgent.ShowMessage("광고가 준비되지 않았습니다\n" +"잠시 후 다시 시도해주세요.");
            }
        }));
    }

    public void Dispose()
    {
        disposables.Clear();
    }
}
