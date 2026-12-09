using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UserPanel : MonoBehaviour
{
    [SerializeField] protected TMP_Text Nickname;
    [SerializeField] protected TMP_Text LastLogin;
    [SerializeField] protected UserBattlePower userBattlePower;
    [SerializeField] protected UserIcon userIcon;
    [SerializeField] protected UserInfoButton userInfoButton;
    [SerializeField] protected UserRankObj stageRank;
    [SerializeField] protected UserRankObj guildRank;

    public virtual void Init(PlayerFriendDB.PlayerFriendData friendData)
    {
        if(Nickname!=null)
        Nickname.text = friendData.playerNickname;

        if(LastLogin!=null)
        {
            if(friendData.playerLastLogin == null)
            {
                LastLogin.text = "";
            }
            else
            {
                TimeSpan timeSpan = Clock.Now - DateTime.Parse(friendData.playerLastLogin, System.Globalization.CultureInfo.CreateSpecificCulture("KO-KR"));

        if (timeSpan.Days > 0)
        LastLogin.text = timeSpan.Days + "일 전";
        else if (timeSpan.Hours > 0)
        LastLogin.text = timeSpan.Hours + "시간 전";
        else if (timeSpan.Minutes > 0)
        LastLogin.text = timeSpan.Minutes + "분 전";
        else
        LastLogin.text = "방금 전";
            }

        }

        UserDataDB userDataDB = DatabaseCenter.Get<UserDataDB>();

        if(userBattlePower!=null)
        {
            userBattlePower.Init(userDataDB.GetBattlePower(friendData.playerIndate));
        }
        if(userIcon!=null)
        {
            userIcon.Init(userDataDB.GetPlayerIcon(friendData.playerIndate),userDataDB.GetPlayerLevel(friendData.playerIndate));
        }
        if(userInfoButton!=null)
        userInfoButton.Init(friendData);
        if(stageRank!=null)
        stageRank.Init(friendData);
        if(guildRank!=null)
        guildRank.Init(friendData);
    }

}
