using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System.Numerics;

public class NemoInfoDatabase : Database
{
    public enum NemoStatType
    {
        Damage,
        FinalDamage,
        SkillDamage,
        AttackSpeed,
        SkillCoolTime,
        CriticalChance,
        CriticalDamage,
        Guard,
        IgnoreGuard,
        Hp,
        Speed,
        Range
    }

    public struct NemoGradeData
    {
        public int grade;
        public float ratio;
        public int reqPiece;
        public int additional_hp;
        public int additional_att;
    }

    public struct NemoLevelData
    {
        public int level;
        public int reqExp;
        public int hp;
        public int att;
    }

    public struct NemoInfoData
    {
        public int id;
        public string name;
        public int grade;
        public string image;
        public string description;
        public string[] nemoSkillDescription;
        /// <summary>미출시(nemo_info.csv hidden=1). 뽑기·선택권·확률표(GetNemoByRarity)에서 빠진다. 도감·편성 등 다른 곳은 그대로.</summary>
        public bool hidden;
    }

    [System.Serializable]
    public struct NemoStatData
    {
        public float damage;
        public float finalDamage;
        public float[] skillDamage;
        public float attackSpeed;
        public float[] skillCoolTime;
        public float criticalChance;
        public float criticalDamage;
        public float guard;
        public float ignoreGuard;
        public float hp;
        public float finalHp;
        public float speed;
        public float range;
        public float attFactor;
        public float hpFactor;
        public float hpDrain;
        public float hpRegen;
        public float size;

        public static NemoStatData operator +(NemoStatData a, NemoStatData b)
        {
            if(a.skillDamage == null)
            {
                a.skillDamage = new float[3]{0,0,0};
            }
            float[] skillDamage = new float[a.skillDamage.Length];
            if (b.skillDamage != null)
            {
                for (int i = 0; i < a.skillDamage.Length; ++i)
                {
                    skillDamage[i] = a.skillDamage[i] + b.skillDamage[i];
                }
            }
            else
            {
                for (int i = 0; i < a.skillDamage.Length; ++i)
                {
                    skillDamage[i] = a.skillDamage[i];
                }
            }
            if(a.skillCoolTime == null)
            {
                a.skillCoolTime = new float[3]{0,0,0};
            }
            float[] skillCoolTime = new float[a.skillCoolTime.Length];
            if (b.skillCoolTime != null)
            {
                for (int i = 0; i < a.skillCoolTime.Length; ++i)
                {
                    skillCoolTime[i] = a.skillCoolTime[i] + b.skillCoolTime[i];
                }
            }
            else
            {
                for (int i = 0; i < a.skillCoolTime.Length; ++i)
                {
                    skillCoolTime[i] = a.skillCoolTime[i];
                }
            }
            return new NemoStatData()
            {
                damage = a.damage + b.damage,
                finalDamage = a.finalDamage + b.finalDamage,
                attackSpeed = a.attackSpeed + b.attackSpeed,
                skillDamage = skillDamage,
                skillCoolTime = skillCoolTime,
                criticalChance = a.criticalChance + b.criticalChance,
                criticalDamage = a.criticalDamage + b.criticalDamage,
                guard = a.guard + b.guard,
                ignoreGuard = a.ignoreGuard + b.ignoreGuard,
                hp = a.hp + b.hp,
                finalHp = a.finalHp + b.finalHp,
                speed = a.speed + b.speed,
                range = a.range + b.range,
                size = a.size + b.size,
                hpDrain = a.hpDrain + b.hpDrain,
                hpRegen = a.hpRegen + b.hpRegen
            };
        }

        public static NemoStatData operator -(NemoStatData a, NemoStatData b)
        {
            float[] skillDamage = new float[a.skillDamage.Length];
            for(int i = 0; i < a.skillDamage.Length; ++i)
            {
                skillDamage[i] = a.skillDamage[i] - b.skillDamage[i];
            }
            float [] skillCoolTime = new float[a.skillCoolTime.Length];
            for(int i = 0; i < a.skillCoolTime.Length; ++i)
            {
                skillCoolTime[i] = a.skillCoolTime[i] - b.skillCoolTime[i];
            }
            return new NemoStatData()
            {
                damage = a.damage - b.damage,
                finalDamage = a.finalDamage - b.finalDamage,
                attackSpeed = a.attackSpeed - b.attackSpeed,
                skillDamage = skillDamage,
                skillCoolTime = skillCoolTime,
                criticalChance = a.criticalChance - b.criticalChance,
                criticalDamage = a.criticalDamage - b.criticalDamage,
                guard = a.guard - b.guard,
                ignoreGuard = a.ignoreGuard - b.ignoreGuard,
                hp = a.hp - b.hp,
                finalHp = a.finalHp - b.finalHp,
                speed = a.speed - b.speed,
                range = a.range - b.range,
                size = a.size - b.size,
                hpDrain = a.hpDrain - b.hpDrain,
                hpRegen = a.hpRegen - b.hpRegen
            };
        }
        public static NemoStatData operator /(NemoStatData a, float b)
        {
            float[] skillDamage = new float[a.skillDamage.Length];
            for(int i = 0; i < a.skillDamage.Length; ++i)
            {
                skillDamage[i] = a.skillDamage[i] / b;
            }
            float [] skillCoolTime = new float[a.skillCoolTime.Length];
            for(int i = 0; i < a.skillCoolTime.Length; ++i)
            {
                skillCoolTime[i] = a.skillCoolTime[i] / b;
            }
            return new NemoStatData()
            {
                damage = a.damage / b,
                finalDamage = a.finalDamage / b,
                attackSpeed = a.attackSpeed / b,
                skillDamage = skillDamage,
                skillCoolTime = skillCoolTime,
                criticalChance = a.criticalChance / b,
                criticalDamage = a.criticalDamage / b,
                guard = a.guard / b,
                ignoreGuard = a.ignoreGuard / b,
                hp = a.hp / b,
                finalHp = a.finalHp / b,
                speed = a.speed / b,
                range = a.range / b,
                size = a.size / b,
                hpDrain = a.hpDrain / b,
                hpRegen = a.hpRegen / b
            };
        }
        public static bool operator ==(NemoStatData a, NemoStatData b)
        {
            return a.damage == b.damage &&
                a.finalDamage == b.finalDamage &&
                a.attackSpeed == b.attackSpeed &&
                a.skillDamage == b.skillDamage &&
                a.skillCoolTime == b.skillCoolTime &&
                a.criticalChance == b.criticalChance &&
                a.criticalDamage == b.criticalDamage &&
                a.guard == b.guard &&
                a.ignoreGuard == b.ignoreGuard &&
                a.hp == b.hp &&
                a.finalHp == b.finalHp &&
                a.speed == b.speed &&
                a.range == b.range &&
                a.size == b.size &&
                a.hpDrain == b.hpDrain &&
                a.hpRegen == b.hpRegen;
        }
        public static bool operator !=(NemoStatData a, NemoStatData b)
        {
            return a.damage != b.damage ||
                a.finalDamage != b.finalDamage ||
                a.attackSpeed != b.attackSpeed ||
                a.skillDamage != b.skillDamage ||
                a.skillCoolTime != b.skillCoolTime ||
                a.criticalChance != b.criticalChance ||
                a.criticalDamage != b.criticalDamage ||
                a.guard != b.guard ||
                a.ignoreGuard != b.ignoreGuard ||
                a.hp != b.hp ||
                a.finalHp != b.finalHp ||
                a.speed != b.speed ||
                a.range != b.range ||
                a.size != b.size ||
                a.hpDrain != b.hpDrain ||
                a.hpRegen != b.hpRegen;
        }
    }
    private Dictionary<int, NemoGradeData> gradeRatio = new Dictionary<int, NemoGradeData>();
    private Dictionary<int, float> levelRatio = new Dictionary<int, float>();
    private Dictionary<int, NemoLevelData> nemoLevelDataDic = new Dictionary<int, NemoLevelData>();
    private Dictionary<int, NemoInfoData> nemoInfoDataDic = new Dictionary<int, NemoInfoData>();
    public Dictionary<int, NemoInfoData> NemoInfoDataDic
    {
        get{ return nemoInfoDataDic; }
    }
    private Dictionary<(int id, int level), NemoStatData> nemoDefaultStatDataDic = new Dictionary<(int id, int level), NemoStatData>();
    private Dictionary<GachaRatioInfoDatabase.Rarity, NemoInfoData[]> nemoByRarityCache = new Dictionary<GachaRatioInfoDatabase.Rarity, NemoInfoData[]>();

    public NemoInfoDatabase()
    {
        LoadInfoData();
        //LoadInfoData("Table/nemo_info_enemy");
        LoadStatData("Table/nemo_stat_info");
        LoadStatData("Table/nemo_enemy_stat_info");
        LoadLevelData();
        LoadGradeRatio();
        // LoadLevelRatio();
    }

    public NemoInfoData[] GetNemoInfoDatas()
    {
        return nemoInfoDataDic.Values.ToArray();
    }

    public bool HasNemoInGame(int id)
    {
        return nemoInfoDataDic.ContainsKey(id);
    }

    private void LoadGradeRatio()
    {
        var table = ReadResource("Table/grade_ratio_info");
        
        for(int i = 0; i < table.Count; ++i)
        {
            int grade = GetInt(table[i], "grade");
            float ratio = GetFloat(table[i], "power_ratio");
            int reqPiece = GetInt(table[i], "req_piece");
            int additionalHp = GetInt(table[i], "additional_hp");
            int additionalAtt = GetInt(table[i], "additional_att");
            
            gradeRatio.Add(grade, new NemoGradeData()
            {
                grade = grade,
                ratio = ratio,
                reqPiece = reqPiece,
                additional_hp = additionalHp,
                additional_att = additionalAtt
            });
        }
    }

    public NemoGradeData GetGradeRatio(int grade)
    {
        if(!gradeRatio.ContainsKey(grade))
        {
            return new NemoGradeData();
        }
        return gradeRatio[grade];
    }

    public float GetLevelRatio(int level)
    {
        if(!levelRatio.ContainsKey(level))
        {
            return 1;
        }
        return levelRatio[level];
    }

    private void LoadLevelRatio()
    {
        var table = ReadResource("Table/level_ratio_info");
        
        for(int i = 0; i < table.Count; ++i)
        {
            int level = GetInt(table[i], "level");
            float ratio = GetFloat(table[i], "ratio");
            
            levelRatio.Add(level, ratio);
        }
    }

    public int GetRequireExp(int level)
    {
        if(!nemoLevelDataDic.ContainsKey(level))
        {
            return 9999999;
        }
        return nemoLevelDataDic[level].reqExp <= 0 ? 9999999 : nemoLevelDataDic[level].reqExp;
    }

    public int GetNemoCount()
    {
        return nemoInfoDataDic.Count;
    }

    public NemoInfoData GetNemoInfo(int id)
    {
        if(!nemoInfoDataDic.ContainsKey(id))
        {
            return new NemoInfoData();
        }
        return nemoInfoDataDic[id];
    }

    public NemoStatData GetNemoDefaultStat(int id)
    {
        if(!nemoDefaultStatDataDic.ContainsKey((id, 1)))
        {
            return  NemoStageStatGetter.GetNull();
        }
        return nemoDefaultStatDataDic[(id, 1)];
    }

    public void LoadLevelData()
    {
        var table = ReadResource("Table/level_ratio_info");
        
        for(int i = 0; i < table.Count; ++i)
        {
            int level = GetInt(table[i], "level");
            int reqExp = GetInt(table[i], "req_exp");
            int hp = GetInt(table[i], "HP");
            int att = GetInt(table[i], "ATT");
            
            nemoLevelDataDic.Add(level, new NemoLevelData()
            {
                level = level,
                reqExp = reqExp,
                hp = hp,
                att = att
            });
        }
    }

    public NemoLevelData GetNemoLevelData(int level)
    {
        if(!nemoLevelDataDic.ContainsKey(level))
        {
            return new NemoLevelData();
        }
        return nemoLevelDataDic[level];
    }

    public NemoGradeData GetNemoGradeData(int grade)
    {
        if(!gradeRatio.ContainsKey(grade))
        {
            return new NemoGradeData();
        }
        return gradeRatio[grade];
    }

    public NemoInfoData[] GetNemoByRarity(GachaRatioInfoDatabase.Rarity rarity)
    {
        if(nemoByRarityCache.ContainsKey(rarity))
        {
            return nemoByRarityCache[rarity];
        }

        List<NemoInfoData> nemoInfoDatas = nemoInfoDataDic.Values.ToList();
        List<NemoInfoData> rarityNemoInfoDatas = nemoInfoDatas.FindAll(x => x.grade == (int)rarity && !x.hidden);

        nemoByRarityCache.Add(rarity, rarityNemoInfoDatas.ToArray());
        return nemoByRarityCache[rarity];
    }

    public void LoadInfoData(string address = "Table/nemo_info")
    {
        var table = ReadResource(address);
        
        for(int i = 0; i < table.Count; ++i)
        {
            int id = GetInt(table[i], "id");   
            int grade = GetInt(table[i], "grade");
            string name = GetString(table[i], "name");
            string image = GetString(table[i], "image");
            string description = GetString(table[i], "description");
            // hidden 열은 신규 유닛 행에만 있다(기존 행은 비어 있어 0 = 출시).
            bool hidden = table[i].ContainsKey("hidden") && !string.IsNullOrEmpty(table[i]["hidden"].ToString()) && GetInt(table[i], "hidden") == 1;
            
            nemoInfoDataDic.Add(id, new NemoInfoData()
            {
                hidden = hidden,
                id = id,
                name = name,
                grade = grade + 1,
                image = image,
                description = description,
                nemoSkillDescription = new string[3]
            });
        }
    }

    public void LoadStatData(string tableName)
    {
        var table = ReadResource(tableName);
        
        for(int i = 0; i < table.Count; ++i)
        {
            int id = GetInt(table[i], "id");   
            // int level = GetInt(table[i], "level");
            int level = 1;
            float attFactor = GetFloat(table[i], "unit_ATTP_FACTOR");
            float speed = GetFloat(table[i], "unit_base_SPEED");
            float attackSpeed = GetFloat(table[i], "unit_base_ATTS");
            // float skillCoolTime = GetFloat(table[i], "skill_cool_time");
            // float criticalChance = GetFloat(table[i], "critical_chance");
            // float criticalDamage = GetFloat(table[i], "critical_damage");
            // float defense = GetFloat(table[i], "defense");
            float hpFactor = GetFloat(table[i], "unit_HP_FACTOR");
            float range = GetFloat(table[i], "unit_base_RANGE");

            string skillDescription1 = GetString(table[i], "unit_skill1_effect");
            string skillDescription2 = GetString(table[i], "unit_skill2_effect");
            string skillDescription3 = GetString(table[i], "unit_skill3_effect");

            if(nemoInfoDataDic.ContainsKey(id))
            {
                nemoInfoDataDic[id].nemoSkillDescription[0] = skillDescription1;
                nemoInfoDataDic[id].nemoSkillDescription[1] = skillDescription2;
                nemoInfoDataDic[id].nemoSkillDescription[2] = skillDescription3;
            }
            
            nemoDefaultStatDataDic.Add((id, level), new NemoStatData()
            {
                attFactor = attFactor,
                speed = speed,
                attackSpeed = attackSpeed,
                skillDamage = new float[3]{0,0,0},
                skillCoolTime = new float[3]{0,0,0},
                criticalChance = 10,
                criticalDamage = 50,
                guard = 0,
                hpFactor = hpFactor,
                range = range,
                ignoreGuard = 0,
                finalDamage = 1,
                finalHp = 1,
                size = 1,
                hpDrain = 0,
                hpRegen = 0
            });
        }
    }
    
    /// <summary>
    /// 해당 유닛이 레벨업을 할 수 있는지 확인하고, 레벨업을 진행합니다.
    /// </summary>
    /// <returns>
    /// 해당 유닛이 레벨업을 했을 경우 true, 아닐 경우 false
    /// </returns>
    public bool ValidateLevelUp(ref int level, ref BigInteger exp)
    {
        int prevLevel = level;

        while (nemoLevelDataDic.TryGetValue(level, out var row))
        {
            if(UserNemoDB.MAX_LEVEL <= level)
            {  
                break;
            }

            int requireExp = row.reqExp;
            if (exp < requireExp)
                break;
            level += 1;
            exp -= requireExp;
        }
        return prevLevel < level;
    }

    public int GetReqPieceForGradeUp(int nemoId)
    {
        if(DatabaseCenter.IsRegistered(typeof(UserNemoDB)))
        {
            UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
            return GetReqPieceForGradeUp(nemoId, userNemoDB.GetNemoGrade(nemoId));
        }
        return int.MaxValue;
    }

    public int GetReqPieceForGradeUp(int nemoId, int grade)
    {
        if(!gradeRatio.ContainsKey(grade))
        {
            return int.MaxValue;
        }
        
        int originStar = GetNemoInfo(nemoId).grade;
        int req = gradeRatio[grade].reqPiece;

        if(originStar == 4)
        {
            return req * 2;
        }
        return req;
    }
}
