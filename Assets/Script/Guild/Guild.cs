using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
public class Guild : MonoBehaviour
{
    private GuildUI guildUI;

    [SerializeField] private GameObject guild;
    [SerializeField] private GameObject guildCreate;

    [SerializeField] private GameObject myGuild;
    [SerializeField] private GameObject findGuild;
    [SerializeField] private GameObject guildMember;

    [SerializeField] private GameObject guildApplicant;
    [SerializeField] private GameObject guildSetting;

    private void Awake()
    {
        guildUI = GetComponent<GuildUI>();
        guildUI.OnChangeTab.Subscribe(OnChangeTab);
        guildUI.OnStart();
    }
    
    void OnChangeTab(GuildUI.GuildTabType tabType)
    {
        if(tabType == GuildUI.GuildTabType.Guild)
        {
            AllClose();
            guild.SetActive(true);
        }
        else if(tabType == GuildUI.GuildTabType.GuildCreate)
        {
            AllClose();
            guildCreate.SetActive(true);
        }
        else if(tabType == GuildUI.GuildTabType.myGuild)
        {
            AllClose();
            myGuild.SetActive(true);
        }
        else if(tabType == GuildUI.GuildTabType.FindGuild)
        {
            AllClose();
            findGuild.SetActive(true);
        }
        else if(tabType == GuildUI.GuildTabType.GuildMember)
        {
            AllClose();
            guildMember.SetActive(true);
        }
        else if(tabType == GuildUI.GuildTabType.guildApplicant)
        {
            AllClose();
            guildApplicant.SetActive(true);
        }
        else if(tabType == GuildUI.GuildTabType.guildSetting)
        {
            AllClose();
            guildSetting.SetActive(true);
        }

    }
    void AllClose()
    {
        guild.SetActive(false);
        guildCreate.SetActive(false);
        myGuild.SetActive(false);
        findGuild.SetActive(false);
        guildMember.SetActive(false);
        guildApplicant.SetActive(false);
        guildSetting.SetActive(false);
    }
}
