using System.Collections;
using System.Collections.Generic;
using BackEnd;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
public class FindGuild : MonoBehaviour
{
    [SerializeField] GameObject guildPanel;
    [SerializeField] TMP_InputField searchInput;
    public void OnEnable()
    {
        SearchGuild();
    }

    public void SearchGuild()
    {

        DestroyGuildPanel();

        var bro = Backend.RandomInfo.GetRandomData(RandomType.Guild,"afc72af0-4825-11ef-a645-1f423be8767b",Random.Range(0,1000000),2,5);
        if(bro.IsSuccess())
        {
            for(int i=0;i<bro.GetReturnValuetoJSON()["rows"].Count;i++)
            {
                string guildName = bro.GetReturnValuetoJSON()["rows"][i]["guildName"].ToString();
                string guildInDate = bro.GetReturnValuetoJSON()["rows"][i]["guildInDate"].ToString();

                GuildDB.GetGuildInfoV3Use();
                var bro2 = Backend.Guild.GetGuildInfoV3(guildInDate);
                if(!bro2.IsSuccess())
                {
                    Debug.Log(bro2.GetStatusCode());
                    return;
                }

                GameObject obj = Instantiate(guildPanel,guildPanel.transform.parent);

                int memberCount = int.Parse(bro2.GetReturnValuetoJSON()["guild"]["memberCount"]["N"].ToString());
                bool autoJoin = bool.Parse(bro2.GetReturnValuetoJSON()["guild"]["_immediateRegistration"]["BOOL"].ToString());
                int levelCut = int.Parse(bro2.GetReturnValuetoJSON()["guild"]["guildCutLevel"]["N"].ToString());
                string guildDesc = bro2.GetReturnValuetoJSON()["guild"]["desc"]["S"].ToString();

                
                
                string rank;
                try
                {
                    rank = (Backend.URank.Guild.GetGuildRank("019746c3-5240-711f-b36f-3fb992b8ffd9",guildInDate).Rows()[0]["rank"]["N"].ToString());
                }
                catch
                {
                    rank = "?";
                }
                obj.SetActive(true);

                obj.GetComponent<FindGuildObj>().Init(guildName,"1","마스터 : "+bro2.GetReturnValuetoJSON()["guild"]["masterNickname"]["S"].ToString(),rank+"위",memberCount+"/"+GuildDB.GuildMemberMaxCount,guildInDate,guildDesc,levelCut,autoJoin);    

            }
        }
        else
        {
            Debug.Log(bro.GetStatusCode());
        }
    }
    void DestroyGuildPanel()
    {
        for(int i=1;i<guildPanel.transform.parent.childCount;i++)
        {
            Destroy(guildPanel.transform.parent.GetChild(i).gameObject);
        }
    }
    public void SearchGuildToName()
    {
        string str = searchInput.text;
        DestroyGuildPanel();

        GuildDB.GetGuildIndateByGuildNameV3Use();
        var bro = Backend.Guild.GetGuildIndateByGuildNameV3(str);
        if(bro.IsSuccess())
        {
            string guildInDate = bro.GetReturnValuetoJSON()["guildInDate"]["S"].ToString();
            GuildDB.GetGuildInfoV3Use();
            var bro2 = Backend.Guild.GetGuildInfoV3(guildInDate); 
            if(!bro2.IsSuccess())
            {
                Debug.Log(bro2.GetStatusCode());
                return;
            }

        
                int memberCount = int.Parse(bro2.GetReturnValuetoJSON()["guild"]["memberCount"]["N"].ToString());
                bool autoJoin = bool.Parse(bro2.GetReturnValuetoJSON()["guild"]["_immediateRegistration"]["BOOL"].ToString());
                int levelCut = int.Parse(bro2.GetReturnValuetoJSON()["guild"]["guildCutLevel"]["N"].ToString());
                string guildDesc = bro2.GetReturnValuetoJSON()["guild"]["desc"]["S"].ToString();
                string rank;
                try
                {
                    rank = (Backend.URank.Guild.GetGuildRank("019746c3-5240-711f-b36f-3fb992b8ffd9",guildInDate).Rows()[0]["rank"]["N"].ToString());
                }
                catch
                {
                    rank = "?";
                }
            GameObject obj = Instantiate(guildPanel,guildPanel.transform.parent);
            obj.SetActive(true);

            obj.GetComponent<FindGuildObj>().Init(str,"1","마스터 : " + bro2.GetReturnValuetoJSON()["guild"]["masterNickname"]["S"].ToString(),rank+"위",memberCount+"/"+GuildDB.GuildMemberMaxCount,guildInDate,guildDesc,levelCut,autoJoin);
        }
        else
        {
            Debug.Log(bro.GetStatusCode());
        }
    }
}
