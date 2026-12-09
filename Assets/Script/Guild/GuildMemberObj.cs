using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class GuildMemberObj : MonoBehaviour
{
    [SerializeField] TMP_Text guildMemberName;
    [SerializeField] TMP_Text guildMemberLevel;
    [SerializeField] TMP_Text guildMemberRaidScore;
    [SerializeField] TMP_Text guildMemberJoinDate;
    [SerializeField] TMP_Text guildMemberBattlePower;
    [SerializeField] TMP_Text guildMemberPoistion;//마스터, 길드원

    public void Init(string name, string level, string raidScore, string joinDate, string battlePower, string pos)
    {
        guildMemberName.text = name;
        guildMemberLevel.text = level;
        guildMemberRaidScore.text = raidScore;
        guildMemberJoinDate.text = joinDate;
        guildMemberBattlePower.text = battlePower;
        guildMemberPoistion.text = pos;
    }
}
