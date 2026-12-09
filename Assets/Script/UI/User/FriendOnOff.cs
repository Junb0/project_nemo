using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using BackEnd;
public class FriendOnOff : MonoBehaviour
{
    string indate;
    [SerializeField]
    TMP_Text text;
    [SerializeField]
    PopupAgent popupAgent;
    public void Init(string indate)
    {
        this.indate = indate;
        PlayerFriendDB playerFriendDB = DatabaseCenter.Get<PlayerFriendDB>();
        if(playerFriendDB.IsFriend(indate))
        {
            text.text = "친구삭제";
        }
        else
        {
            text.text = "친구추가";
        }
    }
    public void OnClick()
    {
        
        PlayerFriendDB playerFriendDB = DatabaseCenter.Get<PlayerFriendDB>();
        if(playerFriendDB.IsFriend(indate))
        {
            popupAgent.ShowYesOrNo("정말 친구를 삭제하시겠습니까?", () => {
            SendQueue.Enqueue(Backend.Friend.BreakFriend, indate, (callback) => {
                popupAgent.ShowMessage("친구를 삭제했습니다.");
                playerFriendDB.LoadFriendDataAsync(() => {
                    Init(indate);
                });
            });
            }, () => {});
        }
        else
        {
            SendQueue.Enqueue(Backend.Friend.RequestFriend, indate, (callback) => {
                if(callback.IsSuccess())
                {
                    popupAgent.ShowMessage("친구 요청을 보냈습니다.");

                }
                else
                {
                    popupAgent.ShowMessage("이미 친구신청을 보냈습니다.");
                }
            });
        }
    }
}
