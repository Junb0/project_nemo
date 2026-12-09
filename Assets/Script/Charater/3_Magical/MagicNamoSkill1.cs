using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MagicNamoSkill1 : SkillDeco
{
    private Namo namo;
    private GameObject effect;
    private GameObject Magicaleffect;

    public MagicNamoSkill1(IComponent component, Namo namo, GameObject effect, GameObject effect2) : base(component)
    {
        this.namo = namo;
        this.effect = effect;
        this.Magicaleffect = effect2;
    }

    public override void Operate()
    {
        if (namo.GetTargetDis() && namo.IsSkill(0))
        {
            namo.UseSkill(0);
            namo.AddQueueAnimation("Namo_MagicAttackSkill1",Effect);
        }
    }
    private void Effect()
    {
        GameObject G = BattlePullingManager.InstantiatePulling(effect, namo.GetMyRightHand());
        G.transform.localPosition = Vector3.zero + Vector3.up*0.2f;

        G = BattlePullingManager.InstantiatePulling(Magicaleffect, namo.GetMyTransform());
        G.transform.localPosition = Vector3.zero;
    }
}
