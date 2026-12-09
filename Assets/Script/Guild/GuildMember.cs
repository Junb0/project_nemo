using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using BackEnd;
using System.Net;
using UniRx;
public class GuildMember : MonoBehaviour
{
    enum SortMode
    {
        RadeScore,
        Position,
        LastLogin
    }
    [SerializeField] private TMP_Text sortModeText;
    [SerializeField] private TMP_Text sortUpDownText;
    [SerializeField] private GuildUserPanel guildMember;

    private SortMode sortMode = SortMode.RadeScore;
    private bool isAscending = true;
    private void Awake()
    {
        GuildDB guildDB = DatabaseCenter.Get<GuildDB>();
        guildDB.OnGuildMemberUpdate.Subscribe(_ => GetGuildMember(guildDB.myGuildData.guildUserList));
    }
    private void OnEnable()
    {
        GuildDB guildDB = DatabaseCenter.Get<GuildDB>();
        GetGuildMember(guildDB.myGuildData.guildUserList);
    }
    public void ChangeSortMode()
    {
        if(sortMode == SortMode.RadeScore)
        {
            sortMode = SortMode.Position;
            if(sortModeText != null)
            {
                sortModeText.text = "직위";
            }
        }
        else if(sortMode == SortMode.Position)
        {
            sortMode = SortMode.LastLogin;
            if(sortModeText != null)
            {
                sortModeText.text = "접속일";
            }
        }
        else if(sortMode == SortMode.LastLogin)
        {
            sortMode = SortMode.RadeScore;
            if(sortModeText != null)
            {
                sortModeText.text = "레이드";
            }
        }
        GuildDB guildDB = DatabaseCenter.Get<GuildDB>();
        GetGuildMember(guildDB.myGuildData.guildUserList);
    }
    public void SortUpDown()
    {
        isAscending = !isAscending;
        sortUpDownText.text = isAscending ? "▲" : "▼";
        GuildDB guildDB = DatabaseCenter.Get<GuildDB>();
        GetGuildMember(guildDB.myGuildData.guildUserList);
        Debug.Log(guildDB.myGuildData.guildUserList.Count);
    }


    public void GetGuildMember(List<GuildDB.GuildUser> guildUsers)
    {
        if(guildUsers == null)
        {
            return;
        }
        if(sortMode == SortMode.RadeScore)
        {
            if(isAscending)
            {
                guildUsers.Sort((a, b) => a.guildRadeScore.CompareTo(b.guildRadeScore));
            }
            else
            {
                guildUsers.Sort((a, b) => b.guildRadeScore.CompareTo(a.guildRadeScore));
            }
        }
        else if(sortMode == SortMode.Position)
        {
            if(isAscending)
            {
                guildUsers.Sort((a, b) => a.userPosition.CompareTo(b.userPosition));
            }
            else
            {
                guildUsers.Sort((a, b) => b.userPosition.CompareTo(a.userPosition));
            }
        }
        else if(sortMode == SortMode.LastLogin)
        {
            if(isAscending)
            {
                guildUsers.Sort((a, b) => a.userLastLogin.CompareTo(b.userLastLogin));
            }
            else
            {
                guildUsers.Sort((a, b) => b.userLastLogin.CompareTo(a.userLastLogin));
            }
        }

        RemoveObj();

        UserDataDB userDataDB = DatabaseCenter.Get<UserDataDB>();
        GuildDB guildDB = DatabaseCenter.Get<GuildDB>();


        for(int i = 0; i < guildUsers.Count; i++)
        {
            GameObject obj = Instantiate(guildMember.gameObject, guildMember.transform.parent);
            obj.SetActive(true);
            PlayerFriendDB.PlayerFriendData playerFriendData = new PlayerFriendDB.PlayerFriendData
            {
                playerNickname = guildUsers[i].userNickname,
                playerIndate = guildUsers[i].gamerIndate,
                playerLastLogin = guildUsers[i].userLastLogin
            };
            int radeScore = guildUsers[i].guildRadeScore;
            if(radeScore == -1)
            {
                radeScore = guildDB.GetGuildMemberScore(playerFriendData.playerIndate);
                guildUsers[i] = new GuildDB.GuildUser
                {
                    gamerIndate = playerFriendData.playerIndate,
                    guildRadeScore = radeScore,
                    userNickname = playerFriendData.playerNickname,
                    userPosition = guildUsers[i].userPosition,
                    userLastLogin = guildUsers[i].userLastLogin
                };
            }
            GuildPositionUI.Position guildPosition = GuildPositionUI.Position.Member;
            if(guildUsers[i].userPosition == "master")
            {
                guildPosition = GuildPositionUI.Position.Master;
            }
            else if(guildUsers[i].userPosition == "viceMaster")
            {
                guildPosition = GuildPositionUI.Position.SubMaster;
            }
            obj.GetComponent<GuildUserPanel>().GuildInit(playerFriendData,guildPosition, guildUsers[i].guildRadeScore);
        }
    }
    public void RemoveObj()
    {
        for(int i = 1; i < guildMember.transform.parent.childCount; i++)
        {
            Destroy(guildMember.transform.parent.GetChild(i).gameObject);
        }
    }
}
