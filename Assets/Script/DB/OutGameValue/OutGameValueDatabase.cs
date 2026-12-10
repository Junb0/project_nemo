using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using UniRx;

public class OutGameValueDatabase : Database
{
    public struct OutGameValueData
    {
        public float value1;
        public float value2;
        public float value3;

        public static OutGameValueData operator +(OutGameValueData a, OutGameValueData b)
        {
            return new OutGameValueData
            {
                value1 = a.value1 + b.value1,
                value2 = a.value2 + b.value2,
                value3 = a.value3 + b.value3
            };
        }
        public static OutGameValueData operator -(OutGameValueData a, OutGameValueData b)
        {
            return new OutGameValueData
            {
                value1 = a.value1 - b.value1,
                value2 = a.value2 - b.value2,
                value3 = a.value3 - b.value3
            };
        }
    }

    public enum OutGameValueType
    {
        // 0 ~ 15 : Player
        None = 0,
        AttackPower = 1,
        CriticalRate = 2,
        CriticalDamage = 3,
        SkillDamage = 4,
        MaxHp = 5,
        AttackSpeed = 6,
        SkillCoolTime = 7,
        FinalDamage = 8,
        HpDrain = 9,
        AttackPowerAndMaxHP = 10,
        MoveSpeed = 11,
        DamageIgnore = 12,
        HPRegen = 13,


        // 16 ~ 30 : Stage
        GetMana = 16, // 마나 획득량 %
        BlessingCountUp = 17, // 축복 재설정 횟수

        AttackPowerConst = 19, // 공격력 상수
        MaxHpConst = 20, // 최대 체력 상수
        AllNemoAttackPower_Hap = 21,//합스텟
        AllNemoMaxHP_Hap = 22,//합스텟
        AllNemoCriticalDamage_Hap = 23,//합스텟
        AllNemoAttackSpeed_Hap = 24,//합스텟
        AllNemoCriticalChance_Hap = 25,//합스텟
        AllNemoCoolTime_Hap = 26,//합스텟

        // 31 ~ 60

        AddGold = 30,
        AddNemoEXP = 31,
        DockBoxRarityUp = 50,
        ShopRefreshCount = 60,


        Melee_AttackPower = 61,
        Melee_MaxHP = 62,
        Melee_CriticalChance = 63,
        Melee_CriticalDamage = 64,
        Melee_SkillDamage = 65,
        Melee_AttackSpeed = 66,
        Melee_CoolTime = 67,
        Range_AttackPower = 68,
        Range_MaxHP = 69,
        Range_CriticalChance = 70,
        Range_CriticalDamage = 71,
        Range_AttackSpeed = 72,
        Range_CoolTime = 73,
        Range_SkillDamage = 74,
        Tank_AttackPower = 75,
        Tank_MaxHP = 76,
        Tank_CriticalDamage = 77,
        Tank_AttackSpeed = 78,
        Tank_CriticalChance = 79,
        Tank_CoolTime = 80,
        Tank_SkillDamage = 81,
        Dealer_AttackPower = 82,
        Dealer_MaxHP = 83,
        Dealer_CriticalChance = 84,
        Dealer_CriticalDamage = 85,
        Dealer_AttackSpeed = 86,
        Dealer_CoolTime = 87,
        Dealer_SkillDamage = 88,
        Support_AttackPower = 89,
        Support_MaxHP = 90,
        Support_CriticalChance = 91,
        Support_CriticalDamage = 92,
        Support_AttackSpeed = 93,
        Support_CoolTime = 94,
        Support_SkillDamage = 95,
        
        //100 ~ 130 : Tower
        LeapCountProd = 100,
        AllLeapCountProd = 101,
        WaterMaxTime = 102,
        UnboxingPowerMax = 103,
        UnboxingDustAddPer = 104,
        UnboxingPowerTime = 105,
        Plant0LeapCountProd = 106,
        Plant1LeapCountProd = 107,
        Plant2LeapCountProd = 108,
        Plant3LeapCountProd = 109,
        Plant4LeapCountProd = 110,
        Plant5LeapCountProd = 111,

        RaceAttackPower_1 = 119,
        RaceMaxHP_1 = 120,
        RaceAttackPower_2 = 121,
        RaceMaxHP_2 = 122,
        RaceAttackPower_3 = 123,
        RaceMaxHP_3 = 124,
        // Add 4~10
        RaceAttackPower_4 = 125,
        RaceMaxHP_4 = 126,
        RaceAttackPower_5 = 127,
        RaceMaxHP_5 = 128,
        RaceAttackPower_6 = 129,
        RaceMaxHP_6 = 130,
        RaceAttackPower_7 = 131,
        RaceMaxHP_7 = 132,
        RaceAttackPower_8 = 133,
        RaceMaxHP_8 = 134,
        RaceAttackPower_9 = 135,
        RaceMaxHP_9 = 136,
        RaceAttackPower_10 = 137,
        RaceMaxHP_10 = 138,
        //보물 전용 최종뎀값(하단)
        AllNemoAttackPower = 139, 
        AllNemoMaxHP = 140,
        AllNemoCriticalChance = 141,
        AllNemoCriticalDamage = 142,
        EventSuccessRate = 143,
        StartStageLegendaryArtifact = 144,
        StartStageRandomTrait = 145,
        StaminaRechargeTime = 146,
        AllNemoStartStrength = 147,
        AllNemoStartMaxLife = 148,
        DailyDungeonStartStrength = 149,
        ArtifactDiscardStrength = 150,
        //네모빌리지
        WoodGetPer = 200,
        BuildElementGetPer = 201,
        BuildElementGetRate = 202,
        BuildTimeReduceConst = 203,
        BuildTimeReducePer = 204,
        HourglassReduceConst = 205,
        HourglassMaxCountUp = 206,
        BuildElementResultPerUp = 207,
    }

    private Dictionary<OutGameValueType, Dictionary<int, OutGameValueData>> outGameValueDataDic = new Dictionary<OutGameValueType, Dictionary<int, OutGameValueData>>();

    private Dictionary<OutGameValueType, OutGameValueData> resultData = new Dictionary<OutGameValueType, OutGameValueData>();

    public Subject<OutGameValueType> OnChangeValue = new Subject<OutGameValueType>();

    public OutGameValueDatabase()
    {
        string[] enumNames = System.Enum.GetNames(typeof(OutGameValueType));

        foreach (string enumName in enumNames)
        {
            OutGameValueType outGameValueType = (OutGameValueType)System.Enum.Parse(typeof(OutGameValueType), enumName);
            outGameValueDataDic.Add(outGameValueType, new Dictionary<int, OutGameValueData>());
        }
    }

    public void AddValue(OutGameValueType valueType, int hash, OutGameValueData data)
    {
        // 스팀판: 마을 · 보물 · 도감 · 정원 · 멤버십 등 라이브 아웃게임 출처는 받지 않는다. 스팀 연구소만 AddSteamValue로 넣는다(docs/steam/PLAN.md 2-9).
        if (SteamMode.Enabled) return;
        AddSteamValue(valueType, hash, data);
    }

    public void AddSteamValue(OutGameValueType valueType, int hash, OutGameValueData data)
    {
        Debug.Log("ADD TYPE: " + valueType + " DATA: " + data.value1 + " " + data.value2 + " " + data.value3);
        if(outGameValueDataDic.ContainsKey(valueType))
        {
            if(outGameValueDataDic[valueType].ContainsKey(hash))
            {
                outGameValueDataDic[valueType][hash] = data;
                UpdateValue(valueType);
            }
            else
            {
                outGameValueDataDic[valueType].Add(hash, data);
                UpdateValue(valueType);
            }
        }
        else
        {
            outGameValueDataDic.Add(valueType, new Dictionary<int, OutGameValueData>());
            outGameValueDataDic[valueType].Add(hash, data);
            UpdateValue(valueType);
        }
    }
    
    public void RemoveValue(OutGameValueType valueType, int hash)
    {
        if(outGameValueDataDic.ContainsKey(valueType))
        {
            if(outGameValueDataDic[valueType].ContainsKey(hash))
            {
                outGameValueDataDic[valueType].Remove(hash);
                UpdateValue(valueType);
            }
        }
    }

    public void UpdateValue(OutGameValueType valueType)
    {
        if(!resultData.ContainsKey(valueType))
        {
            resultData.Add(valueType, new OutGameValueData());
        }
            OutGameValueData result = new OutGameValueData();
        foreach (var data in outGameValueDataDic[valueType].Values)
        {
            result += data;
        }
        resultData[valueType] = result;

        Debug.Log("RESULT: " + valueType.ToString() +" "  + resultData[valueType].value1 + " " + resultData[valueType].value2 + " " + resultData[valueType].value3);
        OnChangeValue.OnNext(valueType);
    }

    public OutGameValueData GetValue(OutGameValueType valueType)
    {
        if(resultData.ContainsKey(valueType))
        {
            return resultData[valueType];
        }
        return new OutGameValueData();
    }

    public OutGameValueData[] GetValues(OutGameValueType valueType, Func<OutGameValueData, bool> predicate)
    {
        OutGameValueData[] outGameValueDatas = outGameValueDataDic[valueType].Values.Where(predicate).ToArray();
        return outGameValueDatas;
    }
}
