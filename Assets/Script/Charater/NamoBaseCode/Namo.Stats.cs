using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using System;
using UniRx;
using UnityEngine.SceneManagement;
using Unity.Mathematics;
using System.Linq;
using BackEnd.Quobject.SocketIoClientDotNet.Client;

// Namo의 스탯 레이어, 스탯 데이터 적용, 공격력·체력·치명타·방어·크기 값. Namo는 partial 클래스로 나뉘어 있다(본체·필드는 Namo.cs).
public abstract partial class Namo
{
    public int StatAdd(modifierStat stat)
    {
        Dictionary<NamoStat.StatType, float> tempStat = new Dictionary<NamoStat.StatType, float>();
        for(int i=0;i<Enum.GetValues(typeof(NamoStat.StatType)).Length;i++)
        {
            tempStat.Add((NamoStat.StatType)i, GetStat((NamoStat.StatType)i));
        }

        NamoStat.StatType statType = stat.statType;
        int index = modifierIndex[statType]++;
        modifierStats[statType].Add(index, stat);

        Dictionary<NamoStat.StatType, float> afterStat = new Dictionary<NamoStat.StatType, float>();
        for (int i = 0; i < Enum.GetValues(typeof(NamoStat.StatType)).Length; i++)
        {
            afterStat.Add((NamoStat.StatType)i, GetStat((NamoStat.StatType)i));
        }
        UpdateStatChange(tempStat, afterStat);
        return index;

    }

    public void UpdateStatChange(Dictionary<NamoStat.StatType, float> beforeStat, Dictionary<NamoStat.StatType, float> afterStat)//스탯 변동후 업데이트용도 
    {
        foreach (var a in beforeStat)
        {
            if (beforeStat[a.Key] != afterStat[a.Key])
            {
                if(a.Key == NamoStat.StatType.k_Grow)
                {
                    UpdateSize();
                    StatAdd(new modifierStat()
                    {
                        statType = NamoStat.StatType.Damage,
                        type = NamoStat.ModifierType.Additive,
                        value = Mathf.Max(0, afterStat[a.Key] - beforeStat[a.Key]) * 0.15f,
                        layer = StatLayer.FinalMultiply
                    });
                    StatAdd(new modifierStat()
                    {
                        statType = NamoStat.StatType.Hp,
                        type = NamoStat.ModifierType.Additive,
                        value = Mathf.Max(0, afterStat[a.Key] - beforeStat[a.Key]) * 0.15f,
                        layer = StatLayer.FinalMultiply
                    });
                }
                else if(a.Key == NamoStat.StatType.Hp)
                {
                    if(baseHpm>0)
                    UpdateHp(baseHpm * GetStat(NamoStat.StatType.Hp));
                }
                else if(a.Key == NamoStat.StatType.Damage)
                {
                    GetStat(NamoStat.StatType.Damage);
                    if(OnChangeAttDamage != null)
                    OnChangeAttDamage.OnNext(GetAttDamage());
                }
                else if(a.Key == NamoStat.StatType.k_Shield)
                {
                    if(baseHpm>0 && afterStat[a.Key] - beforeStat[a.Key] > 0)
                    AddShield(40* (afterStat[a.Key] - beforeStat[a.Key]));
                }

            }
        }   
    }
    public bool IsInitStat()
    {
        foreach (var stat in modifierStats)
        {
            if (stat.Value.Count > 0) return false;
        }
        return true;
    }
    public void ResetStatBase()
    {
        foreach (var statKey in modifierStats.Keys.ToList())
        {
            var innerDict = modifierStats[statKey];
            var keys = innerDict.Keys.ToList();

            foreach (var index in keys)
            {
                if (innerDict[index].layer == StatLayer.Base)
                {
                    StatRemove(index, statKey);
                }
            }
        }
    }
    public void InitStatBase()
    {
        /*
        foreach (var stat in  modifierStats)
        {
            StatAdd(new modifierStat()            
            {
                statType = stat.Key,
                type = NamoStat.ModifierType.Additive,
                value = 1,
                layer = StatLayer.Base,
            });
        }*/
    }
    public int StatRemove(int index, NamoStat.StatType statType)
    {
        Dictionary<NamoStat.StatType, float> tempStat = new Dictionary<NamoStat.StatType, float>();
        for(int i=0;i<Enum.GetValues(typeof(NamoStat.StatType)).Length;i++)
        {
            tempStat.Add((NamoStat.StatType)i, GetStat((NamoStat.StatType)i));
        }

        if (modifierStats[statType].ContainsKey(index))
        {
            modifierStats[statType].Remove(index);
        }
        else
        {
            Debug.Log("ModifierStat not found : " + statType.ToString() + " index : " + index);
            return -1;
        }

        Dictionary<NamoStat.StatType, float> afterStat = new Dictionary<NamoStat.StatType, float>();
        for (int i = 0; i < Enum.GetValues(typeof(NamoStat.StatType)).Length; i++)
        {
            afterStat.Add((NamoStat.StatType)i, GetStat((NamoStat.StatType)i));
        }
        UpdateStatChange(tempStat, afterStat);
        return index;

    }
    public float GetStat(NamoStat.StatType statType)
    {
        float result = 1;
        Dictionary<StatLayer, float> tempStats = new Dictionary<StatLayer, float>();
        foreach(var stat in Enum.GetValues(typeof(StatLayer)))
        {
            tempStats.Add((StatLayer)stat, 0);
        }

        for(int i=0;i<tempStats.Count;i++)
        {
            if (StatLayerInfo.Operations[i] == LayerOperation.Multiply)
            {
                if(tempStats[(StatLayer)i] == 0)
                {
                    tempStats[(StatLayer)i] = 1;
                }
            }
        }

        if (modifierStats.ContainsKey(statType))
        {
            foreach (var stat in modifierStats[statType].Values)
            {
                if (stat.type == NamoStat.ModifierType.Additive)
                {
                    if(StatLayerInfo.InLayerOperations[(int)stat.layer] == LayerInOperation.Add)
                    {
                        tempStats[stat.layer] += stat.value;
                    }
                    else if(StatLayerInfo.InLayerOperations[(int)stat.layer] == LayerInOperation.Multiply)
                    {
                        tempStats[stat.layer] *= stat.value;
                    }
                }
            }

            foreach (var stat in modifierStats[statType].Values)
            {
                if (stat.type == NamoStat.ModifierType.Override)
                {
                    tempStats[stat.layer] = stat.value;
                }
            }
        }

        for (int i = 0; i < tempStats.Count; i++)
        {
            if (StatLayerInfo.Operations[i] == LayerOperation.Add)
            {
                result += tempStats[(StatLayer)i];
            }
            else if (StatLayerInfo.Operations[i] == LayerOperation.Multiply)
            {
                result *= tempStats[(StatLayer)i];
            }
        }
        if(statType == NamoStat.StatType.Hp)
        {
            if(OnDebugAttackStat != null)
            OnDebugAttackStat.OnNext(new List<float>() { result, tempStats[StatLayer.Base], tempStats[StatLayer.Multiply], tempStats[StatLayer.FinalMultiply], tempStats[StatLayer.RFinalMultiply],
tempStats[StatLayer.Additive] });
        }
        return result;
    }

    public void SetDef(float def)
    {
        this.def = def;
    }
    public float GetDef()
    {
        float tempDef = 0;
        return def + tempDef;
    }
    public float AddDef(float def)
    {
        this.def += def;
        return this.def;
    }

    public float GetSize()
    {
        return namoSize + GetStat(NamoStat.StatType.k_Grow)*0.15f;
    }
    public void SetSize(float size)
    {
        namoSize = size;
        transform.localScale = Vector3.one * GetSize();
    }
    public void UpdateSize()
    {
        transform.localScale = Vector3.one * GetSize();
    }
    public float GetAttDamage()
    {
        return attDamage * GetStat(NamoStat.StatType.Damage) + GetBlessPlusDamage();
    }
    public void AddBlessPlusDamage(float damage)
    {
        blessPlusDamage += damage;
    }
    public float GetBlessPlusDamage()
    {
        return blessPlusDamage;
    }
    public void AddHealPercent(float percent)//100% 배율
    {
        healPercent += percent;
    }
    public float GetOnlyAttDamage()
    {
        return attDamage;
    }
    public float GetFinalDamage()
    {
        float tempFinalDamage = blessFinalDamage;
        return finalDamage * blessFinalDamage;
    }

    public float GetDis()
    {
        //if(GetTargetNamo() != null)
        //return distance +0.18f*GetSize() + 0.18f*GetTargetNamo().GetSize() -0.36f;
        return distance + 0.18f * GetSize() - 0.18f - 0.14f;//0.14f는 그냥 보정치
    }
    public float GetDistance()
    {
        return distance;
    }
    public void SetDis(float dis)
    {
        distance = dis;
    }
    public void SetAttDamage(float att)
    {
        attDamage = att;
        OnChangeAttDamage.OnNext(GetAttDamage());
    }

    public void SetHp(float hp)
    {
        this.hpm = hp;
        this.baseHpm = hp;
        this.hp = hp;
        if (hpm != 0)
            hpbar.localScale = Vector3.one + Vector3.right * this.hp / this.hpm - Vector3.right;
        hpbar.gameObject.SetActive(false);
        hpbarOutline.gameObject.SetActive(false);
        OnChangeHpm.OnNext(GetHpm());
    }
    public void UpdateHp(float hp)
    {
        this.hpm = hp;
        this.hp = hp;
        if(hpbar == null)
        {
            return;
        }
        if (hpm != 0)
            hpbar.localScale = Vector3.one + Vector3.right * this.hp / this.hpm - Vector3.right;
        hpbar.gameObject.SetActive(false);
        hpbarOutline.gameObject.SetActive(false);
        OnChangeHpm.OnNext(GetHpm()); 
    }

    public float GetHp()
    {
        return hp;
    }
    public float GetHpm()
    {
        return hpm;
    }
    public float AddHp(float amount)
    {
        hpm += amount;
        hp += amount;
        UpdateHpBar();
        GetComponentInParent<DamageManager>().ShowHeal(transform, amount, GetMyTeam());
        OnChangeHpm.OnNext(GetHpm());
        return hpm;
    }

    public float GetCritical()
    {
        float tempCritical = 0;
        return critical + tempCritical;
    }
    public float GetCriticalDamage()
    {
        float tempCriticalDamage = 0;
        return criticalDamage + tempCriticalDamage;
    }
    public void AddCritical(float cri)
    {
        critical += cri;
    }
    public void SetCritical(float cri)
    {
        critical = cri;
    }
    public void AddCriticalDamage(float cri)
    {
        criticalDamage += cri;
    }
    public void SetCriticalDamage(float cri)
    {
        criticalDamage = cri;
    }
    public void AddResistGuard(AttType attType, float persent)//100 = 100%
    {
        resistGuard[attType] += persent;
    }

    /// <summary>
    /// 스테이지 중 스탯 변경을 이미 나온 유닛에 반영하려던 함수. 수정자가 하나라도 있으면 바로 끝나므로
    /// SetStatData 직후에는 아무것도 하지 않는다. 라이브 동작이라 그대로 둔다(docs/refactor/decisions.md 6).
    /// </summary>
    public void SetChangePlusStatData(NemoInfoDatabase.NemoStatData plusStatData)
    {
        if(IsInitStat() == false)
        {
            return;
        }
        this.plusStatData = plusStatData;
        ResetStatBase();
        InitStatBase();
        StatAdd(new modifierStat()
        {
            statType = NamoStat.StatType.MoveSpeed,
            type = NamoStat.ModifierType.Additive,
            value = statData.speed + plusStatData.speed - 1,
            layer = StatLayer.Base,
        });
        //float undoHpm = hpm;
        //hpm = statData.hp * (100 + plusStatData.hp) / 100f * (1 + plusStatData.finalHp);
        //hp = hp + hpm - undoHpm;

        //if (hpm != 0)
        //    UpdateHpBar();
        //OnChangeHpm.OnNext(GetHpm());

        SetDis(statData.range);
        StatAdd(new modifierStat()
        {
            statType = NamoStat.StatType.Damage,
            type = NamoStat.ModifierType.Additive,
            value = statData.finalDamage + plusStatData.finalDamage,
            layer = StatLayer.Multiply,
        });
        StatAdd(new modifierStat()
        {
            statType = NamoStat.StatType.AttackSpeed,
            type = NamoStat.ModifierType.Additive,
            value = statData.attackSpeed * (100 + plusStatData.attackSpeed) / 100f - 1,
            layer = StatLayer.Base,
        });
        SetAttDamage(statData.damage * (100 + plusStatData.damage) / 100f);
        SetCritical(statData.criticalChance + plusStatData.criticalChance);
        SetCriticalDamage(statData.criticalDamage + plusStatData.criticalDamage);
        for (int i = 0; i < 3; i++)
        {
            SetSkillDamageStat(statData.skillDamage[i] + plusStatData.skillDamage[i], i);
            SetSkillCoolTimeStat(statData.skillCoolTime[i] + plusStatData.skillCoolTime[i], i);
        }
    }
    public void UpdateStatData(NemoInfoDatabase.NemoStatData statData, NemoInfoDatabase.NemoStatData plusStatData, bool onSkill1 = true, bool onSkill2 = true, bool onSkill3 = true, int id = -1)
    {
        this.statData = statData;
        this.plusStatData = plusStatData;
        skillBool1 = onSkill1;
        skillBool2 = onSkill2;
        skillBool3 = onSkill3;
        ResetStatBase();
        InitStatBase();
        this.id = id;
        ApplyStatData(statData, plusStatData, useSummonDamageFormula: true);
    }

    /// <summary>
    /// 스탯 조합 공통 부분. SetStatData(아군, 일반 웨이브 적)와 UpdateStatData(보스가 소환한 적)가 함께 쓴다.
    /// 두 경로는 공격력 계산만 다르다. 라이브 밸런스가 이 차이에 맞춰져 있으므로 그대로 유지한다(docs/refactor/decisions.md 1, 4, 8).
    ///   기본(SetStatData): 공격력 = statData.damage, Damage Multiply 레이어 += plusStatData.damage / 100
    ///   소환(UpdateStatData): 공격력 = statData.damage * (100 + plusStatData.damage) / 100, Damage Multiply 레이어 += finalDamage 합
    /// 호출 순서와 float 식은 원래 코드와 같다(Golden Master 메뉴 4로 확인).
    /// </summary>
    private void ApplyStatData(NemoInfoDatabase.NemoStatData statData, NemoInfoDatabase.NemoStatData plusStatData, bool useSummonDamageFormula)
    {
        StatAdd(new modifierStat()
        {
            statType = NamoStat.StatType.MoveSpeed,
            type = NamoStat.ModifierType.Additive,
            value = statData.speed + plusStatData.speed - 1,
            layer = StatLayer.Base,
        });
        SetHp(statData.hp);
        StatAdd(new modifierStat()
        {
            statType = NamoStat.StatType.Hp,
            type = NamoStat.ModifierType.Additive,
            value = (100 + plusStatData.hp) / 100f * (1 + plusStatData.finalHp) - 1,
            layer = StatLayer.Multiply,
        });
        UpdateHp(baseHpm * GetStat(NamoStat.StatType.Hp));
        SetDis(statData.range);
        StatAdd(new modifierStat()
        {
            statType = NamoStat.StatType.Damage,
            type = NamoStat.ModifierType.Additive,
            value = useSummonDamageFormula
                ? statData.finalDamage + plusStatData.finalDamage
                : plusStatData.damage / 100f,
            layer = StatLayer.Multiply,
        });
        StatAdd(new modifierStat()
        {
            statType = NamoStat.StatType.AttackSpeed,
            type = NamoStat.ModifierType.Additive,
            value = statData.attackSpeed * (100 + plusStatData.attackSpeed) / 100f - 1,
            layer = StatLayer.Base,
        });
        SetAttDamage(useSummonDamageFormula
            ? statData.damage * (100 + plusStatData.damage) / 100f
            : statData.damage);
        SetCritical(statData.criticalChance + plusStatData.criticalChance);
        SetCriticalDamage(statData.criticalDamage + plusStatData.criticalDamage);

        for (int i = 0; i < 3; i++)
        {
            SetSkillDamageStat(statData.skillDamage[i] + plusStatData.skillDamage[i], i);
            SetSkillCoolTimeStat(statData.skillCoolTime[i] + plusStatData.skillCoolTime[i], i);
        }

        SetSize(statData.size);
    }
    public int GetDeckPos()
    {
        return deckPos;
    }
    public void SetStatData(NemoInfoDatabase.NemoStatData statData, NemoInfoDatabase.NemoStatData plusStatData,int pos, bool onSkill1 = true, bool onSkill2 = true, bool onSkill3 = true, int id = -1)
    {
        this.plusStatData = plusStatData;
        this.statData = statData;
        this.deckPos = pos;

        skillBool1 = onSkill1;
        skillBool2 = onSkill2;
        skillBool3 = onSkill3;

        shield = 0;
        Init();
        ApplyStatData(statData, plusStatData, useSummonDamageFormula: false);

        if (GetMyTeam() == Team.White && id != -1)
        {
            NemoStageStatGetter.OnChange.Subscribe(a =>
            {
                SetChangePlusStatData(a);
            }).AddTo(this);
            SetChangePlusStatData(NemoStageStatGetter.nemoStatData);
        
        }

        OnInit();
    }
}
