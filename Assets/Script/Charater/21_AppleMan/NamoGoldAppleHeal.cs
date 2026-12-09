using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NamoGoldAppleHeal : AttThrowObject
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
            namo.AddState(new DummyBuff(namo, myNamo.GetSkillFactorSkill3(0)), icon);
            namo.SetCritical(namo.GetCritical() + 100);
            namo.SetCriticalDamage(namo.GetCriticalDamage() + myNamo.GetSkillFactorSkill3(1));
            namo.AddTimer(myNamo.GetSkillFactorSkill3(0), () =>
            {
                namo.SetCritical(namo.GetCritical() - 100);
                namo.SetCriticalDamage(namo.GetCriticalDamage() - myNamo.GetSkillFactorSkill3(1));
            });
            DestorySelf();
        }
    }
}
