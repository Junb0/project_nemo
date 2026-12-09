using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UserRankObj : MonoBehaviour
{
    
    [SerializeField] private bool isGuild;
    [SerializeField] private TMP_Text rank;
    [SerializeField] private TMP_Text guildName;

    public void Init(PlayerFriendDB.PlayerFriendData friendData)
    {
        UserDataDB userDataDB = DatabaseCenter.Get<UserDataDB>();

        if (isGuild)
        {
            this.rank.text = "미정";
            this.guildName.text = userDataDB.GetGuildName(friendData.playerIndate);
        }
        else
        {
            this.rank.text = userDataDB.GetStageRank(friendData.playerIndate);
            this.guildName.text = userDataDB.GetLastStage(friendData.playerIndate);
            
        }
    }

}
