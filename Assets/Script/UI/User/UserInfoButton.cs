using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BackEnd;

public class UserInfoButton : MonoBehaviour
{
    private PlayerFriendDB.PlayerFriendData friendData;
    [SerializeField] private PopupAgent popupAgent;
    [SerializeField] private bool isSelf = false;
    public void Init(PlayerFriendDB.PlayerFriendData friendData)
    {
        this.friendData = friendData;
    }
    public void OnClick()
    {
        GameObject G = popupAgent.PushPopup("Friend/UserInfo");
        G.GetComponent<UserInfoPanel>().Init(friendData);
    }
    public void Start()
    {
        if (isSelf)
        {
            PlayerFriendDB playerFriendDB = DatabaseCenter.Get<PlayerFriendDB>();

            friendData = playerFriendDB.GetPlayerData(Backend.PlayerInDate);
        }
    }
}
