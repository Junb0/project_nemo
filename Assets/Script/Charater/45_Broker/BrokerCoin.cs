using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BrokerCoin : AttThrowObject
{
    public Sprite icon;

    public Namo target;
    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision == null) return;
        Namo namo;
        if (collision.TryGetComponent<Namo>(out namo))
        {
            if (namo.GetMyTeam() != myTeam) return;
            if (namo == myNamo) return;
            if(target != null && target != namo) return;
            namo.AddState(new BrokerCoinBuf(namo, 1), icon);
            namo.GetHeal(namo.GetHpm() * myNamo.GetSkillFactorSkill3(0) / 100);
            DestorySelf();
        }
    }
}

public class BrokerCoinBuf : BufBase
{
    private int statId = -1;
    public BrokerCoinBuf(Namo namo, float time) : base(namo, time)
    {
    }

    public override void Init()
    {
        statId = namo.StatAdd(new modifierStat()            
        {
            statType = NamoStat.StatType.AttackSpeed,
            type = NamoStat.ModifierType.Additive,
            value = 1,
            layer = StatLayer.FinalMultiply,
        });
        namo.SetDef(100);
    }
    public override bool RemoveBuf()
    {
        if (!base.RemoveBuf()) return false;
        namo.StatRemove(statId, NamoStat.StatType.AttackSpeed);
        namo.SetDef(0);
        return true;
    }
}