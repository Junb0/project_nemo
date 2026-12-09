using UnityEngine;

public interface IDamageAttackerChain
{
    DamageChainData OnDamageChain(DamageChainData damageData);
}

public class DChainPoisonx2 : IDamageAttackerChain
{
    public DamageChainData OnDamageChain(DamageChainData damageData)
    {
        damageData.poisonDamage *= 2;
        return damageData;
    }
}
public class DChainPoisonBonus : IDamageAttackerChain
{
    public DamageChainData OnDamageChain(DamageChainData damageData)
    {
        if(damageData.attacker == null) return damageData;
        int poison = (int)damageData.attacker.GetStat(NamoStat.StatType.k_Poison);
        damageData.myNamo.GetDamage(damageData.damage * poison / 10f, 0, 0, null, 100, AttType.Poison);
        return damageData;
    }
}
public class DChainFireLevelBonus : IDamageAttackerChain
{
    public DamageChainData OnDamageChain(DamageChainData damageData)
    {
        if(damageData.attacker == null) return damageData;
        damageData.fireDamage *= 1f + 0.1f * damageData.attacker.GetStat(NamoStat.StatType.k_Fire);
        return damageData;
    }
}
public class DChainFireOrbBonus : IDamageAttackerChain
{
    public DamageChainData OnDamageChain(DamageChainData damageData)
    {
        if(damageData.attType == AttType.Throw)
        {
            damageData.fireDamage *= 3f;
        }
        return damageData;
    }
}

