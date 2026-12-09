using System.Collections.Generic;
using UnityEngine;
using Zenject;
using System.Linq;
using System.Collections;

public class PvpTierRewardPopup : MonoBehaviour
{
    [SerializeField] private GameObject popup;


    [SerializeField] private Transform content;
    [Inject] private PvpRankSystem pvpRankSystem;
    [Inject] private DiContainer diContainer;

    [Inject]
    public void Construct()
    {
        ShowReward();
        Debug.Log("PvpTierRewardPopup Awake");
    }

    public void ShowReward()
    {
        PvpTierDatabase tierDatabase = DatabaseCenter.Get<PvpTierDatabase>();

        for(int i = content.childCount - 1; i >= 0; i--)
        {
            Destroy(content.GetChild(i).gameObject);
        }

        PvpTierData myTierData = pvpRankSystem.GetMyTierData();
        foreach (var tierData in tierDatabase.pvpTierDataDic.Values)
        {
            // Create a UI element for each tier reward
            var rewardItem = Instantiate(popup, content);
            List<ItemArgs> itemArgs = new List<ItemArgs>();
            int title = 0;
            foreach (var reward in tierData.rewardId)
            {
                if (reward.Item1 > 9999)
                {
                    title = reward.Item1 - 10000;
                }
                else
                {
                    itemArgs.Add(new ItemArgs(reward.Item1, reward.Item2));
                }
            }
            diContainer.Inject(rewardItem.GetComponent<PvpTierRewardElement>());
            rewardItem.GetComponent<PvpTierRewardElement>().Init(tierData, itemArgs, title, tierData.id);
        }
    }
}