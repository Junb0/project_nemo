using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using BackEnd;
using UnityEngine.UI;
using Unity.VisualScripting;
using Zenject;

public class SettingGuild : MonoBehaviour
{
    public static int maxGuildDescLength = 80;
    [SerializeField] private TMP_Text guildDesc;
    [SerializeField] private TMP_Text guildDescTextLimit;
    [SerializeField] private TMP_InputField guildCutLevel;
    [SerializeField] private Toggle guildAutoJoin;
    [SerializeField] private Toggle guildJoinApproval;
    [SerializeField] private TMP_Text guildNotice;
    [SerializeField] private TMP_Text guildNoticeTextLimit;

    [Inject] private PopupAgent popupAgent;
    
    public void OnEnable()
    {
        GuildDB guildDB = DatabaseCenter.Get<GuildDB>();
        guildDesc.text = guildDB.myGuildData.guildDesc;
        guildDescTextLimit.text = guildDesc.text.Length + "/" + maxGuildDescLength;
        guildCutLevel.text = guildDB.myGuildData.guildCutLevel.ToString();
        guildNotice.text = guildDB.myGuildData.guildNotice;
        guildNoticeTextLimit.text = guildNotice.text.Length + "/" + maxGuildDescLength;
        guildAutoJoin.isOn = guildDB.myGuildData.guildAutoJoin;
        guildJoinApproval.isOn = !guildDB.myGuildData.guildAutoJoin;
    }
    public void UpdateGuildNotice()
    {
        popupAgent.ShowInput(guildNotice.text, (str) =>
        {
            guildNotice.text = str;
            guildNoticeTextLimit.text = str.Length + "/" + maxGuildDescLength;
        });
    }
    public void UpdateGuildDesc()
    {
        popupAgent.ShowInput(guildDesc.text, (str) =>
        {
            guildDesc.text = str;
            guildDescTextLimit.text = str.Length + "/" + maxGuildDescLength;
        });
    }
    public void OnChangeGuildDesc()
    {
        GuildDB guildDB = DatabaseCenter.Get<GuildDB>();

    }
    public void OnChangeGuildCutLevel()
    {
        GuildDB guildDB = DatabaseCenter.Get<GuildDB>();
        PlayerLevelDB playerLevelDB = DatabaseCenter.Get<PlayerLevelDB>();
        if (int.Parse(guildCutLevel.text) < 0)
        {
            guildCutLevel.text = "0";
        }
        else if (int.Parse(guildCutLevel.text) > playerLevelDB.GetPlayerLevel())
        {
            guildCutLevel.text = playerLevelDB.GetPlayerLevel().ToString();
        }
    }
    public void OnGuildAutoJoinOn()
    {
        if(guildAutoJoin.isOn == false)
        {
            guildJoinApproval.isOn = true;
            return;
        }
        guildJoinApproval.isOn = false;
    }
    public void OnGuildJoinApproval()
    {
        if(guildJoinApproval.isOn == false)
        {
            guildAutoJoin.isOn = true;
            return;
        }
         guildAutoJoin.isOn = false;
    }

    public bool CheckFilter()
    {
        if (BackEndManager.Instance.FilterManager.IsFilteredString(guildDesc.text) || 
            BackEndManager.Instance.FilterManager.IsFilteredString(guildNotice.text))
        {
            popupAgent.ShowMessage("길드 설명 / 공지에 필터링된 단어가 포함되어 있습니다.");
            return false;
        }
        else return true;
    }
    public void OnSave()
    {
        if (!CheckFilter()) return;
        GuildDB guildDB = DatabaseCenter.Get<GuildDB>();

        string temp = guildDB.myGuildData.guildDesc;
        guildDB.myGuildData.guildDesc = guildDesc.text;
        if(!guildDB.UpdateGuildDesc())
        {
            popupAgent.ShowMessage("길드 점검 중입니다(4~5시)");
            guildDB.myGuildData.guildDesc = temp;
            return;
        }

        guildDB.myGuildData.guildNotice = guildNotice.text;
        guildDB.myGuildData.guildCutLevel = int.Parse(guildCutLevel.text);
        guildDB.UpdateGuildNotice();
        guildDB.UpdateGuildCutLevel();
        UpdateAutoJoin(); SendQueue.Enqueue(Backend.Guild.SetRegistrationValueV3, guildAutoJoin.isOn, _ => { Debug.Log(_.GetStatusCode()); });
        popupAgent.ShowMessage("저장되었습니다.");
    }
    public void UpdateAutoJoin()
    {
        GuildDB guildDB = DatabaseCenter.Get<GuildDB>();
        guildDB.myGuildData.guildAutoJoin = guildAutoJoin.isOn;
    }
}

