using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BackEnd;
using UnityEngine.UI;

public class FriendList : MonoBehaviour
{

    [SerializeField] private GameObject UserPanel;
    void OnEnable()
    {
        UserPanelInit();
    }
    public void UserPanelInit()
    {
         List<PlayerFriendDB.PlayerFriendData> playerFriendData = DatabaseCenter.Get<PlayerFriendDB>().playerFriendData;
        Transform parent = UserPanel.transform.parent;

            for(int i = 0; i < parent.childCount; i++)
            {
                parent.GetChild(i).gameObject.SetActive(false);
            }
            for(int i = 0; i < playerFriendData.Count; i++)
            {
                GameObject G = null;
                if(i > parent.childCount - 1)
                {
                    G = Instantiate(UserPanel, parent);
                }
                if(G == null)
                {
                    G = parent.GetChild(i).gameObject;
                }
                G.SetActive(true);
                G.GetComponent<UserPanel>().Init(playerFriendData[i]);
            }
        
        PlayerFriendDB playerFriendDB = DatabaseCenter.Get<PlayerFriendDB>();
        playerFriendDB.LoadFriendData();
    }
}

