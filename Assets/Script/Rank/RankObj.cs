using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Zenject;

interface IRankPanelAdd
{
    void Invoke(PlayerFriendDB.PlayerFriendData playerFriendData);
}
public class RankPanelAdd : MonoBehaviour, IRankPanelAdd
{
    public virtual void Invoke(PlayerFriendDB.PlayerFriendData playerFriendData)
    {
    }
}
public class RankObj : UserPanel
{
    [SerializeField] private TMP_Text rank;
    [SerializeField] private TMP_Text score;
    [SerializeField] private TMP_Text guildRank_;
    [SerializeField] private TMP_Text guildName;
    [SerializeField] private Image RankPanel;
    [SerializeField] private Image RankIcon;
    [SerializeField] private PlayerTitlePanel titleImage;
    [SerializeField] private RankPanelAdd[] rankPanelPlus;
    [SerializeField] private PvpTierUI pvpTierUI;
    [Inject] private PvpRankSystem pvpRankSystem;
    public void Init(PlayerFriendDB.PlayerFriendData playerFriendData, int stageRank, int score, int guildRank, string guildName)
    {
        base.Init(playerFriendData);
        this.rank.text = stageRank.ToString() + "위";
        this.score.text = ((score / 100 + 1)) + "-" + ((score % 100 + 1) - 1);
        this.guildRank_.text = guildRank.ToString() + "위";
        this.guildName.text = guildName;


        RankIcon.gameObject.SetActive(true);
        if (stageRank == 1)
        {
            RankPanel.sprite = AddressableLoader.GetSprite("Rank/Panel/Gold");
            RankIcon.sprite = AddressableLoader.GetSprite("Rank/Crown/Gold");
        }
        else if (stageRank == 2)
        {
            RankPanel.sprite = AddressableLoader.GetSprite("Rank/Panel/Silver");
            RankIcon.sprite = AddressableLoader.GetSprite("Rank/Crown/Silver");
        }
        else if (stageRank == 3)
        {
            RankPanel.sprite = AddressableLoader.GetSprite("Rank/Panel/Copper");
            RankIcon.sprite = AddressableLoader.GetSprite("Rank/Crown/Copper");
        }
        else
        {
            RankPanel.sprite = AddressableLoader.GetSprite("Rank/Panel/Stone");
            RankIcon.gameObject.SetActive(false);
        }

        titleImage.SetTitle(playerFriendData);
    }

    public void SetTowerScore(int score)
    {
        this.score.text = score.ToString()+"층";
    }

    public void InitEventRank(PlayerFriendDB.PlayerFriendData playerFriendData, int stageRank, int score)
    {

        base.Init(playerFriendData);
        this.rank.text = stageRank.ToString() + "위";
        this.score.text = score.ToString();


        RankIcon.gameObject.SetActive(true);
        if (stageRank == 1)
        {
            RankPanel.sprite = AddressableLoader.GetSprite("Rank/Panel/Gold");
            RankIcon.sprite = AddressableLoader.GetSprite("Rank/Crown/Gold");
        }
        else if (stageRank == 2)
        {
            RankPanel.sprite = AddressableLoader.GetSprite("Rank/Panel/Silver");
            RankIcon.sprite = AddressableLoader.GetSprite("Rank/Crown/Silver");
        }
        else if (stageRank == 3)
        {
            RankPanel.sprite = AddressableLoader.GetSprite("Rank/Panel/Copper");
            RankIcon.sprite = AddressableLoader.GetSprite("Rank/Crown/Copper");
        }
        else
        {
            RankPanel.sprite = AddressableLoader.GetSprite("Rank/Panel/Stone");
            RankIcon.gameObject.SetActive(false);
        }

        titleImage.SetTitle(playerFriendData);
        
        if (pvpTierUI != null)
            pvpTierUI.Initialize(pvpRankSystem.GetOtherUserTierData(playerFriendData.playerIndate));
    }

    public void InitPvpUser(PlayerFriendDB.PlayerFriendData playerFriendData, int score)
    {
        base.Init(playerFriendData);
        //this.rank.text = stageRank.ToString() + "위";
        this.score.text = score.ToString();

        for (int i = 0; i < rankPanelPlus.Length; i++)
        {
            rankPanelPlus[i].Invoke(playerFriendData);
            if (rankPanelPlus[i] is PvpUserDeckObj)
            {
                PvpUserDeckObj pvpUserDeckObj = rankPanelPlus[i] as PvpUserDeckObj;
                pvpUserDeckObj.SetRating(score);
            }
        }
        RankIcon.gameObject.SetActive(false);

        titleImage.SetTitle(playerFriendData);
        
    }
}
