using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using BackEnd;
public class FindGuildObj : MonoBehaviour
{
    [SerializeField] PopupAgent popupAgent;
    [SerializeField] TMP_Text guildName;
    [SerializeField] TMP_Text guildLevel;
    [SerializeField] TMP_Text guildMaster;
    [SerializeField] TMP_Text guildRank;
    [SerializeField] TMP_Text guildMember;
    [SerializeField] TMP_Text guildDesc;
    [SerializeField] TMP_Text guildLevelCut;
    [SerializeField] TMP_Text guildAutoJoin;

    [SerializeField] Button guildJoin;

    private string guildIndate;
    
    private int guildLevelCutValue;


    public void Init(string name, string level, string master, string rank, string member, string indate, string desc, int levelCut, bool autoJoin)
    {
        guildName.text = name;
        guildLevel.text = level;
        guildMaster.text = master;
        guildRank.text = rank;
        guildMember.text = member;
        guildIndate = indate;
        guildJoin.onClick.RemoveAllListeners();
        guildJoin.onClick.AddListener(JoinGuild);
        guildDesc.text = desc;
        guildLevelCutValue = levelCut;
        guildLevelCut.text = "pLV " + levelCut + " 이상";
        guildAutoJoin.text = autoJoin ? "즉시 가입" : "승인 필요";
    }
    public void JoinGuild()
    {
        PlayerLevelDB playerLevelDB = DatabaseCenter.Get<PlayerLevelDB>();
        if (playerLevelDB.GetPlayerLevel() < guildLevelCutValue)
        {
            popupAgent.ShowMessage("레벨이 부족합니다.");
            return;
        }
        GuildDB.GetGuildInfoV3Use();
        var bro2 = Backend.Guild.GetGuildInfoV3(guildIndate);
        {
            if (bro2.IsSuccess() == false)
            {
                popupAgent.ShowMessage("길드 정보를 불러오지 못했습니다.");
                return;
            }
            if (int.Parse(bro2.GetReturnValuetoJSON()["guild"]["memberCount"]["N"].ToString()) >= GuildDB.GuildMemberMaxCount)
            {
                popupAgent.ShowMessage("길드 인원이 가득 찼습니다.");
                return;
            }
        }
        var bro = Backend.Guild.ApplyGuildV3(guildIndate);
        if (bro.IsSuccess() == false)
        {
            if (bro.GetStatusCode() == "404")
            {
                popupAgent.ShowMessage("존재하지 않는 길드입니다.");
                return;
            }
            else if (bro.GetStatusCode() == "409")
            {
                popupAgent.ShowMessage("이미 가입 신청을 하셨습니다.");
                return;
            }
            else if (bro.GetStatusCode() == "412")
            {
                popupAgent.ShowMessage("다른 길드에 가입되어 있습니다.");
                return;
            }
            else
            {
                popupAgent.ShowMessage("길드 가입 신청에 실패했습니다.");
                return;
            }
            //TODO : 길드 가입후 인원수가 오버될시 자동 탈퇴 구현 필요
        }
        popupAgent.ShowMessage("길드 신청 완료");
        GuildDB guildDB = DatabaseCenter.Get<GuildDB>();
        guildDB.LoadGuildData(GetComponentInParent<GuildUI>().OnStart);
    }
}
