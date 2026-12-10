using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UniRx;
public class AcceptGuildObj : GuildUserPanel
{
    [SerializeField] PopupAgent popupAgent;

    [SerializeField] Button guildAccept;
    [SerializeField] Button guildReject;

    public Subject<int> subject = new Subject<int>();

    private string guildIndate;

    public void AcceptInit(PlayerFriendDB.PlayerFriendData data)
    {
        base.Init(data);
        guildAccept.onClick.RemoveAllListeners();
        guildAccept.onClick.AddListener(AcceptGuild);
        guildReject.onClick.RemoveAllListeners();
        guildReject.onClick.AddListener(RejectGuild);
        guildIndate = data.playerIndate;
    }
    public void AcceptGuild()
    { }
    public void RejectGuild()
    { }
}
