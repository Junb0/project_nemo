using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NamoReaperSkill3 : SkillDeco
{
    private bool cool = false;
    private Namo namo;

    private GameObject effect;

    public NamoReaperSkill3(IComponent component, Namo namo, GameObject effect) : base(component)
    {
        this.namo = namo;
        cool = false;
        this.effect = effect;
    }

    public override void Operate()
    {
        if(!cool)
        {
            cool = true;
            GameObject G = BattlePullingManager.InstantiatePulling(effect, namo.GetMyTransform());
            G.transform.localPosition = Vector3.zero;
            namo.SetDef(100);
            namo.GetHeal((int)-namo.GetHp() + 2);
            namo.AddTimer(namo.GetSkillFactorSkill3(0), End);
        }
    }
    private void End()
    {
        namo.SetDef(0);
    }
}
