using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Zenject;
using System.Linq;
using UniRx;

public class MemberShipPopup : MonoBehaviour
{
    [Inject] private MemberShipSystem memberShipSystem;
    [Inject] private PopupAgent popupAgent;
    [SerializeField] private ItemIconUI[] dailyRewardIcons;
    [SerializeField] private Button dailyClaimButton;

    public void Start()
    {
        memberShipSystem.MemberShips.Select(x => x.OnActiveMemberShip)
            .Merge()
            .Subscribe(_ => RestoreDailyButton())
            .AddTo(this);
        memberShipSystem.MemberShips.Select(x => x.OnClaimDailyReward)
            .Merge()
            .Subscribe(_ => RestoreDailyButton())
            .AddTo(this);

        RestoreDailyButton();
    }

    public void OnClaimAll()
    {
        List<ItemArgs> memberShipsRewards = memberShipSystem.ClaimAllDailyRewards();
        
        ItemRewardPopup itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
        itemRewardPopup.SetReward(memberShipsRewards);
    }

    public void RestoreDailyButton()
    {
        dailyClaimButton.interactable = memberShipSystem.IsCanAllClaimDailyReward();

        List<ItemArgs> itemArgs = memberShipSystem.GetViewClaimAllDailyRewards();

        for (int i = 0; i < dailyRewardIcons.Length; ++i)
        {
            if (i < itemArgs.Count)
            {
                dailyRewardIcons[i].gameObject.SetActive(true);
                dailyRewardIcons[i].SetItem(itemArgs[i]);
            }
            else
            {
                dailyRewardIcons[i].gameObject.SetActive(false);
            }
        }
    }
}
