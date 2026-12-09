using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using BackEnd;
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
        if ((guildDB.myGuildUser.userPosition != "master" && guildDB.myGuildUser.userPosition != "viceMaster") || data.playerNickname == Backend.UserNickName || position == GuildPositionUI.Position.Master || position == GuildPositionUI.Position.SubMaster)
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
    {
        if (guildMasterButton == null)
            return;
        GuildDB guildDB = DatabaseCenter.Get<GuildDB>();
        if (guildDB.myGuildUser.userPosition != "master" || data.playerNickname == Backend.UserNickName)
        {
            guildMasterButton.gameObject.SetActive(false);
        }
        else
        {
            guildMasterButton.gameObject.SetActive(true);
            guildMasterButton.onClick.RemoveAllListeners();
            guildMasterButton.onClick.AddListener(() =>
            {
                popupAgent.ShowYesOrNo(data.playerNickname + "님을 길드장으로 임명하시겠습니까?", () =>
                {
                    SendQueue.Enqueue(Backend.Guild.NominateMasterV3, data.playerIndate, (callback) =>
                    {
                        if (callback.IsSuccess() == false)
                        {
                            popupAgent.ShowMessage("길드장 임명에 실패했습니다.");
                            return;
                        }
                        popupAgent.ShowMessage(data.playerNickname + "님이 길드장으로 임명되었습니다.");
                        GuildDB guildDB = DatabaseCenter.Get<GuildDB>();
                        guildDB.UpdateGuildMember();

                    });
                }, null);
            });
        
        }
    }
    public void SetSubGuildMasterButton(GuildPositionUI.Position position)
    {
        if (subGuildMasterButton == null)
            return;
        GuildDB guildDB = DatabaseCenter.Get<GuildDB>();
        if (guildDB.myGuildUser.userPosition != "master" || data.playerNickname == Backend.UserNickName)
        {
            subGuildMasterButton.gameObject.SetActive(false);
        }
        else
        {
            if (position == GuildPositionUI.Position.SubMaster)
            {
                subGuildMasterButton.transform.GetChild(0).GetComponent<TMP_Text>().text = "부길마\n해제";
                subGuildMasterButton.gameObject.SetActive(true);
                subGuildMasterButton.onClick.RemoveAllListeners();
                subGuildMasterButton.onClick.AddListener(() =>
                {
                    popupAgent.ShowYesOrNo(data.playerNickname + "님을 부길드장직에서 해제하시겠습니까?", () =>
                    {
                        SendQueue.Enqueue(Backend.Guild.ReleaseViceMasterV3, data.playerIndate, (callback) =>
                        {
                            if (callback.IsSuccess() == false)
                            {
                                popupAgent.ShowMessage("부길드장 해제에 실패했습니다.");
                                return;
                            }
                            popupAgent.ShowMessage(data.playerNickname + "님이 부길드장직에서 해제되었습니다.");
                            GuildDB guildDB = DatabaseCenter.Get<GuildDB>();
                            guildDB.UpdateGuildMember();

                        });
                    }, null);
                });
            }
            else
            {
                subGuildMasterButton.transform.GetChild(0).GetComponent<TMP_Text>().text = "부길마\n임명";
                subGuildMasterButton.gameObject.SetActive(true);
                subGuildMasterButton.onClick.RemoveAllListeners();
                subGuildMasterButton.onClick.AddListener(() =>
                {
                    popupAgent.ShowYesOrNo(data.playerNickname + "님을 부길드장으로 임명하시겠습니까?", () =>
                    {
                        SendQueue.Enqueue(Backend.Guild.NominateViceMasterV3, data.playerIndate, (callback) =>
                        {
                            if (callback.IsSuccess() == false)
                            {
                                popupAgent.ShowMessage("부길드장 임명에 실패했습니다.");
                                return;
                            }
                            popupAgent.ShowMessage(data.playerNickname + "님이 부길드장으로 임명되었습니다.");
                            GuildDB guildDB = DatabaseCenter.Get<GuildDB>();
                            guildDB.UpdateGuildMember();

                        });
                    }, null);
                });
            }
        }
    }
    public void GuildExit()
    {
        popupAgent.ShowYesOrNo(data.playerNickname + "님을 추방하겠습니까?", () =>
        {
            SendQueue.Enqueue(Backend.Guild.ExpelMemberV3, data.playerIndate, (callback) =>
            {
                popupAgent.ShowMessage(data.playerNickname + "님이 추방되었습니다.");
                GuildDB guildDB = DatabaseCenter.Get<GuildDB>();
                guildDB.UpdateGuildMember();

            });
        }, null);
    }
}
