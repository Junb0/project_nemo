using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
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
    { }
}
