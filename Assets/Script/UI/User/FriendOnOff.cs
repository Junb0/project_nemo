using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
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
    { }
}
