using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;
using UniRx;
using UnityEngine.UI;
using TMPro;

public class NemoLevelSuccessionUI : MonoBehaviour
{
    private NemoLevelSuccessionDB successionDB;
    private UserNemoDB userNemoDB;

    [SerializeField] private NemoIcon[] top5Nemos;
    [SerializeField] private NemoLevelSuccessionSlot slotPrefab;
    [SerializeField] private NemoLevelSuccessionSlot vipSlotPrefab;

    [SerializeField] private Transform slotParent;
    [Inject] private PopupAgent popupAgent;
    [Inject] private MemberShipSystem memberShipSystem;

    [SerializeField] private Button memberShipButton;
    [SerializeField] private TextMeshProUGUI memberShipText;

    private List<NemoLevelSuccessionSlot> slots = new List<NemoLevelSuccessionSlot>();
    private List<NemoLevelSuccessionSlot> vipSlot = new List<NemoLevelSuccessionSlot>();
    private List<NemoLevelSlotVIPLock> vipSlotLock = new List<NemoLevelSlotVIPLock>();
    private void Start()
    {
        successionDB = DatabaseCenter.Get<NemoLevelSuccessionDB>();
        userNemoDB = DatabaseCenter.Get<UserNemoDB>();

        for (int i = 0; i < NemoLevelSuccessionDB.MAX_SLOT_COUNT; i++)
        {
            var slot = ObjectPool.Spawn(slotPrefab, slotParent);
            slot.transform.localScale = Vector3.one;
            slot.SetSlot(successionDB.GetSuccessionSlot(i), popupAgent);
            slots.Add(slot);
        }

        for(int i = 0; i < 2; ++i)
        {
            var slot = ObjectPool.Spawn(vipSlotPrefab, slotParent);
            slot.transform.localScale = Vector3.one;
            slot.SetSlot(successionDB.GetSuccessionSlotVIP(i), popupAgent);
            vipSlot.Add(slot);

            vipSlotLock.Add(slot.GetComponent<NemoLevelSlotVIPLock>());
        }

        UpdateTop5Nemos();
        UpdateVIP();

        MemberShip vip = memberShipSystem.GetMemberShip(MemberShipType.VIP);
        vip.OnActiveMemberShip
            .Subscribe(_ => UpdateVIP())
            .AddTo(this);
    }

    public void UpdateVIP()
    {
        MemberShip vip = memberShipSystem.GetMemberShip(MemberShipType.VIP);
        for (int i = 0; i < vipSlotLock.Count; i++)
        {
            if (vip != null && vip.IsActive())
            {
                vipSlotLock[i].SetLock(false);
            }
            else
            {
                vipSlotLock[i].SetLock(true);
            }
        }
        SetMemberShipText();
    }

    public void OnEnable()
    {
        successionDB = DatabaseCenter.Get<NemoLevelSuccessionDB>();
        userNemoDB = DatabaseCenter.Get<UserNemoDB>();

        UpdateTop5Nemos();
    }

    private void UpdateTop5Nemos()
    {
        var top5 = successionDB.GetHighestNemoList(5);
        for (int i = 0; i < top5Nemos.Length; i++)
        {
            if (i < top5.Length)
            {
                top5Nemos[i].SetId(top5[i]);
            }
            else
            {
                top5Nemos[i].SetId(0); // 빈 슬롯 처리
            }
        }
    }

    public void OnOpenMemberShip()
    {
        popupAgent.PushPopup("Popup/MemberShip");
    }

    public void SetMemberShipText()
    {
        MemberShip vip = memberShipSystem.GetMemberShip(MemberShipType.VIP);
        if (vip != null && vip.IsActive())
        {
            memberShipText.text = "VIP 활성화!\n전용슬롯 +2";
            memberShipButton.interactable = false;
        }
        else
        {
            memberShipText.text = "VIP 활성화 하기\n전용슬롯 +2";
            memberShipButton.interactable = true;
        }
    }
}
