using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static PlayerLevelInfoDatabase;

public class PlayerTitleInfoDatabase : Database
{
    public struct PlayerTitleInfo
    {
        //id	name	rarity	description
        public string name;
        public int rarity;
        public string description;
    }
    private Dictionary<int, PlayerTitleInfo> playerTitleInfoDic = new Dictionary<int, PlayerTitleInfo>();
    public Dictionary<int, PlayerTitleInfo> GetPlayerTitleInfoDic()
    {
        return playerTitleInfoDic;
    }
    public PlayerTitleInfoDatabase()
    {
        LoadInfoData();
    }
    public void LoadInfoData()
    {
        var table = ReadResource("Table/player_title_info");

        for (int i = 0; i < table.Count; ++i)
        {
            int id = GetInt(table[i], "title_id");
            string name = GetString(table[i], "name");
            int rarity = GetInt(table[i], "rarity");
            string description = GetString(table[i], "description");

            PlayerTitleInfo playerTitleInfo = new PlayerTitleInfo
            {
                name = name,
                rarity = rarity,
                description = description
            };
            playerTitleInfoDic.Add(id, playerTitleInfo);
        }
    }

}
