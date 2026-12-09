using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BackEnd;
using UnityEngine.UI;

public class FriendAccept : MonoBehaviour
{

    [SerializeField] private UserPanelAccept userPanel;
    private List<UserPanelAccept> userPanels;
    [SerializeField] private FriendList friendList;
    [SerializeField] private PopupAgent popupAgent;
    void OnEnable()
    {
        SendQueue.Enqueue(Backend.Friend.GetReceivedRequestList, (callback) => UserPanelInit(callback));
    }
    void Awake()
    {
        userPanels = new List<UserPanelAccept>();
        userPanels.Add(userPanel);
    }
    void UserPanelInit( BackendReturnObject bro)
    {
        Debug.Log(bro.GetReturnValue());
        if(bro.IsSuccess())
        {
            for(int i = 0; i < userPanels.Count; i++)
            {
                userPanels[i].gameObject.SetActive(false);
            }
            PlayerFriendDB playerFriendDB = DatabaseCenter.Get<PlayerFriendDB>();
            for(int i = 0; i < bro.GetReturnValuetoJSON()["rows"].Count; i++)
            {   
                int index = i;
                string indate = bro.GetReturnValuetoJSON()["rows"][i]["inDate"]["S"].ToString();
                if(i >= userPanels.Count) 
                {
                    userPanels.Add(Instantiate(userPanel, userPanel.transform.parent));
                }
                playerFriendDB.GetPlayerDataAsync(indate, (callback) => {
                    userPanels[index].gameObject.SetActive(true);
                    userPanels[index].Init(callback);
                    userPanels[index].acceptButton.onClick.RemoveAllListeners();
                    userPanels[index].acceptButton.onClick.AddListener(() => {
                        AddFriend(indate);
                    });
                    userPanels[index].refuseButton.onClick.RemoveAllListeners();
                    userPanels[index].refuseButton.onClick.AddListener(() => {
                        RejectFriend(indate);
                    });
                });         
            }
        }
    }
    void AddFriend(string indate)
    {
            SendQueue.Enqueue(Backend.Friend.AcceptFriend, indate, (callback) =>{
                if(!callback.IsSuccess())
                {
                    popupAgent.ShowMessage("친구 수락에 실패했습니다.");
                    SendQueue.Enqueue(Backend.Friend.GetReceivedRequestList, (callback) => UserPanelInit(callback));
                    return;
                }
                DatabaseCenter.Get<PlayerFriendDB>().LoadFriendDataAsync(friendList.UserPanelInit);
                SendQueue.Enqueue(Backend.Friend.GetReceivedRequestList, (callback) => UserPanelInit(callback));
                popupAgent.ShowMessage("친구 수락이 완료되었습니다.");
            });
    }
    void RejectFriend(string indate)
    {
        SendQueue.Enqueue(Backend.Friend.RejectFriend, indate, (callback) => {
            if(!callback.IsSuccess())
            {
                popupAgent.ShowMessage("친구 거절에 실패했습니다.");
                SendQueue.Enqueue(Backend.Friend.GetReceivedRequestList, (callback) => UserPanelInit(callback));
                return;
            }
            DatabaseCenter.Get<PlayerFriendDB>().LoadFriendDataAsync(friendList.UserPanelInit);
            SendQueue.Enqueue(Backend.Friend.GetReceivedRequestList, (callback) => UserPanelInit(callback));
            popupAgent.ShowMessage("친구 거절이 완료되었습니다.");
        });
    }
}
