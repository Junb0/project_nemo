using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NamoHealerSkill1 : SkillDeco
{
    private Namo namo;
    private GameObject effect;

    private GameObject G;


    public NamoHealerSkill1(IComponent component, Namo namo, GameObject effect) : base(component)
    {
        this.namo = namo;
        this.effect = effect;

    }

    public override void Operate()
    {
        if (namo.GetTargetDis() && namo.IsSkill(0))
        {
            namo.UseSkill(0);
            namo.AddQueueAnimation("Namo_Idle", Effect);
        }
    }
    private void Effect()
    {
        G = BattlePullingManager.InstantiatePulling(effect);
        G.transform.position = namo.GetMyTransform().position;
        G.GetComponent<AttThrowObject>().SetMyNamo(namo);
        G.GetComponent<HealerHealMagic>().healPower = namo.GetSkillFactorSkill1(0);
    }
}
