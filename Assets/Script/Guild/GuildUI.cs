using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
public class GuildUI : MonoBehaviour
{
    public enum GuildTabType
    {
        Guild,
        GuildCreate,
        myGuild,
        FindGuild,
        GuildMember,
        guildApplicant,
        guildSetting
    }
    public Subject<GuildTabType> OnChangeTab = new Subject<GuildTabType>();

    [SerializeField] private PopupAgent popupAgent;
    private void OnEnable() {
        OnStart();
    }

    public void OnStart()
    {
        GuildDB guildDB = DatabaseCenter.Get<GuildDB>();
        if(guildDB.myGuildData.isGuild)
        {
            OnChangeTab.OnNext(GuildTabType.myGuild);
        }
        else
        {
            OnChangeTab.OnNext(GuildTabType.Guild);
        }
    }
    public void OnCreate()
    {
        OnChangeTab.OnNext(GuildTabType.GuildCreate);
    }
    public void OnFind()
    {
        OnChangeTab.OnNext(GuildTabType.FindGuild);
    }
    public void OnGuildMember()
    {
        OnChangeTab.OnNext(GuildTabType.GuildMember);
    }
    public void OnGuildApplicant()
    {
        OnChangeTab.OnNext(GuildTabType.guildApplicant);
    }
    public void OnGuildSetting()
    {
        GuildDB guildDB = DatabaseCenter.Get<GuildDB>();
        if(guildDB.myGuildUser.userPosition != "master" && guildDB.myGuildUser.userPosition != "viceMaster")
        {
            popupAgent.ShowMessage("길드장이 아닙니다.");
            return;
        }
        OnChangeTab.OnNext(GuildTabType.guildSetting);
    }
}
