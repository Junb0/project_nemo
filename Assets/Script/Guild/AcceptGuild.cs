using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BackEnd;
using LitJson;
using UnityEngine.UI;
using UniRx;

public class AcceptGuild : MonoBehaviour
{
    [SerializeField] private GameObject guildMember;
    private void OnEnable()
    {
        GetGuildMember();
        GuildDB guildDB = DatabaseCenter.Get<GuildDB>();
        guildDB.UpdateGuildApplicant();

    }


    public void GetGuildMember()
    {
        RemoveObj();

        GuildDB guildDB = DatabaseCenter.Get<GuildDB>();

        for(int i = 0; i < guildDB.myGuildData.guildApplicantList.Count; i++)
        {
            GameObject obj = Instantiate(guildMember, guildMember.transform.parent);
            obj.SetActive(true);
            PlayerFriendDB.PlayerFriendData data = new PlayerFriendDB.PlayerFriendData
            {
                playerIndate = guildDB.myGuildData.guildApplicantList[i].userIndate,
                playerNickname = guildDB.myGuildData.guildApplicantList[i].userNickname,
                playerLastLogin = guildDB.myGuildData.guildApplicantList[i].userLastLogin
            };
            
            obj.GetComponent<AcceptGuildObj>().AcceptInit(data);
            obj.GetComponent<AcceptGuildObj>().subject.Subscribe(UpdateGuildApplicant).AddTo(this);
        }
    }

    public void UpdateGuildApplicant(int type)
    {
        GuildDB guildDB = DatabaseCenter.Get<GuildDB>();
        guildDB.UpdateGuildApplicant(GetGuildMember);
        guildDB.UpdateGuildMember();
    }
    public void RemoveObj()
    {
        for(int i = 1; i < guildMember.transform.parent.childCount; i++)
        {
            Destroy(guildMember.transform.parent.GetChild(i).gameObject);
        }
    }
}
