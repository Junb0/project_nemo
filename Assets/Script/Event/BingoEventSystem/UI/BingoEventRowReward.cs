using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BingoEventRowReward : MonoBehaviour
{
    [SerializeField] private ItemIconUI rewardIcon;
    
    [SerializeField] private GameObject claimedObject;
    public void SetData(ItemArgs args)
    {
        rewardIcon.SetItem(args);
    }

    public void SetClaimed(bool isClaimed)
    {
        claimedObject.SetActive(isClaimed);
    }
}
