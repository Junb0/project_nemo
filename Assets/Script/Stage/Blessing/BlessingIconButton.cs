using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class BlessingIconButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    private BlessingObj popup;
    [SerializeField] private PopupAgent popupAgent;

    private int id;

    public void SetId(int id)
    {
        this.id = id;
    }

    public BlessingObj GetPopup()
    {
        GameObject G = popupAgent.PushPopup("UI/StageBlessingPopup");
        popup = G.GetComponent<BlessingObj>();
        return popup;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if(id < 100)
            return;
        
        BlessingInfoDB blessingDB = DatabaseCenter.Get<BlessingInfoDB>();
        BlessingInfoDB.Blessing blessing = blessingDB.BlessingDic[id];
        GetPopup().SetBlessing(blessing);

    }

    public void OnPointerUp(PointerEventData eventData)
    {
    }
}
