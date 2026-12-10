using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using OutGameValueType = OutGameValueDatabase.OutGameValueType;

public class NemoStatGetter
{
    /*
    네모 기본 체력 : 각 네모마다 부여된 기본 체력
    레어도 체력 배율 : 네모의 현재 레어도에 따라 적용되는 체력 배율
    레벨 체력 배율 : 현재 레벨에 따라 적용되는 체력 배율
    장비1 체력 : 장착중인 첫번째 장비에 포함된 체력 스탯
    장비2 체력 : 장착중인 두번째 장비에 포함된 체력 스탯
    체력 증가 %: 장비 추옵등에 있는 체력 증가%의 합

    인게임 실제 체력 : (네모 기본체력 + 장비1 체력 + 장비2 체력) * 레어도 체력 배율 * 레벨 체력 배율 * 체력 증가%
    */

    public static float GetHp(int nemoId, int grade, int level, float equipAdd, float hpPercent)
    {
        NemoInfoDatabase nemoInfoDatabase = DatabaseCenter.Get<NemoInfoDatabase>();
        NemoInfoDatabase.NemoInfoData nemoInfo = nemoInfoDatabase.GetNemoInfo(nemoId);
        NemoInfoDatabase.NemoStatData nemoStat = nemoInfoDatabase.GetNemoDefaultStat(nemoId);
        NemoInfoDatabase.NemoLevelData nemoLevelData = nemoInfoDatabase.GetNemoLevelData(level);
        NemoInfoDatabase.NemoGradeData nemoGradeData = nemoInfoDatabase.GetNemoGradeData(grade);
        OutGameValueDatabase outGameValueDatabase = DatabaseCenter.Get<OutGameValueDatabase>();
        float hpConst = (int)outGameValueDatabase.GetValue(OutGameValueType.MaxHpConst).value1;

        float baseHp = nemoStat.hpFactor * nemoLevelData.hp + nemoGradeData.additional_hp;
        float gradeHp = nemoGradeData.ratio;
        float levelHp = level;
        float equipHp = equipAdd;
        float hpIncreasePercent = hpPercent;

        float hp = (baseHp + equipHp) * hpIncreasePercent * gradeHp + hpConst;

        return hp;
    }

    /*
    ~데미지
    네모 기본 공격력 : 각 네모마다 부여된 기본 공격력
    레어도 공격력 배율 : 네모의 현재 레어도에 따라 적용되는 공격력 배율
    레벨 공격력 배율 : 네모의 현재 레벨에 따라 적용되는 공격력 배율
    크리티컬 확률 : 모든 유닛의 기본 크리확률은 25%. 크확 증가끼리는 합적용
    크리티컬 데미지 : 기본 크리데미지 150%, 크뎀 증가끼리는 합적용
    최종데미지 : 플레이어 특성, 스킬 효과 등으로 증가되는 최종뎀
    피해경감 : 피해경감 증가 끼리는 곱연산 (피해경감은 스킬 등으로만 나올예정)
    피해경감 무시 : 대상의 최종 피해경감에 곱연산으로 적용
    스킬 데미지 배율 : 각 스킬에 존재하는 데미지 배율
    장비 1 공격력 : 장착중인 첫번째 장비에 포함된 공격력 스탯
    장비 2 공격력 : 장착중인 두번째 장비에 포함된 공격력 스탯
    공격력 증가 % : 장비 추옵등에 있는 공격력증가%의 합

    데미지 적용 공식 : (네모 기본 공격력 + 장비1 공격력 + 장비2 공격력) * 레어도 공격력 배율 * 레벨 공격력 배율 * 크뎀 * 스킬뎀퍼 * 최종데미지 * (1 - 대상 피해경감 * (1 - 피해경감 무시))

    크뎀은 크리티컬 성공시만 적용
    */

    public static float GetDamage(int nemoId, int grade, int level, float damagePercent, NemoInfoDatabase.NemoStatData statData, float equipAdd)
    {
        NemoInfoDatabase nemoInfoDatabase = DatabaseCenter.Get<NemoInfoDatabase>();
        NemoInfoDatabase.NemoInfoData nemoInfo = nemoInfoDatabase.GetNemoInfo(nemoId);
        NemoInfoDatabase.NemoStatData nemoStat = nemoInfoDatabase.GetNemoDefaultStat(nemoId);
        NemoInfoDatabase.NemoLevelData nemoLevelData = nemoInfoDatabase.GetNemoLevelData(level);
        NemoInfoDatabase.NemoGradeData nemoGradeData = nemoInfoDatabase.GetNemoGradeData(grade);

        OutGameValueDatabase outGameValueDatabase = DatabaseCenter.Get<OutGameValueDatabase>();
        float damageConstAdd = (int)outGameValueDatabase.GetValue(OutGameValueType.AttackPowerConst).value1;

        float baseDamage = nemoLevelData.att * nemoStat.attFactor + nemoGradeData.additional_att;
        float gradeDamage = nemoGradeData.ratio;
        float levelDamage = nemoInfoDatabase.GetLevelRatio(level);
        
        float damageIncreasePercent = damagePercent;

        float damage = (baseDamage + equipAdd) * damageIncreasePercent * gradeDamage * levelDamage * statData.finalDamage + damageConstAdd;

        return damage;
    }

    public static NemoInfoDatabase.NemoStatData GetNemoStatData(int nemoId)
    {
        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        int level = userNemoDB.GetLevel(nemoId);
        int grade = userNemoDB.GetNemoGrade(nemoId);

        return GetNemoStatData(nemoId, level, grade);
    }

    public static NemoInfoDatabase.NemoStatData GetNemoStatData(int nemoId, int level = -1, int grade = -1)
    {
        NemoInfoDatabase.NemoStatData hapStat = GetNemoHapStat(nemoId, level, grade);
        if (!SteamMode.Enabled) // 스팀판은 보물 없음
            hapStat += GetAddPercentageStat(hapStat, GetTreasureStat(nemoId));
        // hapStat += GetAddPercentageStat(hapStat, NemoStatGetterCache.GetTreasureStatCache(nemoId));


        if(hapStat.size == 0)
        {
            hapStat.size = 1;
        }

        hapStat.finalDamage = hapStat.finalDamage / 100f + 1;

        return hapStat;
    }

    public static NemoInfoDatabase.NemoStatData GetNemoHapStat(int nemoId, int level = -1, int grade = -1, params Dictionary<OutGameValueType, float>[] addStats)
    {
        NemoInfoDatabase nemoInfoDatabase = DatabaseCenter.Get<NemoInfoDatabase>();
        NemoInfoDatabase.NemoStatData nemoStat = nemoInfoDatabase.GetNemoDefaultStat(nemoId);
        NemoInfoDatabase.NemoStatData parseStat = NemoStageStatGetter.GetNull();
        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();

        if(grade == -1)
        {
            grade = userNemoDB.GetNemoGrade(nemoId);
        }
        if(level == -1)
        {
            level = userNemoDB.GetLevel(nemoId);
        }
        if (SteamMode.Enabled) return GetSteamHapStat(nemoId, nemoStat, addStats);

        (float att, float hp) equipStat = GetEquipStat(nemoId);

        nemoStat.damage = GetDamage(nemoId, grade, level, 1, nemoStat, equipStat.att);
        nemoStat.hp = GetHp(nemoId, grade, level, equipStat.hp, 1);

        Dictionary<OutGameValueType, float> outGameStat = GetAddOutGameStat();
        Dictionary<OutGameValueType, float> nemoAbilityStat = GetAbilityStat(nemoId);
        // Dictionary<OutGameValueType, float> equipAddStat = GetAddStatToEquip(nemoId);
        Dictionary<OutGameValueType, float> equipGradeStat = GetAddStatToGrade(nemoId, nemoStat); // 해당부분에 장비와 함께 계산
        Dictionary<OutGameValueType, float> nemoStatToEquipOption = GetAddStatToEquipOption(nemoId, nemoStat);
        Dictionary<OutGameValueType, float> typeStat = GetTypeStat(nemoId);
        parseStat = nemoStat 
            + GetAddPercentageStat(nemoStat, outGameStat)
            + GetAddPercentageStat(nemoStat, nemoAbilityStat)
            + GetAddPercentageStat(nemoStat, equipGradeStat)
            + GetAddPercentageStat(nemoStat, nemoStatToEquipOption)
            + GetAddPercentageStat(nemoStat, typeStat);

        for(int i = 0; i < addStats.Length; ++i)
        {
            parseStat += GetAddPercentageStat(nemoStat, addStats[i]);
        }

        return parseStat;
    }

    /// <summary>
    /// 스팀판 기본 능력치(docs/steam/PLAN.md 2-9): 레벨 30 · 등급 3 · 장비 없음으로 고정하고, 잠재 · 장비 등급 · 장비 옵션은 뺀다.
    /// 아웃게임 % 합과 타입 %는 OutGameValueDatabase에서 오는데 스팀 모드에서는 연구소 노드만 들어간다. 여기에 숙련 %를 더한다.
    /// </summary>
    private static NemoInfoDatabase.NemoStatData GetSteamHapStat(int nemoId, NemoInfoDatabase.NemoStatData nemoStat, Dictionary<OutGameValueType, float>[] addStats)
    {
        nemoStat.damage = GetDamage(nemoId, SteamMeta.STAT_GRADE, SteamMeta.BASE_LEVEL, 1, nemoStat, 0);
        nemoStat.hp = GetHp(nemoId, SteamMeta.STAT_GRADE, SteamMeta.BASE_LEVEL, 0, 1);
        NemoInfoDatabase.NemoStatData parseStat = nemoStat
            + GetAddPercentageStat(nemoStat, GetAddOutGameStat())
            + GetAddPercentageStat(nemoStat, GetTypeStat(nemoId))
            + GetAddPercentageStat(nemoStat, SteamMeta.MasteryStat(nemoId))
            + GetAddPercentageStat(nemoStat, SteamLab.StatBonus())
            + GetAddPercentageStat(nemoStat, SteamMeta.CodexStat());
        for (int i = 0; i < addStats.Length; ++i)
            parseStat += GetAddPercentageStat(nemoStat, addStats[i]);
        return parseStat;
    }

    public static Dictionary<OutGameValueType, float> GetTypeStat(int nemoId)
    {
        NemoTypeInfoDatabase nemoTypeInfoDatabase = DatabaseCenter.Get<NemoTypeInfoDatabase>();
        NemoTypeInfoDatabase.NemoTypeInfo nemoTypeInfo = nemoTypeInfoDatabase.GetNemoTypeInfo(nemoId);

        string attackType = nemoTypeInfo.attackType.ToString();
        string roleType = nemoTypeInfo.roleType.ToString();

        OutGameValueDatabase outGameValueDatabase = DatabaseCenter.Get<OutGameValueDatabase>();
        Dictionary<OutGameValueType, float> values = new Dictionary<OutGameValueType, float>();
        OutGameValueDatabase.OutGameValueData attData = outGameValueDatabase.GetValue((OutGameValueType)Enum.Parse(typeof(OutGameValueType), attackType + "_AttackPower"));
        OutGameValueDatabase.OutGameValueData hpData = outGameValueDatabase.GetValue((OutGameValueType)Enum.Parse(typeof(OutGameValueType), attackType + "_MaxHP"));
        OutGameValueDatabase.OutGameValueData criRateData = outGameValueDatabase.GetValue((OutGameValueType)Enum.Parse(typeof(OutGameValueType), attackType + "_CriticalChance"));
        OutGameValueDatabase.OutGameValueData criDmgData = outGameValueDatabase.GetValue((OutGameValueType)Enum.Parse(typeof(OutGameValueType), attackType + "_CriticalDamage"));
        OutGameValueDatabase.OutGameValueData attackSpeedData = outGameValueDatabase.GetValue((OutGameValueType)Enum.Parse(typeof(OutGameValueType), attackType + "_AttackSpeed"));
        OutGameValueDatabase.OutGameValueData coolTimeData = outGameValueDatabase.GetValue((OutGameValueType)Enum.Parse(typeof(OutGameValueType), attackType + "_CoolTime"));
        OutGameValueDatabase.OutGameValueData skillDmgData = outGameValueDatabase.GetValue((OutGameValueType)Enum.Parse(typeof(OutGameValueType), attackType + "_SkillDamage"));
        //
        OutGameValueDatabase.OutGameValueData attData_Role = outGameValueDatabase.GetValue((OutGameValueType)Enum.Parse(typeof(OutGameValueType), roleType + "_AttackPower"));
        OutGameValueDatabase.OutGameValueData hpData_Role = outGameValueDatabase.GetValue((OutGameValueType)Enum.Parse(typeof(OutGameValueType), roleType + "_MaxHP"));
        OutGameValueDatabase.OutGameValueData criRateData_Role = outGameValueDatabase.GetValue((OutGameValueType)Enum.Parse(typeof(OutGameValueType), roleType + "_CriticalChance"));
        OutGameValueDatabase.OutGameValueData criDmgData_Role = outGameValueDatabase.GetValue((OutGameValueType)Enum.Parse(typeof(OutGameValueType), roleType + "_CriticalDamage"));
        OutGameValueDatabase.OutGameValueData attackSpeedData_Role = outGameValueDatabase.GetValue((OutGameValueType)Enum.Parse(typeof(OutGameValueType), roleType + "_AttackSpeed"));
        OutGameValueDatabase.OutGameValueData coolTimeData_Role = outGameValueDatabase.GetValue((OutGameValueType)Enum.Parse(typeof(OutGameValueType), roleType + "_CoolTime"));
        OutGameValueDatabase.OutGameValueData skillDmgData_Role = outGameValueDatabase.GetValue((OutGameValueType)Enum.Parse(typeof(OutGameValueType), roleType + "_SkillDamage"));


        OutGameValueDatabase.OutGameValueData allNemoCriDmgData = outGameValueDatabase.GetValue(OutGameValueType.AllNemoCriticalDamage_Hap);
        OutGameValueDatabase.OutGameValueData allNemoAttackSpeedData = outGameValueDatabase.GetValue(OutGameValueType.AllNemoAttackSpeed_Hap);

        OutGameValueDatabase.OutGameValueData allNemoAttData = outGameValueDatabase.GetValue(OutGameValueType.AllNemoAttackPower_Hap);
        OutGameValueDatabase.OutGameValueData allNemoHpData = outGameValueDatabase.GetValue(OutGameValueType.AllNemoMaxHP_Hap);
        OutGameValueDatabase.OutGameValueData allNemoCriRateData = outGameValueDatabase.GetValue(OutGameValueType.AllNemoCriticalChance_Hap);
        OutGameValueDatabase.OutGameValueData allNemoCoolTimeData = outGameValueDatabase.GetValue(OutGameValueType.AllNemoCoolTime_Hap);
        
        

        values.Add(OutGameValueType.AttackPower, attData.value1 + attData_Role.value1 + allNemoAttData.value1);
        values.Add(OutGameValueType.MaxHp, hpData.value1 + hpData_Role.value1 + allNemoHpData.value1);
        values.Add(OutGameValueType.CriticalRate, criRateData.value1 + criRateData_Role.value1 + allNemoCriRateData.value1);
        values.Add(OutGameValueType.CriticalDamage, criDmgData.value1 + criDmgData_Role.value1 + allNemoCriDmgData.value1);
        values.Add(OutGameValueType.AttackSpeed, attackSpeedData.value1 + attackSpeedData_Role.value1 + allNemoAttackSpeedData.value1);
        values.Add(OutGameValueType.SkillCoolTime, coolTimeData.value1 + coolTimeData_Role.value1 + allNemoCoolTimeData.value1);
        values.Add(OutGameValueType.SkillDamage, skillDmgData.value1 + skillDmgData_Role.value1);
        return values;
    }


    public static Dictionary<OutGameValueType, float> GetTreasureStat(int nemoId)
    {
        NemoTypeInfoDatabase nemoTypeInfoDatabase = DatabaseCenter.Get<NemoTypeInfoDatabase>();
        NemoTypeInfoDatabase.NemoRaceType nemoRaceType = nemoTypeInfoDatabase.GetNemoRaceType(nemoId);
        
        return GetTreasureStat(nemoRaceType);
    }

    public static Dictionary<OutGameValueType, float> GetTreasureStat(NemoTypeInfoDatabase.NemoRaceType raceType)
    {
        Dictionary<OutGameValueType, float> values = new Dictionary<OutGameValueType, float>();

        string hpKey = "RaceMaxHP_" + (int)raceType;
        string attKey = "RaceAttackPower_" + (int)raceType;

        OutGameValueDatabase outGameValueDatabase = DatabaseCenter.Get<OutGameValueDatabase>();

        OutGameValueType hpType = (OutGameValueType)Enum.Parse(typeof(OutGameValueType), hpKey);
        OutGameValueType attType = (OutGameValueType)Enum.Parse(typeof(OutGameValueType), attKey);

        OutGameValueDatabase.OutGameValueData hpData = outGameValueDatabase.GetValue(hpType);
        OutGameValueDatabase.OutGameValueData attData = outGameValueDatabase.GetValue(attType);

        //파싱용 딕셔너리
        values.Add(OutGameValueType.AttackPower, attData.value1 +  outGameValueDatabase.GetValue(OutGameValueType.AllNemoAttackPower).value1);
        values.Add(OutGameValueType.MaxHp, hpData.value1 + outGameValueDatabase.GetValue(OutGameValueType.AllNemoMaxHP).value1);
        values.Add(OutGameValueType.CriticalRate, outGameValueDatabase.GetValue(OutGameValueType.AllNemoCriticalChance).value1);
        values.Add(OutGameValueType.CriticalDamage, outGameValueDatabase.GetValue(OutGameValueType.AllNemoCriticalDamage).value1);
        // Debug.Log("보물: " + attData.value1 + "타입: " + (int)nemoRaceType);
        // Debug.Log("보물: " + outGameValueDatabase.GetValue(OutGameValueType.AllNemoAttackPower).value1);
        return values;
    }


    public static Dictionary<OutGameValueType, float> GetAbilityStat(int nemoId)
    {
        NemoAbilityDatabase nemoAbilityDatabase = DatabaseCenter.Get<NemoAbilityDatabase>();
        Dictionary<OutGameValueType, float> values = new Dictionary<OutGameValueType, float>();

        NemoAbilityInfoDatabase.NemoAbilityInfo[] abilityDatas = nemoAbilityDatabase.GetNowAbilityInfos(nemoId);
        
        for(int i = 0; i < abilityDatas.Length; ++i)
        {
            Dictionary<OutGameValueType, float> effectValues = abilityDatas[i].GetEffectValues();
            foreach (var kvp in effectValues)
            {
                if (!values.ContainsKey(kvp.Key))
                {
                    values.Add(kvp.Key, kvp.Value);
                }
                else
                {
                    values[kvp.Key] += kvp.Value;
                }
            }
        }

        return values;
    }

    public static Dictionary<OutGameValueType, float> GetAddOutGameStat()
    {
        OutGameValueDatabase outGameValueDatabase = DatabaseCenter.Get<OutGameValueDatabase>();
        Dictionary<OutGameValueType, float> values = new Dictionary<OutGameValueType, float>();
        for(int i = 1; i <= (int)OutGameValueType.HPRegen; ++i)
        {
            OutGameValueDatabase.OutGameValueData data = outGameValueDatabase.GetValue((OutGameValueType)i);
            values.Add((OutGameValueType)i, data.value1);
        }

        return values;
    }

    public static NemoInfoDatabase.NemoStatData GetAddPercentageStat(NemoInfoDatabase.NemoStatData originData, Dictionary<OutGameValueType, float> values)
    {
        NemoInfoDatabase.NemoStatData addData = new NemoInfoDatabase.NemoStatData()
        {
            damage = 0,
            hp = 0,
            attackSpeed = 0,
            criticalChance = 0,
            criticalDamage = 0,
            skillDamage = new float[3] { 0, 0, 0 },
            skillCoolTime = new float[3],
            finalDamage = 0,
            speed = 0,
            hpDrain = 0,
            hpRegen = 0,
            ignoreGuard = 0,
            size = 0,
        };
        OutGameValueType[] keys = values.Keys.ToArray();
        for(int i = 0; i < keys.Length; ++i)
        {
            ParseStat(ref addData, keys[i], values[keys[i]], originData);
        }

        return addData;
    }

    public static void ParseStat(ref NemoInfoDatabase.NemoStatData nemoStatData, OutGameValueType targetType, float value, NemoInfoDatabase.NemoStatData origin)
    {
        switch(targetType)
        {
            case OutGameValueType.AttackPowerAndMaxHP:
                nemoStatData.damage += origin.damage * value / 100f;
                nemoStatData.hp += origin.hp * value / 100f;
                break;
            case OutGameValueType.AttackPower:
                nemoStatData.damage += origin.damage * value / 100f;
                break;
            case OutGameValueType.AttackPowerConst:
                nemoStatData.damage += value;
                break;
            case OutGameValueType.MaxHpConst:
                nemoStatData.hp += value;
                break;
            case OutGameValueType.AttackSpeed:
                nemoStatData.attackSpeed += origin.attackSpeed * value / 100f;
                break;
            case OutGameValueType.CriticalRate:
                nemoStatData.criticalChance += value;
                break;
            case OutGameValueType.CriticalDamage:
                nemoStatData.criticalDamage += value;
                break;
            case OutGameValueType.SkillCoolTime:
                if(nemoStatData.skillCoolTime != null)
                {
                    nemoStatData.skillCoolTime[0] += value;
                    nemoStatData.skillCoolTime[1] += value;
                    nemoStatData.skillCoolTime[2] += value;
                }
                break;
            case OutGameValueType.FinalDamage:
                nemoStatData.finalDamage += value;
                break;
            case OutGameValueType.MoveSpeed:
                nemoStatData.speed += value;
                break;
            case OutGameValueType.MaxHp:
                nemoStatData.hp += origin.hp * value / 100f;
                break;
            case OutGameValueType.HpDrain:
                nemoStatData.hpDrain += value;
                break;
            case OutGameValueType.HPRegen:
                nemoStatData.hpRegen += value;
                break;
            case OutGameValueType.DamageIgnore:
                nemoStatData.ignoreGuard += value;
                break;
            case OutGameValueType.SkillDamage:
                if(nemoStatData.skillDamage != null)
                {
                    nemoStatData.skillDamage[0] += value;
                    nemoStatData.skillDamage[1] += value;
                    nemoStatData.skillDamage[2] += value;
                }
                break;
        }
    }

    public static Dictionary<OutGameValueType, float> GetAddStatToEquipOption(int nemoId, NemoInfoDatabase.NemoStatData originData)
    {
        Dictionary<OutGameValueType, float> values = new Dictionary<OutGameValueType, float>();
        UserEquipmentDB userEquipmentDB = DatabaseCenter.Get<UserEquipmentDB>();
        EquipmentInfoDatabase equipmentInfoDatabase = DatabaseCenter.Get<EquipmentInfoDatabase>();
        EquipmentData[] equips = userEquipmentDB.GetEquipmentDatas(nemoId);

        EquipAddOptionInfoDatabase equipAddOptionInfoDatabase = DatabaseCenter.Get<EquipAddOptionInfoDatabase>();

        for(int i = 0; i < equips.Length; ++i)
        {
            if(equips[i] == null)
            {
                continue;
            }
            EquipmentData equipData = equips[i];

            if(equipData.optionInfos == null)
            {
                continue;
            }
            for(int j = 0; j < equipData.optionInfos.Length; ++j)
            {
                if(equipData.optionInfos[j].id == 0)
                {
                    continue; // 옵션이 없는경우
                }
                (OutGameValueType optionType, float value) = equipAddOptionInfoDatabase.GetAddOption(equipData.optionInfos[j].id, equipData.optionInfos[j].optionGrade);
                if(!values.ContainsKey(optionType))
                {
                    values.Add(optionType, value);
                }
                else
                {
                    values[optionType] += value;
                }
                
            }
        }

        return values;
    }

    public static Dictionary<OutGameValueType, float> GetAddStatToGrade(int nemoId, NemoInfoDatabase.NemoStatData originData)
    {
        Dictionary<OutGameValueType, float> values = new Dictionary<OutGameValueType, float>();
        EquipmentInfoDatabase equipmentInfoDatabase = DatabaseCenter.Get<EquipmentInfoDatabase>();
        UserEquipmentDB userEquipmentDB = DatabaseCenter.Get<UserEquipmentDB>();
        EquipmentData[] equips = userEquipmentDB.GetEquipmentDatas(nemoId);

        for(int j = 0; j < equips.Length; ++j)
        {
            EquipmentData target = equips[j];
            if(target == null)
            {
                continue;
            }
            EquipmentGradeOptionInfo[] infoData = equipmentInfoDatabase.GetEquipmentGradeOptionInfos(target.equipmentId);

            for(int i = 0; i < infoData.Length; ++i)
            {
                if(!values.ContainsKey(infoData[i].equipmentGradeOption))
                {
                    values.Add(infoData[i].equipmentGradeOption, infoData[i].value);
                }
                else
                {
                    values[infoData[i].equipmentGradeOption] += infoData[i].value;
                }
            }
        }

        return values;
    }

    public static (float att, float hp) GetEquipStat(int nemoId)
    {
        float att = 0;
        float hp = 0;
        UserEquipmentDB userEquipmentDB = DatabaseCenter.Get<UserEquipmentDB>();
        EquipmentData[] equips = userEquipmentDB.GetEquipmentDatas(nemoId);
        
        EquipmentInfoDatabase equipmentInfoDatabase = DatabaseCenter.Get<EquipmentInfoDatabase>();

        for(int i = 0; i < equips.Length; ++i)
        {
            if(equips[i] == null)
            {
                continue;
            }
            EquipmentInfoDatabase.EquipmentInfoData equipInfo = equipmentInfoDatabase.GetEquipmentInfo(equips[i].equipmentId);
            att += equipmentInfoDatabase.GetEquipmentAttack(equips[i].equipmentId, equips[i].level, equipInfo.grade, equips[i].smeltingLevel);
            hp += equipmentInfoDatabase.GetEquipmentHP(equips[i].equipmentId, equips[i].level, equipInfo.grade, equips[i].smeltingLevel);
        }

        return (att, hp);
    }


    //"장비등을 포함한 공격력 = 총공격력
    // 장비등을 포함한 체력 = 총체력

    // ((총공격력  + 총공격력 * ((크뎀)/100) * (min(100,크확)/100)) / 0.12 + 총체력 / 5) * (1 + (별 개수 - 1)* 0.05)"
    public static int GetTotalPower(int nemoId)
    {
        if(nemoId == 0)
        {
            return 0;
        }
        return GetTotalPower(GetNemoStatData(nemoId), nemoId);
    }

    public static int GetTotalPower(NemoInfoDatabase.NemoStatData data, int nemoId)
    {
        NemoInfoDatabase nemoInfoDatabase = DatabaseCenter.Get<NemoInfoDatabase>();
        NemoInfoDatabase.NemoStatData nemoStat = nemoInfoDatabase.GetNemoDefaultStat(nemoId);
        int grade = DatabaseCenter.Get<UserNemoDB>().GetNemoGrade(nemoId)+1;

        data.damage /= nemoStat.attFactor;
        data.hp /= nemoStat.hpFactor;
        return (int)(((data.damage + data.damage * (data.criticalDamage / 100f) * (Math.Min(100, data.criticalChance) / 100f)) / 0.12f + data.hp / 5) * (1 + (grade - 1) * 0.05f));
    }
}
