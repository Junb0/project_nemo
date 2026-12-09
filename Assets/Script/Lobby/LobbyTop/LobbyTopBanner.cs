using UnityEngine;
using DG.Tweening;

public class LobbyTopBanner : MonoBehaviour
{
    [SerializeField] private GameObject bannerObject;

    private bool isOpen = true;

    public void OnToggle()
    {
        isOpen = !isOpen;
        if(isOpen)
        {
            bannerObject.transform.DOScaleX(1, 0.1f).SetEase(Ease.OutCirc);
        }
        else
        {
            bannerObject.transform.DOScaleX(0, 0.1f).SetEase(Ease.OutCirc);
        }
    }
}
