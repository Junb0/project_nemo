using System.Collections.Generic;
using UnityEngine;
using Zenject;
using System.Linq;
using System.Collections;

public class PvpTierExplainPopup : MonoBehaviour
{
    [SerializeField] private GameObject popup;


    [SerializeField] private Transform content;
    [Inject] private PvpRankSystem pvpRankSystem;

    [Inject]
    public void Construct()
    {
        ShowReward();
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
            foreach (var reward in tierData.rewardId)
            {
                itemArgs.Add(new ItemArgs(reward.Item1, reward.Item2));
            }
            rewardItem.GetComponent<PvpTierExplainElement>().Init(tierData);
        }
    }
}