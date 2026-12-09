using UnityEngine;
using UniRx;

public class NoAdsDirectObject : MonoBehaviour
{
    public void Start()
    {
        AdsDB adsDB = DatabaseCenter.Get<AdsDB>();
        if(adsDB.IsNoAds())
        {
            gameObject.SetActive(false);
        }
        adsDB.OnActiveNoAds.Subscribe(isNoAds => {
            gameObject.SetActive(false);
        }).AddTo(this);
    }
}
