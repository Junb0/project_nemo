using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PackagePopup : MonoBehaviour
{
    protected IIAPPurchase purchase;
    [SerializeField] protected PopupAgent popupAgent;
    public virtual void Open(IIAPPurchase purchase)
    {
        this.purchase = purchase;
        gameObject.SetActive(true);
    }

    public virtual void OnClickPurchase()
    {
        purchase.OnPurchase();
        Close();
    }

    public virtual void Close()
    {
        popupAgent.ClosePopup();
    }
}
