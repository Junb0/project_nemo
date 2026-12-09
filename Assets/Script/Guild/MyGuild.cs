using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BackEnd;
using TMPro;
using Zenject;
using UniRx;

public class MyGuild : MonoBehaviour
{
    [SerializeField] private TMP_Text guildName;
    [SerializeField] private TMP_Text guildNotice;
    [SerializeField] private TMP_Text guildRank;
    [SerializeField] private TMP_Text guildMasterName;
    [SerializeField] private TMP_Text guildScore;

    public Subject<Unit> OnEnableSubject = new Subject<Unit>();
    [Inject] private PopupAgent popupAgent;
    public void LeaveGuild()
    {
        GuildDB guildDB = DatabaseCenter.Get<GuildDB>();
        if(guildDB.myGuildUser.userPosition == "master" && guildDB.myGuildData.guildUserList.Count > 1)
        {
            popupAgent.ShowMessage("길드장은 길드를 탈퇴할 수 없습니다.");
            return;
        }
        popupAgent.ShowYesOrNo("정말 길드를 탈퇴하시겠습니까?", () =>
        {
            GuildRadeDB guildRadeDB = DatabaseCenter.Get<GuildRadeDB>();
            guildRadeDB.ResetRadeData();
            var bro = Backend.Guild.WithdrawGuildV3();
            if (bro.IsSuccess() == false)
            {
                return;
            }
            guildDB.LoadGuildData(GetComponentInParent<GuildUI>().OnStart);
            popupAgent.ClosePopup();
        }, () =>
        { 
            popupAgent.ClosePopup();
        });

    }

    public void OnEnable()
    {
        SetGuild();
    }
    public void SetGuild()
    {
        OnEnableSubject.OnNext(Unit.Default);
        GuildDB guildDB = DatabaseCenter.Get<GuildDB>();
        if (guildName != null)
            guildName.text = guildDB.myGuildData.guildName + "길드";
        if (guildNotice != null)
            guildNotice.text = guildDB.myGuildData.guildNotice;
        if (guildMasterName != null)
            guildMasterName.text = "마스터 : " + guildDB.myGuildData.guildMasterNickname;
        if (guildRank != null)
            guildRank.text = "길드 랭크 : " + guildDB.GetGuildRank().ToString() + "위";
        if (guildScore != null)
            guildScore.text = "총 점수 : " + guildDB.myGuildData.guildRadeScore.ToString();
    }
}
