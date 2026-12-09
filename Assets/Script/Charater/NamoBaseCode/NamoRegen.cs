using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NamoRegen : Decorator
{
    public Namo namo;
    private float timer;

    public NamoRegen ( IComponent component, Namo namo) : base(component)
    {
        this.namo = namo;
    }

    public override void Operate()
    {
        Regen();
    }
    private void Regen()
    {
        timer += Time.deltaTime;
        if (timer > 4)
        {
            timer -= 4;
            if((int)(namo.GetHpm() * (namo.GetStatData().hpRegen+namo.plusStatData.hpRegen)/100) > 0)
            namo.GetHeal((namo.GetHpm() * (namo.GetStatData().hpRegen+namo.plusStatData.hpRegen)/100));
        }
    }
}

