using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Zenject;

public class VillageBuildingTimeTicketPopup : MonoBehaviour
{
    [SerializeField] private Slider ticketSlider;

    [SerializeField] private TextMeshProUGUI leftTimeText;

    [SerializeField] private TextMeshProUGUI ticketCountText;
    [SerializeField] private ItemIconUI ticketIcon;
    [SerializeField] private Button addButton;
    [SerializeField] private Button disCountButton;
    [SerializeField] private Button useButton;

    [Inject] private PopupAgent popupAgent;

    private int buildingId = -1;
    private int useableTicketCount = 0;
    private int selectTicketCount = 0;

    private int haveTicketCount = 0;

    public void Start()
    {
        ticketSlider.onValueChanged.AddListener((float a) =>
        {
            SetSelect();
        });

        addButton.onClick.AddListener(OnClickAdd);
        disCountButton.onClick.AddListener(OnClickDisCount);
        useButton.onClick.AddListener(OnClickUseButton);

        ticketIcon.SetItem(new ItemArgs(44, 0));
    }

    public void SetBuildingId(int id)
    {
        buildingId = id;
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        haveTicketCount = (int)itemsDB.GetItem(44).value;
        UpdateTicket();

        ticketSlider.value = ticketSlider.maxValue;
        
    }

    public void SetSelect()
    {
        selectTicketCount = (int)ticketSlider.value;
        SetText();
    }

    public void OnClickAdd()
    {
        if((selectTicketCount + 1) < useableTicketCount)
        {
            selectTicketCount++;
            ticketSlider.value = selectTicketCount;
            SetText();
        }
    }

    public void OnClickDisCount()
    {
        if(selectTicketCount > 0)
        {
            selectTicketCount--;
            ticketSlider.value = selectTicketCount;
            SetText();
        }
    }

    public void SetText()
    {
        ticketCountText.text = $"{selectTicketCount} / {useableTicketCount}";

        useButton.interactable = selectTicketCount > 0;
    }


    public void Update()
    {
        if(buildingId == -1)
        {
            return;
        }

        UpdateTicket();

        SetText();
    }
    public void UpdateTicket()
    {
        VillageDB villageDB = DatabaseCenter.Get<VillageDB>();

        System.TimeSpan leftTime = villageDB.GetLeftTime(buildingId);
        leftTimeText.text = FormatTimeSpan(leftTime);

        useableTicketCount = Mathf.Min((int)leftTime.TotalMinutes + 1, haveTicketCount);
        ticketSlider.maxValue = useableTicketCount;

        if(leftTime.TotalSeconds <= 0)
        {
            popupAgent.ClosePopup();
        }
    }

    private string FormatTimeSpan(System.TimeSpan ts)
    {
        if (ts.TotalDays >= 1)
            return $"{(int)ts.TotalDays}일 {ts.Hours:D2}시간{ts.Minutes:D2}분{ts.Seconds:D2}초";
        return $"{ts.Hours:D2}시간{ts.Minutes:D2}분{ts.Seconds:D2}초";
    }

    public void OnClickUseButton()
    {
        if(buildingId == -1)
        {
            return;
        }

        VillageDB villageDB = DatabaseCenter.Get<VillageDB>();
        villageDB.UseTimeReduceItem(buildingId, new ItemArgs(44, selectTicketCount));

        popupAgent.ClosePopup();
    }
}
