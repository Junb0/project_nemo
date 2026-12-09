 using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillInfoDatabase : Database
{
    //unit_name,skill1_cooltime,skill1-1_factor,skill1-2_factor,skill1-3_factor,skill2_cooltime,skill2-1_factor,skill2-2_factor,skill2-3_factor,skill3_cooltime,skill3-1_factor,skill3-2_factor,skill3-3_factor,,unit_name,unit_skill1_effect,unit_skill2_effect,unit_skill3_effect,id
    [System.Serializable]
    public class SkillInfo
    {
        public string unit_name;
        public float skill1_cooltime;
        public float[] skill1_1_factor;
        public float[] skill1_2_factor;
        public float[] skill1_3_factor;
        public float skill2_cooltime;
        public float[] skill2_1_factor;
        public float[] skill2_2_factor;
        public float[] skill2_3_factor;
        public float skill3_cooltime;
        public float[] skill3_1_factor;
        public float[] skill3_2_factor;
        public float[] skill3_3_factor;
        public SkillScription skillScription;
        public int id;

        public string GetName(int skillIndex)
        {
            switch(skillIndex)
            {
                case 0:
                    return skillScription.unit_skill1_name;
                case 1:
                    return skillScription.unit_skill2_name;
                case 2:
                    return skillScription.unit_skill3_name;
                default:
                    return "";
            }
        }
        
        public string GetCoolTime(int skillIndex)
        {
            switch (skillIndex)
            {
                case 0:
                    return skill1_cooltime.ToString();
                case 1:
                    return skill2_cooltime.ToString();
                case 2:
                    return skill3_cooltime.ToString();
                default:
                    return "";
            }
        }

        public string GetEffect(int skillIndex, int grade)
        {
            string effect = "";
            int factorLevel = GetFactorLevelToGrade(grade);
            switch (skillIndex)
            {
                case 0:
                    effect = skillScription.unit_skill1_effect;
                    break;
                case 1:
                    effect = skillScription.unit_skill2_effect;
                    break;
                case 2:
                    effect = skillScription.unit_skill3_effect;
                    break;
            }

            if (string.IsNullOrEmpty(effect))
            {
                return "";
            }

            for (int j = 0; j < 3; ++j)
            {
                //(skill2-1_factor)
                effect = effect.Replace("(skill" + (skillIndex + 1) + "-" + (j + 1) + "_factor)", GetFactor(skillIndex, j + 1, factorLevel).ToString());
            }

            return effect;
        }
        

        public float GetFactor(int skill, int factorIndex, int level)
        {
            switch (skill)
            {
                case 0:
                    switch (factorIndex)
                    {
                        case 1:
                            if (skill1_1_factor.Length <= level)
                            {
                                return 0;
                            }
                            return skill1_1_factor[level];
                        case 2:
                            if (skill1_2_factor.Length <= level)
                            {
                                return 0;
                            }
                            return skill1_2_factor[level];
                        case 3:
                            if (skill1_3_factor.Length <= level)
                            {
                                return 0;
                            }
                            return skill1_3_factor[level];
                    }
                    break;
                case 1:
                    switch (factorIndex)
                    {
                        case 1:
                            if (skill2_1_factor.Length <= level)
                            {
                                return 0;
                            }
                            return skill2_1_factor[level];
                        case 2:
                            if (skill2_2_factor.Length <= level)
                            {
                                return 0;
                            }
                            return skill2_2_factor[level];
                        case 3:
                            if (skill2_3_factor.Length <= level)
                            {
                                return 0;
                            }
                            return skill2_3_factor[level];
                    }
                    break;
                case 2:
                    switch (factorIndex)
                    {
                        case 1:
                            if (skill3_1_factor.Length <= level)
                            {
                                return 0;
                            }
                            return skill3_1_factor[level];
                        case 2:
                            if (skill3_2_factor.Length <= level)
                            {
                                return 0;
                            }
                            return skill3_2_factor[level];
                        case 3:
                            if (skill3_3_factor.Length <= level)
                            {
                                return 0;
                            }
                            return skill3_3_factor[level];
                    }
                    break;
            }

            return 0;
        }

        public int GetFactorLevelToGrade(int grade)
        {
            switch(grade)
            {
                case 0:
                case 1:
                case 2:
                    return 0;
                case 3:
                    return 1;
                case 4:
                    return 2;
                case 5:
                case 6:
                case 7:
                case 8:
                case 9:
                case 10:
                case 11:
                case 12:
                case 13:
                case 14:
                case 15:
                    return 2;
                default:
                    return 0;
            }
        }
    }

    [System.Serializable]
    public class SkillScription
    {
        [CSVColumn] public int unit_id;
        [CSVColumn] public string unit_skill1_name;
        [CSVColumn] public string unit_skill1_effect;
        [CSVColumn] public string unit_skill2_name;
        [CSVColumn] public string unit_skill2_effect;
        [CSVColumn] public string unit_skill3_name;
        [CSVColumn] public string unit_skill3_effect;
    }

    public Dictionary<int, SkillInfo> dataBase = new Dictionary<int, SkillInfo>();
    public Dictionary<int, SkillScription> skillScription = new Dictionary<int, SkillScription>();

    public SkillInfoDatabase()
    {
        var table = ReadResource("Table/skill_info");

        foreach(var row in table)
        {
            SkillInfo info = new SkillInfo();
            info.unit_name = GetString(row, "unit_name");
            info.skill1_cooltime = GetFloat(row, "skill1_cooltime");
            info.skill1_1_factor = GetFloatArray(row, "skill1-1_factor", "/");
            info.skill1_2_factor = GetFloatArray(row, "skill1-2_factor", "/");
            info.skill1_3_factor = GetFloatArray(row, "skill1-3_factor", "/");
            info.skill2_cooltime = GetFloat(row, "skill2_cooltime");
            info.skill2_1_factor = GetFloatArray(row, "skill2-1_factor", "/");
            info.skill2_2_factor = GetFloatArray(row, "skill2-2_factor", "/");
            info.skill2_3_factor = GetFloatArray(row, "skill2-3_factor", "/");
            info.skill3_cooltime = GetFloat(row, "skill3_cooltime");
            info.skill3_1_factor = GetFloatArray(row, "skill3-1_factor", "/");
            info.skill3_2_factor = GetFloatArray(row, "skill3-2_factor", "/");
            info.skill3_3_factor = GetFloatArray(row, "skill3-3_factor", "/");
            info.id = GetInt(row, "id");

            dataBase.Add(info.id, info);
        }
    
        var scriptionTable = TableManager.Get<SkillScription>("Table/nemo_skill");

        foreach(var row in scriptionTable)
        {
            skillScription.Add(row.unit_id, row);
            if(!dataBase.ContainsKey(row.unit_id))
            {
                continue;
            }
            dataBase[row.unit_id].skillScription = row;
        }
    }


    public SkillInfo GetSkillInfo(int nemoId)
    {
        SkillInfo skillInfos = dataBase[nemoId];
        if(skillInfos == null)
        {
            return null;
        }
        return skillInfos;
    }

    public static bool IsUnlock(int skillIndex, int grade)
    {
        switch(skillIndex)
        {
            case 0:
                return grade >= 0;
            case 1:
                return grade >= 2;
            case 2:
                return grade >= 3;
        }

        return false;
    }
}
