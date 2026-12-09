using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;
using TMPro;
using BackEnd;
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
    {
        if (isGuildNameChecked == false)
        {
            popupAgent.ShowMessage("길드명 중복 확인을 해주세요.");
            return;
        }
        if (BackEndManager.Instance.FilterManager.IsFilteredString(guildExplain.text))
        {
            popupAgent.ShowMessage("길드 설명에 금지어가 포함되어 있습니다.");
            return;
        }
        Param param = new Param();
        param.Add("notice", "길드의 공지사항이 없습니다.");
        param.Add("desc", guildExplain.text);
        param.Add("guildCutLevel", int.Parse(guildLevel.text));

        var bro = Backend.Guild.CreateGuildV3(guildName.text, 2, param);
        if (bro.IsSuccess() == false)
        {
            return;
        }
        Backend.RandomInfo.SetRandomData(RandomType.Guild, "afc72af0-4825-11ef-a645-1f423be8767b", Random.Range(0, 1000000));
        if (guildAutoJoin.isOn)
        {
            Backend.Guild.SetRegistrationValueV3(true, _ => { });
        }
        else
        {
            Backend.Guild.SetRegistrationValueV3(false, _ => { });
        }
        GuildDB guildDB = DatabaseCenter.Get<GuildDB>();
        guildDB.LoadGuildData(GetComponentInParent<GuildUI>().OnStart);


    }
    public void CheckGuildName()
    {
        GuildDB.GetGuildIndateByGuildNameV3Use();
        var bro = Backend.Guild.GetGuildIndateByGuildNameV3(guildName.text);

        if (bro.IsSuccess() == false)
        {
            if (BackEndManager.Instance.FilterManager.IsFilteredString(guildName.text))
            {
                guildNameCheck.text = "길드명에 금지어가 포함되어 있습니다.";
                isGuildNameChecked = false;
                return;
            }
            guildNameCheck.text = "사용 가능한 길드명입니다.";
            isGuildNameChecked = true;
            return;
        }
        isGuildNameChecked = false;
        guildNameCheck.text = "중복된 길드명입니다.";

        string inDate = bro.GetReturnValuetoJSON()["guildInDate"]["S"].ToString();
        return;
    }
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
