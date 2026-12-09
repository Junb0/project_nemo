using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface ILevel
{
    void SetLevel(int level);
}
public class KingdomHealArrow : AttThrowObject, ILevel
{
    public Sprite icon;

    private int level = 0;
    public void SetLevel(int level)
    {
        this.level = level;
    }
    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision == null) return;
        Namo namo;
        if (collision.TryGetComponent<Namo>(out namo))
        {
            if (namo.GetMyTeam() != myTeam) 
            {
                HitDamage(collision);
                if(level >= 10)
                {
                    if (Random.Range(0f,1f) < 1f)
                    {
                        if(!namo.IsState<KingdomStunGuardBuff>())
                        namo.AddState(new KingdomStunBuff(namo, 2f, 0));
                    }
                }
                if(level >= 8)
                {
                    foreach(var createdNamo in StageBinder.namoDeckCreate.CreatedNamoList)
                    {
                        if(TraitSuperKingdom.finalDamageMultiplier < 2)
                        {
                            TraitSuperKingdom.finalDamageMultiplier += 0.004f;
                            createdNamo.StatAdd(new modifierStat()            
                            {
                                statType = NamoStat.StatType.Damage,
                                type = NamoStat.ModifierType.Additive,
                                value = 0.004f,
                                layer = StatLayer.FinalMultiply,
                            });
                        }
                    }
                }
                if(level>=14)
                {
                    if(namo.GetStat(NamoStat.StatType.HitDamageScale) < 1.5f)
                    {
                        namo.StatAdd(new modifierStat()            
                        {
                            statType = NamoStat.StatType.HitDamageScale,
                            type = NamoStat.ModifierType.Additive,
                            value = 0.01f,
                            layer = StatLayer.FinalMultiply,
                        });
                    }
                }
                if(meetDestroy)DestorySelf();
                return;
            }
            if(level<4)return;
            if (namo == myNamo) return;
            namo.GetHeal(netureDamage/2);
        }
    }
}

public class KingdomStunBuff : TimeScaleBuff, DeBufBase
{
    public KingdomStunBuff(Namo namo, float time, float timeScale) : base(namo, time, timeScale)
    {
    }
    public override void Init()
    {
        namo.AddState(new KingdomStunGuardBuff(namo, 6f));
        base.Init();
    }
    public override bool RemoveBuf()
    {
        base.RemoveBuf();
        return true;
    }
}

public class KingdomStunGuardBuff : BufBase
{
    public KingdomStunGuardBuff(Namo namo, float time) : base(namo, time)
    {
    }
    public override void Init()
    {
        
    }
}