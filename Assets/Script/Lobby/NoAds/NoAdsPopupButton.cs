using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;
using UniRx;

public class NoAdsPopupButton : MonoBehaviour
{
    // [Inject] private NoAdsSystem noAdsSystem;
    // public void Start()
    // {
    //     AdsDB adsDB = DatabaseCenter.Get<AdsDB>();
    //     adsDB.OnActiveNoAds.Subscribe(_ =>
    //     {
    //         gameObject.SetActive(false);
    //     }).AddTo(this);
    // }

    // public void OnEnable()
    // {
    //     if(noAdsSystem != null)
    //     {
    //         if (noAdsSystem.IsNoAds())
    //         {
    //             gameObject.SetActive(false);
    //         }
    //     }
    // }
}
