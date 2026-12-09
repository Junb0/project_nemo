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

// Namo의 버프·디버프 상태, 데미지·공격 오브젝트·소환·오라 체인, 소환 목록. Namo는 partial 클래스로 나뉘어 있다(본체·필드는 Namo.cs).
public abstract partial class Namo
{
    public List<BufBase> GetAttackState()
    {
        return attackBufList;
    }
    public List<BufBase> GetState()
    {
        return bufList;
    }
    public void AddDamageChain(IDamageChain chain)
    {
        if(!damageChains.Contains(chain))
        damageChains.Add(chain);
    }
    public void RemoveDamageChain(IDamageChain chain)
    {
        if(damageChains.Contains(chain))
        {
            damageChains.Remove(chain);
        }
    }
    public void AddDamageAttackerChain(IDamageAttackerChain chain)
    {
        if (!damageAttackerChains.Contains(chain))
            damageAttackerChains.Add(chain);
    }
    public void RemoveDamageAttackerChain(IDamageAttackerChain chain)
    {
        damageAttackerChains.Remove(chain);
    }

    public void AddAttObjectChain(IAttObjectChain chain)
    {
        if (!attObjectChains.Contains(chain))
            attObjectChains.Add(chain);
    }
    public void RemoveAttObjectChain(IAttObjectChain chain)
    {
        attObjectChains.Remove(chain);
    }
    public void AddSummonChain(ISummonChain chain)
    {
        if (!summonChains.Contains(chain))
            summonChains.Add(chain);
    }
    public void AddAuraChain(IAuraChain chain)
    {
        if (!auraChains.Contains(chain))
            auraChains.Add(chain);
    }
    public List<IAura> GetAuraList()
    {
        return auraList;
    }
    public void AddState(BufBase buf, Sprite spr = null)
    {
        //        Debug.Log(name);
        float time = buf.time;
        if (IsState(buf.GetType()))
        {
            var buff = bufList.Find(x => x.GetType() == buf.GetType());
            if(buff.level < buf.level)
            {
                RemoveState(buff);
                bufList.Add(buf);
                buf.namo = this;
                buf.time = time;
                buf.Init();
            }
            if (buff.time < time)
            {
                buff.time = time;
                return;
            }
            else return;
        }
        else
        {
            bufList.Add(buf);
            buf.namo = this;
            buf.time = time;
            buf.Init();
        }
        if (buf is DeBufBase)
        {
            BadStateOperate(buf.GetType());
        }

        OnGetBuff.OnNext(buf);

        if (spr != null)
        {
            if (bufSprite.ContainsKey(buf.GetType()))
            {
                bufSprite.Remove(buf.GetType());
            }
            bufSprite.Add(buf.GetType(), spr);
            UpdateBufSprite();
        }
    }
    public void UpdateBufSprite()
    {
        int countMax = 5;
        int count = 1;
        foreach (var a in bufSprite)
        {
            {
                debuf.GetChild(count - 1).gameObject.SetActive(true);
                debuf.GetChild(count - 1).GetComponent<SpriteRenderer>().sprite = a.Value;
                debuf.GetChild(count - 1).name = name;
            }
            count++;
            if (count >= countMax) break;
        }
        for (int i = count; i <= countMax; i++)
        {
            debuf.GetChild(i - 1).gameObject.SetActive(false);
        }
    }
    public void AddAttackState(BufBase buf)
    {
        attackBufList.Add(buf);
    }
    public bool IsState<T>() where T : BufBase
    {
        return bufList.Any(x => x is T);
    }
    public bool IsState(Type type)
    {
        return bufList.Any(x => x.GetType() == type);
    }
    public void RemoveState<T>() where T : BufBase
    {
        if (IsState<T>())
        {
            var buf = bufList.Find(x => x is T);
            buf.RemoveBuf();
        }
    }
    public void RemoveState(BufBase buf)
    {
        if (bufList.Contains(buf))
            bufList.Remove(buf);
        if (bufSprite.ContainsKey(buf.GetType()))
        {
            bufSprite.Remove(buf.GetType());
            UpdateBufSprite();
        }

    }
    public void RemoveState(Type type)
    {
        var buf = bufList.Find(x => x.GetType() == type);
        if (buf != null)
            buf.RemoveBuf();
    }

    public void BadStateOperate(Type str)
    {
        foreach (var a in badstateOperate)
        {
            if (a is IComponentGet)
            {
                (a as IComponentGet).GetData(str);
            }
            a.Operate();
        }

    }
    public void SetParent(float life, Namo parentNamo)
    {
        this.life = life;
        this.parentNamo = parentNamo;
    }
    public void AddLife(float life)
    {
        if(this.life!=-1)
        this.life += life;
    }
    public void AddSummonNamo(Namo namo)
    {
        foreach(var a in summonChains)
        {
            a.OnSummonChain(new SummonChainData() { myNamo = this, summonNamo = namo });
        }
        childNamoList.Add(namo);
        OnSummonNamo.OnNext(namo);
    }
    public void RemoveSummonNamo(Namo namo)
    {
        if (childNamoList.Contains(namo))
        {
            childNamoList.Remove(namo);
        }
    }
    public List<Namo> GetSummonNamoList()
    {
        return childNamoList;
    }

    public void AddAura(IAura aura)
    {
        foreach (var a in auraChains)
        {
            a.OnAuraChain(new AuraChainData() { myNamo = this, aura = aura });
        }
        auraList.Add(aura);
    }
}
