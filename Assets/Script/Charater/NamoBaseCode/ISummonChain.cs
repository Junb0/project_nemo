using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using UniRx;
public class SummonChainData
{
    public Namo myNamo;
    public Namo summonNamo;
}
public interface ISummonChain
{
    SummonChainData OnSummonChain(SummonChainData summonData);
}

public class DChainMinionUpgrade : ISummonChain
{
    public Namo namo;
    public Namo summonNamo;
    public SummonChainData OnSummonChain(SummonChainData summonData)
    {
        namo = summonData.myNamo;
        summonNamo = summonData.summonNamo;
        summonNamo.StatAdd(new modifierStat()            
        {
            statType = NamoStat.StatType.Damage,
            type = NamoStat.ModifierType.Additive,
            value = 1f,
            layer = StatLayer.FinalMultiply,
        });
        
        return summonData;
    }
}
public class DChainExplode: ISummonChain
{
    public GameObject attobj = AddressableLoader.Load<GameObject>("Nemo/AttackObj/ExplodeObj");
    public Sprite attackObjSprite = AddressableLoader.Load<Sprite>("Namo/Sprite/1011/FireExplode");
    public Namo namo;
    public Namo summonNamo;
    public SummonChainData OnSummonChain(SummonChainData summonData)
    {
        namo = summonData.myNamo;
        summonNamo = summonData.summonNamo;
        summonNamo.OnDie.Take(1).Subscribe(_ =>
        {
            CreateExplodeObj(summonNamo.GetMyTransform().position);
        });
        return summonData;
    }
    public void CreateExplodeObj(Vector2 pos)
    {
        //if (!gameObject.activeSelf) return;
        GameObject G = BattlePullingManager.InstantiatePulling(attobj);
        AttExplodeObject att = G.transform.GetComponent<AttExplodeObject>();

        att.SetDefault(null, 0, Team.White, attackObjSprite, pos, speed: 0, persent: 100);
        att.meetDestroy = false;
        att.SetNetureDamage(summonNamo.GetHpm() * 0.2f);

        float randomAngle = Random.Range(0f, 360f);
        att.transform.rotation = Quaternion.Euler(0f, 0f, randomAngle);

        att.GetComponent<TrailRenderer>().startColor = Color.blue;
        att.GetComponent<TrailRenderer>().endColor = Color.white;
        att.SetAnimation("BigExplode");
    }
}
public class DChainPowerUp : ISummonChain
{
    public Namo namo;
    public Namo summonNamo;
    public SummonChainData OnSummonChain(SummonChainData summonData)
    {
        namo = summonData.myNamo;
        summonNamo = summonData.summonNamo;
        summonNamo.StatAdd(new modifierStat()            
        {
            statType = NamoStat.StatType.Damage,
            type = NamoStat.ModifierType.Additive,
            value = 0.5f,
            layer = StatLayer.FinalMultiply,
        });
        summonNamo.StatAdd(new modifierStat()            
        {
            statType = NamoStat.StatType.Hp,
            type = NamoStat.ModifierType.Additive,
            value = 0.5f,
            layer = StatLayer.FinalMultiply,
        });
        
        return summonData;
    }
}
public class DChainSpeedUp : ISummonChain
{
    public Namo namo;
    public Namo summonNamo;
    public SummonChainData OnSummonChain(SummonChainData summonData)
    {
        namo = summonData.myNamo;
        summonNamo = summonData.summonNamo;
        summonNamo.StatAdd(new modifierStat()            
        {
            statType = NamoStat.StatType.AttackSpeed,
            type = NamoStat.ModifierType.Additive,
            value = 0.5f,
            layer = StatLayer.FinalMultiply,
        });
        summonNamo.StatAdd(new modifierStat()            
        {
            statType = NamoStat.StatType.MoveSpeed,
            type = NamoStat.ModifierType.Additive,
            value = 0.5f,
            layer = StatLayer.FinalMultiply,
        });
        
        return summonData;
    }
}

public class SummonAuraChain : ISummonChain
{
    public Namo namo;
    public Namo summonNamo;
    public SummonChainData OnSummonChain(SummonChainData summonData)
    {
        namo = summonData.myNamo;
        summonNamo = summonData.summonNamo;
        
        foreach(var a in namo.GetState())
        {
            if(a is IAuraBuf)
            {
                int id = ArtifactList.GetArtifactId(a.GetType());
                BuffData buffData = new BuffData()
                {
                    pos = namo.GetDeckPos(),
                };
                if(id == -1)
                {
                    continue;
                }
                BufBase buf = ArtifactList.ArtifactFactory(summonNamo, id, buffData);
                summonNamo.AddState(buf);
            }
        }
        return summonData;
    }
}