using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;
using TMPro;
using Zenject;

public class GuildCreate : MonoBehaviour
{

    [SerializeField] TMP_InputField guildName;
    [SerializeField] TMP_InputField guildExplain;

    [SerializeField] TMP_InputField guildLevel;
    [SerializeField] Toggle guildAutoJoin;
    [SerializeField] Toggle guildJoinApproval;

    [SerializeField] TMP_Text guildNameCheck;
    [Inject] private PopupAgent popupAgent;

    private bool isGuildNameChecked = false;

    public void CreateGuild()
    { }
    public void CheckGuildName()
    { }
    public void OnChangeGuildName()
    {
        guildNameCheck.text = "";
        isGuildNameChecked = false;
    }
    public void OnGuildAutoJoinOn()
    {
        if (guildAutoJoin.isOn == false)
        {
            guildJoinApproval.isOn = true;
            return;
        }
        guildJoinApproval.isOn = false;
    }
    public void OnGuildJoinApproval()
    {
        if (guildJoinApproval.isOn == false)
        {
            guildAutoJoin.isOn = true;
            return;
        }
        guildAutoJoin.isOn = false;
    }
    public void OnGuildCutLevel()
    {
        PlayerLevelDB playerLevelDB = DatabaseCenter.Get<PlayerLevelDB>();
        if (int.Parse(guildLevel.text) < 0)
        {
            guildLevel.text = "0";
        }
        else if (int.Parse(guildLevel.text) > playerLevelDB.GetPlayerLevel())
        {
            guildLevel.text = playerLevelDB.GetPlayerLevel().ToString();
        }
    }
}
