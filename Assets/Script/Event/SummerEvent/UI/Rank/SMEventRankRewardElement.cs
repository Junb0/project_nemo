using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SMEventRankRewardElement : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI rankText;
    [SerializeField] private ItemIconUI[] rewardItemIcons;
    [SerializeField] private PlayerTitlePanel playerTitleObj;

    public void Init(string rank, List<ItemArgs> rewards, int rewardTitle)
    {
        rankText.text = rank;

        for (int i = 0; i < rewardItemIcons.Length; i++)
        {
            if (i < rewards.Count)
            {
                rewardItemIcons[i].SetItem(rewards[i]);
            }
            else
            {
                rewardItemIcons[i].gameObject.SetActive(false);
            }
        }

        playerTitleObj.gameObject.SetActive(rewardTitle > 0);
        if (rewardTitle > 0)
        {
            playerTitleObj.SetTitle(rewardTitle);
        }
    }
}
