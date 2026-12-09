using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UniRx;
using BackEnd;
public class UserInfoPanel : MonoBehaviour
{
    [SerializeField] private UserBattlePower userBattlePower;
    [SerializeField] private UserIcon userIcon;
    [SerializeField] private TMP_Text Nickname;
    [SerializeField] private UserRankObj stageRank;
    [SerializeField] private UserRankObj guildRank;
    [SerializeField] private UserExpBar userExpBar;
    [SerializeField] private UserStageClear userStageClear;
    [SerializeField] private UserNamoCount  userNamoCount;
    [SerializeField] private UserDailyDungeon userDailyDungeon;
    [SerializeField] private FriendPvpButton friendPvpButton;
    [SerializeField] private FriendOnOff friendOnOff;
    [SerializeField] private GameObject settingsButton;
    [SerializeField] private PlayerTitlePanel titleImage;
    public void Init(PlayerFriendDB.PlayerFriendData friendData)
    {
        UserDataDB userDataDB = DatabaseCenter.Get<UserDataDB>();

        Nickname.text = friendData.playerNickname;
        userBattlePower.Init(userDataDB.GetBattlePower(friendData.playerIndate));
        userIcon.Init(userDataDB.GetPlayerIcon(friendData.playerIndate), userDataDB.GetPlayerLevel(friendData.playerIndate));
        stageRank.Init(friendData);
        guildRank.Init(friendData);
        userExpBar.Init(friendData);
        userStageClear.Init(friendData);
        userNamoCount.Init(friendData);
        userDailyDungeon.Init(friendData);
        friendPvpButton.Init(friendData.playerIndate);
        friendOnOff.Init(friendData.playerIndate);
        if (friendData.playerIndate == Backend.PlayerInDate)
        {
            settingsButton.SetActive(true);
            friendPvpButton.gameObject.SetActive(false);
            friendOnOff.gameObject.SetActive(false);
        }
        else
        {
            settingsButton.SetActive(false);
            friendPvpButton.gameObject.SetActive(true);
            friendOnOff.gameObject.SetActive(true);
        }
        titleImage.SetTitle(friendData);
    }
}
