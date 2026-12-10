using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class GuildUserPanel : UserPanel
{
    [SerializeField] private PopupAgent popupAgent;
    [SerializeField] private GuildPositionUI guildPositionUI;
    [SerializeField] private TMP_Text radeScore;
    [SerializeField] private Button exitButton;
    [SerializeField] private Button subGuildMasterButton;
    [SerializeField] private Button guildMasterButton;

    private PlayerFriendDB.PlayerFriendData data;

    public void GuildInit(PlayerFriendDB.PlayerFriendData data, GuildPositionUI.Position guildMaster, int radeScore)
    {
        this.data = data;
        base.Init(data);
        if (this.guildPositionUI != null)
            this.guildPositionUI.SetPosition(guildMaster);
        if (this.radeScore != null)
            this.radeScore.text = "점수 : " + radeScore.ToString();
        SetExitButton(guildMaster);
        SetSubGuildMasterButton(guildMaster);
        SetGuildMasterButton(guildMaster);
    }
    public void SetExitButton(GuildPositionUI.Position position)
    {
        if (exitButton == null)
            return;
        GuildDB guildDB = DatabaseCenter.Get<GuildDB>();
        if ((guildDB.myGuildUser.userPosition != "master" && guildDB.myGuildUser.userPosition != "viceMaster") || data.playerNickname == OfflinePlayer.NickName || position == GuildPositionUI.Position.Master || position == GuildPositionUI.Position.SubMaster)
        {
            exitButton.gameObject.SetActive(false);
        }
        else
        {
            exitButton.gameObject.SetActive(true);
            exitButton.onClick.RemoveAllListeners();
            exitButton.onClick.AddListener(GuildExit);
        }
    }
    public void SetGuildMasterButton(GuildPositionUI.Position position)
    { }
    public void SetSubGuildMasterButton(GuildPositionUI.Position position)
    { }
    public void GuildExit()
    { }
}
