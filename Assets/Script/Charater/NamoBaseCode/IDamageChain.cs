using UnityEngine;

public struct DamageChainData
{
    public Namo myNamo;
    public bool isCritical;
    public float damage;
    public float poisonDamage;
    public float fireDamage;
    public Namo attacker;
    public AttType attType;
}
public interface IDamageChain
{
    DamageChainData OnDamageChain(DamageChainData damageData);
}

public class DChainMirrorDamage : IDamageChain
{
    public DamageChainData OnDamageChain(DamageChainData damageData)
    {
        if(damageData.attacker != null && damageData.myNamo.GetShield() > 0)
        {
            damageData.attacker.GetDamage(damageData.damage, 0, 0, damageData.myNamo, 100);
        }
        return damageData;
    }
}
public class DChainKeywordWeak : IDamageChain
{
    public int level;
    public DChainKeywordWeak(int level)
    {
        this.level = level;
    }
    public DamageChainData OnDamageChain(DamageChainData damageData)
    {
        if(damageData.attType == AttType.Poison)
        {
            damageData.damage *= (1f + 0.01f * level);
        }
        return damageData;
    }
}
public class DChainPoisonExplode : IDamageChain
{
    public GameObject attobj = AddressableLoader.Load<GameObject>("Artifact/PoisonExplode");
    public DamageChainData OnDamageChain(DamageChainData damageData)
    {
        if(damageData.attType == AttType.Poison)
        {
            CreateExplodeObj(damageData.myNamo.transform.position, damageData);
        }
        return damageData;
    }
    public void CreateExplodeObj(Vector2 attObjPos, DamageChainData damageData)
    {
        //if (!gameObject.activeSelf) return;
        GameObject G = BattlePullingManager.InstantiatePulling(attobj);
        AttExplodeObject att = G.transform.GetComponent<AttExplodeObject>();
        att.SetDefault(null, 0, Team.White, null, attObjPos, speed: 0, persent: 100);
        att.meetDestroy = false;
        att.SetNetureDamage(damageData.damage);
        float randomAngle = Random.Range(0f, 360f);
        att.transform.rotation = Quaternion.Euler(0f, 0f, randomAngle);
        att.GetComponent<TrailRenderer>().startColor = Color.green;
        att.SetLife(0.8f);
        att.transform.localScale = Vector3.one * 3f;
        att.GetComponent<TrailRenderer>().endColor = Color.white;
        att.SetAnimation("PoisonExplode");
    }
}
public class DChainCriticalGuard : IDamageChain
{
    public DamageChainData OnDamageChain(DamageChainData damageData)
    {
        if (!damageData.isCritical)
        {
            damageData.damage = 1;
        }
        return damageData;
    }
}
public class DChainDamageDistanceReduce : IDamageChain
{
    public float damageGuard = 0;
    public DamageChainData OnDamageChain(DamageChainData damageData)
    {
        if (damageData.attacker == null)
        {
            damageData.damage = GetDamageGuard(damageData.damage);
        }
        else
        {
            float distance = Vector2.Distance(damageData.myNamo.transform.position, damageData.attacker.transform.position);
            if (distance >= 1)
            {
                damageData.damage = GetDamageGuard(damageData.damage);
            }
        }
        return damageData;
    }
    public float GetDamageGuard(float damage)
    {
        if(damageGuard == 0)
        {
            return 1;
        }
        else
        {
            return damage * damageGuard;
        }
    }
}
public class DChainFixedDamageGuard : IDamageChain
{
    public int guardCount = 100;
    public DamageChainData OnDamageChain(DamageChainData damageData)
    {
        if (guardCount > 0)
        {
            damageData.damage = 1;
            guardCount--;
        }
        return damageData;
    }
}
public class DChainCountDamageGuard : IDamageChain
{
    public int guardCount = 100;
    private int currentCount = 0;
    public DamageChainData OnDamageChain(DamageChainData damageData)
    {
        if (currentCount < guardCount / 4)
        {
            currentCount++;
        }
        else if (currentCount < guardCount / 4 * 2)
        {
            damageData.damage *= 0.75f;
            currentCount++;
        }
        else if (currentCount < guardCount / 4 * 3)
        {
            damageData.damage *= 0.5f;
            currentCount++;
        }
        else if (currentCount < guardCount)
        {
            damageData.damage *= 0.25f;
            currentCount++;
        }
        else
        {
            damageData.damage = 1;
        }
        return damageData;
    }
}
public class DChainDieTargetDamage : IDamageChain
{
    public Namo TargetNamo;
    public DamageChainData OnDamageChain(DamageChainData damageData)
    {
        if(TargetNamo == null || damageData.attacker == null)
        {
            return damageData;
        }
        if(damageData.myNamo.GetSize()>=2)
        {
            return damageData;
        }
        if (damageData.attacker == TargetNamo)
        {
            if(damageData.myNamo.GetHp() / damageData.myNamo.GetHpm() <= 0.3f)
            {
                damageData.damage = damageData.myNamo.GetHpm() * 10;
            }
        }
        return damageData;
    }
}