using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NamoHpDrain : Decorator
{
    public Namo namo;

    public NamoHpDrain ( IComponent component, Namo namo) : base(component)
    {
        this.namo = namo;
    }

    public override void Operate()
    {
        Regen();
    }
    private void Regen()
    {
        float hpDrain = namo.GetStatData().hpDrain + namo.plusStatData.hpDrain;
        if(hpDrain>0)
        {
            float heal = namo.GetIsEnemyHitDamage()*hpDrain/100;
            namo.GetHeal(heal);
        }
    }

}

