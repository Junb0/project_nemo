using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;

public class EnchantFactory
{
    public static EnchantData CreateEnchant(EnchantType type)
    {
        EnchantData data = new EnchantData();
        switch (type)
        {
            case EnchantType.Sharp:
                data.enchantImage = AddressableLoader.Load<Sprite>("Enchant/Sharp");
                data.enchantText = AddressableLoader.Load<Sprite>("Enchant/SharpText");
                data.enchantType = EnchantType.Sharp;
                data.id = 1601;
                break;
            case EnchantType.Steel:
                data.enchantImage = AddressableLoader.Load<Sprite>("Enchant/Steel");
                data.enchantText = AddressableLoader.Load<Sprite>("Enchant/SteelText");
                data.enchantType = EnchantType.Steel;
                data.id = 1602;
                break;
            case EnchantType.Expansion:
                data.enchantImage = AddressableLoader.Load<Sprite>("Enchant/Expansion");
                data.enchantText = AddressableLoader.Load<Sprite>("Enchant/ExpansionText");
                data.enchantType = EnchantType.Expansion;
                data.id = 1603;
                break;
            case EnchantType.Luxury:
                data.enchantImage = AddressableLoader.Load<Sprite>("Enchant/Luxury");
                data.enchantText = AddressableLoader.Load<Sprite>("Enchant/LuxuryText");
                data.enchantType = EnchantType.Luxury;
                data.id = 1604;
                break;
            case EnchantType.Sacredness:
                data.enchantImage = AddressableLoader.Load<Sprite>("Enchant/Sacredness");
                data.enchantText = AddressableLoader.Load<Sprite>("Enchant/SacrednessText");
                data.enchantType = EnchantType.Sacredness;
                data.id = 1605;
                break;
            case EnchantType.Lightweight:
                data.enchantImage = AddressableLoader.Load<Sprite>("Enchant/Lightweight");
                data.enchantText = AddressableLoader.Load<Sprite>("Enchant/LightweightText");
                data.enchantType = EnchantType.Lightweight;
                data.id = 1606;
                break;
        }
        return data;
    }
}

public class EnchantData
{
    public Sprite enchantImage;
    public Sprite enchantText;
    public EnchantType enchantType;
    public int id;
}
public enum EnchantType
{
    None = 0,//없음
    Sharp,//첨예
    Steel,//강철
    Expansion,//확장
    Luxury,//명품
    Sacredness,//신성
    Lightweight,//경량
}