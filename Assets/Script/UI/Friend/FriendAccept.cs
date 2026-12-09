using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FriendAccept : MonoBehaviour
{

    [SerializeField] private UserPanelAccept userPanel;
    private List<UserPanelAccept> userPanels;
    [SerializeField] private FriendList friendList;
    [SerializeField] private PopupAgent popupAgent;
    void OnEnable()
    { }
    void Awake()
    {
        userPanels = new List<UserPanelAccept>();
        userPanels.Add(userPanel);
    }
    void AddFriend(string indate)
    { }
    void RejectFriend(string indate)
    { }
}
