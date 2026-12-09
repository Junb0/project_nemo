using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Zenject;


public class GuildRankObj : MonoBehaviour
{
    [SerializeField] private TMP_Text score;
    [SerializeField] private TMP_Text guildRank_;
    [SerializeField] private TMP_Text guildName;
    [SerializeField] private Image RankPanel;
    [SerializeField] private Image RankIcon;
    [SerializeField] private TMP_Text GuildMaster;
    [SerializeField] private TMP_Text MemberCount;
    public void Init(int score, int guildRank, string guildName, string guildMaster, int memberCount)
    {
        this.score.text = score.ToString();
        this.guildRank_.text = guildRank.ToString() + "위";
        this.guildName.text = guildName;
        this.GuildMaster.text = guildMaster;
        this.MemberCount.text = memberCount.ToString() + "/30";


        RankIcon.gameObject.SetActive(true);
        if (guildRank == 1)
        {
            RankPanel.sprite = AddressableLoader.GetSprite("Rank/Panel/Gold");
            RankIcon.sprite = AddressableLoader.GetSprite("Rank/Crown/Gold");
        }
        else if (guildRank == 2)
        {
            RankPanel.sprite = AddressableLoader.GetSprite("Rank/Panel/Silver");
            RankIcon.sprite = AddressableLoader.GetSprite("Rank/Crown/Silver");
        }
        else if (guildRank == 3)
        {
            RankPanel.sprite = AddressableLoader.GetSprite("Rank/Panel/Copper");
            RankIcon.sprite = AddressableLoader.GetSprite("Rank/Crown/Copper");
        }
        else
        {
            RankPanel.sprite = AddressableLoader.GetSprite("Rank/Panel/Stone");
            RankIcon.gameObject.SetActive(false);
        }



    }
}
