using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Zenject;
using System.Linq;
using UniRx;
using TMPro;

public class DiaAttendanceEventUI : MonoBehaviour
{
    private DiaAttendanceEventSystem diaAttendanceEventSystem;
    [SerializeField] private DiaAttendanceEventUIElement[] uiElements;

    [SerializeField] private Button addStackButton;
    [SerializeField] private Button allClaimButton;

    [Inject] private PopupAgent popupAgent;

    [SerializeField] private TextMeshProUGUI stackText;

    public void Start()
    {
        addStackButton.onClick.AddListener(OnClickAddStackButton);
        allClaimButton.onClick.AddListener(OnAllClaim);
    }

    public void OnEnable()
    {
    }

    public void Init(DiaAttendanceEventSystem system)
    {
        diaAttendanceEventSystem = system;
        SetUI();
    }

    public void SetUI()
    {
        var datas = diaAttendanceEventSystem.GetAllData();
        for (int i = 0; i < uiElements.Length; i++)
        {
            if (i < datas.Count)
            {
                uiElements[i].gameObject.SetActive(true);
                uiElements[i].Init(datas[i]);
                uiElements[i].SetReceived(diaAttendanceEventSystem.IsReceived(datas[i].id));
                uiElements[i].SetActive(diaAttendanceEventSystem.IsActive(datas[i].id));
                uiElements[i].SetCanClaim(diaAttendanceEventSystem.IsCanClaim(datas[i].id));
            }
            else
            {
                uiElements[i].gameObject.SetActive(false);
            }
        }

        addStackButton.interactable = diaAttendanceEventSystem.IsCanAddStack();
        allClaimButton.interactable = diaAttendanceEventSystem.IsCanAllClaim();
        stackText.text = string.Format("{0}/{1}회", diaAttendanceEventSystem.GetAttendanceCount(), diaAttendanceEventSystem.GetCount());
    }

    public void OnAllClaim()
    {
        List<ItemArgs> itemArgs = diaAttendanceEventSystem.ClaimAll();
        
        ItemRewardPopup itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
        itemRewardPopup.SetReward(itemArgs);

        SetUI();
    }

    public void OnClickAddStackButton()
    {
        popupAgent.ShowYesOrNo("미완료된 출석을 하나 채우겠습니까?\n(다이아 " + DiaAttendanceEventSystem.FILL_STACK_COST.value + "개 소모)", () =>
        {
            if (diaAttendanceEventSystem.IsCanAddStack())
            {
                diaAttendanceEventSystem.AddStack();
                SetUI();
            }
        }, null);
    }
}
