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

// Namo의 스킬 사용 가능 여부, 쿨타임, 스킬 계수·데미지 배율. Namo는 partial 클래스로 나뉘어 있다(본체·필드는 Namo.cs).
public abstract partial class Namo
{
    public bool SetSkillBlock(bool block)
    {
        skillBlock = block;
        return skillBlock;
    }
    public bool IsSkill(int a)
    {
        if (skillBlock) return false;
        if (a == 0 && !Skill1()) return false;
        if (a == 1 && !Skill2()) return false;
        if (a == 2 && !Skill3()) return false;
        if (a == 0) return isSkill1;
        else if (a == 1) return isSkill2;
        else if (a == 2) return isSkill3;
        else return true;
    }
    public void UseSkill(int a)
    {
        if (a == 0) { isSkill1 = false; }
        else if (a == 1) { isSkill2 = false; }
        else if (a == 2) { isSkill3 = false; }
        if (a == 0) { AddSkillCool(GetSkillCoolDown(0) * (100 - skill1CoolTime) / 100f, a); OnSkill1Use.OnNext(this); }
        if (a == 1) { AddSkillCool(GetSkillCoolDown(1) * (100 - skill2CoolTime) / 100f, a); OnSkill2Use.OnNext(this); }
        if (a == 2) { AddSkillCool(GetSkillCoolDown(2) * (100 - skill3CoolTime) / 100f, a); OnSkill3Use.OnNext(this); }
    }
    public float GetSkillFactorSkill1(int index)
    {
        return skill1Factor[index];
    }
    public float GetSkillFactorSkill2(int index)
    {
        return skill2Factor[index];
    }
    public float GetSkillFactorSkill3(int index)
    {
        return skill3Factor[index];
    }

    public List<float> GetCooltimeCount()
    {
        return cooltimeCount;
    }

    public int GetSkillCoolTimePersent(int id)
    {
        if (id == 0) return (int)((skill1CoolTime + 100) / 100f);
        if (id == 1) return (int)((skill2CoolTime + 100) / 100f);
        if (id == 2) return (int)((skill3CoolTime + 100) / 100f);
        return 0;
    }
    public float GetSkillDamagePersent(int id)
    {
        if (id == 0) return (float)((skill1Damage + 100) / 100f);
        if (id == 1) return (float)((skill2Damage + 100) / 100f);
        if (id == 2) return (float)((skill3Damage + 100) / 100f);
        return 0;
    }

    public void DownCool()
    {
        for (int i = 0; i < 3; i++)
        {
            if (cooltimeCount[i] > 0)
            {
                cooltimeCount[i] -= GetTimeScale();
                if (cooltimeCount[i] <= 0)
                {
                    cooltimeCount[i] = 0;
                    FinSkill(i);
                }
            }
        }
    }
    public void AddSkillCool(float cooltime, int id)
    {
        if (id >= 0 && id <= 2)
        {
            cooltimeCount[id] = cooltime;
        }
        else
        {
            Debug.Log("id error : " + id.ToString());
        }
    }
    public void FinSkill(int a)
    {
        if (a == 0) { isSkill1 = true; }
        if (a == 1) { isSkill2 = true; }
        if (a == 2) { isSkill3 = true; }
    }
    public void SetSkillCoolTimeStat(float cooltime, int id)
    {
        if (id == 0) skill1CoolTime = cooltime;
        if (id == 1) skill2CoolTime = cooltime;
        if (id == 2) skill3CoolTime = cooltime;
    }
    public void SetSkillDamageStat(float damage, int id)
    {
        if (id == 0) skill1Damage = damage;
        if (id == 1) skill2Damage = damage;
        if (id == 2) skill3Damage = damage;
    }
    public void AddSkillDamageStat(float damage, int id)
    {
        if (id == 0) skill1Damage += damage;
        if (id == 1) skill2Damage += damage;
        if (id == 2) skill3Damage += damage;
    }
    public void CoolSkillReduce(int id, float cooltime)
    {
        if (cooltimeCount[id] > 0)
        {
            cooltimeCount[id] -= cooltime;
            if (cooltimeCount[id] <= 0)
            {
                cooltimeCount[id] = 0;
                FinSkill(id);
            }
        }
    }
    public void CoolSkillReducePercent(int id, float cooltime)
    {
        if (cooltimeCount[id] > 0)
        {
            if (id == 0)
            {
                cooltimeCount[id] -= GetSkillCoolDown(0) * cooltime / 100f;
            }
            if (id == 1)
            {
                cooltimeCount[id] -= GetSkillCoolDown(1) * cooltime / 100f;
            }
            if (id == 2)
            {
                cooltimeCount[id] -= GetSkillCoolDown(2) * cooltime / 100f;
            }
            if (cooltimeCount[id] <= 0)
            {
                cooltimeCount[id] = 0;
                FinSkill(id);
            }
        }
    }
    public float GetSkillCoolDown(int type)
    {
        if (type == 0) return skillSetCoolTime1;
        if (type == 1) return skillSetCoolTime2;
        if (type == 2) return skillSetCoolTime3;
        return 0;
    }
    public void SetSkillCanUse(int type, bool canUse)
    {
        if (type == 0) { isSkill1 = canUse; }
        if (type == 1) { isSkill2 = canUse; }
        if (type == 2) { isSkill3 = canUse; }
    }
}
