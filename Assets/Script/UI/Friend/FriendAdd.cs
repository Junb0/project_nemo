using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BackEnd;
using UnityEngine.UI;
using TMPro;

public class FriendAdd : MonoBehaviour
{
    [SerializeField] private UserPanel[] UserPanel;
    [SerializeField] private TMP_InputField SearchInputField;
    void OnEnable()
    {
        //Backend.RandomInfo.SetRandomData(RandomType.User, "7b5e1380-ebf2-11ee-8301-a746cf2ae59b", Random.Range(0, 1000000));
        //SendQueue.Enqueue(Backend.RandomInfo.GetRandomData, RandomType.User, 
        // "7b5e1380-ebf2-11ee-8301-a746cf2ae59b", Random.Range(0, 1000000), 5, 3, (callback) => UserPanelInit(callback));
    }
    void UserPanelInit( BackendReturnObject bro)
    {
        if(bro.IsSuccess())
        {
            for(int i = 0; i < UserPanel.Length; i++)
            {
                UserPanel[i].gameObject.SetActive(false);
            }
            for(int i = 0; i < bro.GetReturnValuetoJSON()["rows"].Count; i++)
            {
                if(i >= UserPanel.Length) break;
                
                int index = i;
                Debug.Log(bro.GetReturnValuetoJSON()["rows"].Count);
                string indate = bro.GetReturnValuetoJSON()["rows"][i]["gamerInDate"].ToString();
                Debug.Log(indate);
                PlayerFriendDB playerFriendDB = DatabaseCenter.Get<PlayerFriendDB>();
                playerFriendDB.GetPlayerDataAsync(indate, (callback) => {
                    UserPanel[index].gameObject.SetActive(true);
                    UserPanel[index].Init(callback);
                });         }
        }
    }
    public void SearchUser()
    {
        string nickname = SearchInputField.text;
        SendQueue.Enqueue(Backend.Social.GetUserInfoByNickName, nickname, (callback) => {
                for(int i = 0; i < UserPanel.Length; i++)
                {
                    UserPanel[i].gameObject.SetActive(false);
                }
            if(callback.IsSuccess())
            {

                string indate = callback.GetReturnValuetoJSON()["row"]["inDate"].ToString();
                PlayerFriendDB playerFriendDB = DatabaseCenter.Get<PlayerFriendDB>();
                playerFriendDB.GetPlayerDataAsync(indate, (callback) => {
                    UserPanel[0].gameObject.SetActive(true);
                    UserPanel[0].Init(callback);
                });
            }
            
        });
    }
    void AddFriend(GameObject userPanel, string indate)
    {
        userPanel.transform.GetChild(4).GetComponent<Button>().onClick = new Button.ButtonClickedEvent();
        userPanel.transform.GetChild(4).GetComponent<Button>().onClick.AddListener(() => {
            SendQueue.Enqueue(Backend.Friend.RequestFriend, indate, (callback) => {DatabaseCenter.Get<PlayerFriendDB>().LoadFriendData();  });
        });
    }

}
