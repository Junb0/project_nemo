using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;

public class EnchantManager
{
    public static EnchantType GetEnchantData()
    {
        if(StageSpecialStat.enchantPercent > StageSeedSystem.RandomInt(0,100))
        {
            EnchantType enchantType = (EnchantType)StageSeedSystem.RandomInt(1, 7);
            return enchantType;
        }
        return EnchantType.None;
    }
}

public struct ArtifactIngameData
{
    public int id;    
    public EnchantType enchantType;
}