using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public class NamoShineNormalAttack : ActionDeco
{
    private Namo namo;
    private string animation;
    private string animation2;

    private GameObject effect;

    private bool use;

    public NamoShineNormalAttack(IComponent component, Namo namo, string animation, string animation2, GameObject effect) : base(component)
    {
        this.namo = namo;
        this.animation = animation;
        this.animation2 = animation2;
        this.effect = effect;
    }

    public override void Operate()
    {

        if (namo.GetTargetDis() && namo.IsSkill(0) && namo.Skill1())
        {
            namo.UseSkill(0);
            use = true;
            GameObject G = BattlePullingManager.InstantiatePulling(effect, namo.GetMyTransform());
            G.transform.localPosition = Vector3.zero;
            namo.AddTimer(namo.GetSkillFactorSkill1(0), Effect);
            namo.statData.range+=0.1f;
        }
        if (namo.GetTargetDis())
        {
            if(use)
                 namo.SetAnimationNormalAttack(animation2);
            else
                 namo.SetAnimationNormalAttack(animation);
        }

    }
    public void Effect()
    {
        use = false;
        namo.statData.range -= 0.1f;
    }
}
