using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class SMEventRoulletElement : MonoBehaviour
{
    [SerializeField] private ItemIconUI targetItemIcon;
    [SerializeField] private TextMeshProUGUI countText;
    [SerializeField] private GameObject dim;
    [SerializeField] private GameObject selectFrame;
    private SMEventRoulletSystem.RoulletData roulletData;
    public SMEventRoulletSystem.RoulletData RoulletData => roulletData;
    private SMEventRoulletSystem smEventRoulletSystem;
    private PopupAgent popupAgent;
    public void Init(int id, SMEventRoulletSystem smEventRoulletSystem, PopupAgent popupAgent)
    {
        this.smEventRoulletSystem = smEventRoulletSystem;
        roulletData = smEventRoulletSystem.GetRoulletData(id);
        targetItemIcon.SetItem(roulletData.item_id, roulletData.amount);
    
        this.popupAgent = popupAgent;

        SetUI();
    }

    public void SetUI()
    {
        bool isDone = smEventRoulletSystem.IsDone(roulletData.id);

        countText.text = string.Format("{0}/{1}", (roulletData.count - smEventRoulletSystem.GetRoulletGetCount(roulletData.id)), roulletData.count.ToString());

        dim.gameObject.SetActive(isDone);
    }

    public void SetActiveSelectFrame(bool isActive)
    {
        selectFrame.SetActive(isActive);
    }
}
