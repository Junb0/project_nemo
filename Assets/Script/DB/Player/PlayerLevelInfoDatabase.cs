using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PlayerLevelInfoDatabase : Database
{
    public struct PlayerLevelInfo
    {
        public int level;
        public int maxStamina;
        public int unlockContent;
        public int diaPerStamina;
        public int needExp;
        public int stackExp;
    }

    private Dictionary<int, PlayerLevelInfo> playerLevelInfoDic = new Dictionary<int, PlayerLevelInfo>();

    public PlayerLevelInfoDatabase()
    {
        LoadInfoData();
    }

    public PlayerLevelInfo GetPlayerLevelInfo(int level)
    {
        if (!playerLevelInfoDic.ContainsKey(level))
        {
            return new PlayerLevelInfo { level = 0 };
        }
        return playerLevelInfoDic[level];
    }

    public int GetRequireExp(int level)
    {
        if (!playerLevelInfoDic.ContainsKey(level))
        {
            return int.MaxValue;
        }
        return playerLevelInfoDic[level].needExp;
    }

    public void LoadInfoData()
    {
        var table = ReadResource("Table/player_level_info");

        for (int i = 0; i < table.Count; ++i)
        {
            int level = GetInt(table[i], "level");
            int maxStamina = GetInt(table[i], "max_stamina");
            int unlockContent = GetInt(table[i], "unlock_content");
            int diaPerStamina = GetInt(table[i], "dia_per_stamina");
            int needExp = GetInt(table[i], "need_exp");
            int stackExp = GetInt(table[i], "stack_exp");

            PlayerLevelInfo playerLevelInfo = new PlayerLevelInfo
            {
                level = level,
                maxStamina = maxStamina,
                unlockContent = unlockContent,
                diaPerStamina = diaPerStamina,
                needExp = needExp,
                stackExp = stackExp
            };
            playerLevelInfoDic.Add(playerLevelInfo.level, playerLevelInfo);
        }
    }

    public bool ValidateLevelUp(ref int level, ref int exp)
    {
        int prevLevel = level;
        while (playerLevelInfoDic.TryGetValue(level, out var row))
        {
            if(GetMaxLevel() <= level)
            {
                break;
            }
            int requireExp = row.needExp;
            if (exp < requireExp)
                break;
            level += 1;
            exp -= requireExp;
        }
        return prevLevel > level;
    }

    public int GetMaxStamina(int level)
    {
        if (!playerLevelInfoDic.ContainsKey(level))
        {
            return 0;
        }
        return playerLevelInfoDic[level].maxStamina;
    }

    public int GetMaxLevel()
    {
        if (playerLevelInfoDic.Count == 0)
        {
            return 0;
        }
        return playerLevelInfoDic.Select(x => x.Value.level).Max();
    }
}
