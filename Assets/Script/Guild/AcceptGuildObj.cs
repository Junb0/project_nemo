using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using BackEnd;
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
    {
        GuildDB guildDB = DatabaseCenter.Get<GuildDB>();

        guildDB.OnMyGuildDataLoad.Take(1).Subscribe(_ =>
            {
                if (guildDB.myGuildData.guildMemberCount >= GuildDB.GuildMemberMaxCount)
                {
                    popupAgent.ShowMessage("길드 인원이 가득 찼습니다.");
                    return;
                }

            var bro = Backend.Guild.ApproveApplicantV3(guildIndate);
            if(bro.IsSuccess() == false)
            {
                if(bro.GetStatusCode() == "412")
                {
                    popupAgent.ShowMessage("이미 해당 유저가 다른 길드에 가입되어 있습니다.");
                }
                if(bro.GetStatusCode() == "404")
                {
                    popupAgent.ShowMessage("해당 유저가 존재하지 않습니다.");
                }

                return;
            }
            subject.OnNext(1);
            popupAgent.ShowMessage("길드 가입 완료");
        });
        guildDB.LoadGuildData();
    }
    public void RejectGuild()
    {
        var bro = Backend.Guild.RejectApplicantV3(guildIndate);
        if(bro.IsSuccess() == false)
        {
            return;
        }
        subject.OnNext(0);
        popupAgent.ShowMessage("길드 거절 완료");
    }
}
