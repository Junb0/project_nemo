using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using UniRx;
public class AuraChainData
{
    public Namo myNamo;
    public IAura aura;
}
public interface IAuraChain
{
    AuraChainData OnAuraChain(AuraChainData auraData);
}


public class DAuraUpgrade: IAuraChain
{
    public Namo namo;
    public IAura aura;
    public float power;
    public DAuraUpgrade()
    {
    }
    public AuraChainData OnAuraChain(AuraChainData auraData)
    {
        namo = auraData.myNamo;
        aura = auraData.aura;
        aura.AddPower(0.3f * namo.GetStat(NamoStat.StatType.k_Grow));

        return auraData;
    }
}
