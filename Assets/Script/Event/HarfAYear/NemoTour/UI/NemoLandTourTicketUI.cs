using UnityEngine;
using TMPro;
using System.Numerics;
using UniRx;
using Zenject;

public class NemoLandTourTicketUI : MonoBehaviour
{
    [Inject] private NemoLandTourSystem nemoLandTourSystem;
    [SerializeField] private TextMeshProUGUI ticketCountText;
    [SerializeField] private TextMeshProUGUI diceCountText;

    public void Start()
    {
        int ticketId = NemoLandTourSystem.TICKET_ID;
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();

        SetTicketCount();
        SetDiceCount();
        itemsDB.OnChangedItemValue.Subscribe((itemArgs) =>
        {
            if(itemArgs == ticketId)
            {
                SetTicketCount();
            }
        }).AddTo(this);

        nemoLandTourSystem.OnChangeDiceCount.Subscribe(_ =>
        {
            SetDiceCount();
        }).AddTo(this);
    }
    public void SetTicketCount()
    {
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        BigInteger itemCount = itemsDB.GetItem(NemoLandTourSystem.TICKET_ID).value;
        ticketCountText.text = itemCount.ToString();
    }

    public void SetDiceCount()
    {
        diceCountText.text = nemoLandTourSystem.GetDiceCount().ToString();
    }
}
