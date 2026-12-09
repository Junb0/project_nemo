using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BowSpeedSkill : SkillDeco
{
    private GameObject effect;
    private Namo namo;
    private float speedTemp;
    GameObject obj;

    public BowSpeedSkill(IComponent component, Namo namo, GameObject effect) : base(component)
    {
        this.namo = namo;
        this.effect = effect;
    }

    public void EndEffect()
    {
        namo.statData.attackSpeed -= namo.GetSkillFactorSkill2(1)/100;
        namo.AddTimer(3f, DeleteObj);
    }
    public void DeleteObj()
    {
        if (obj != null)
        {
            obj.SetActive(false);
        }
    }

    public override void Operate()
    {
        if ( namo.GetTargetDis() && namo.IsSkill(1))
        {
            namo.UseSkill(1);
            namo.AddQueueAnimation("Namo_Idle", Effect);
        }

    }
    private void Effect()
    {
        obj = BattlePullingManager.InstantiatePulling(effect, namo.GetMyTransform());
        obj.transform.localPosition = Vector3.zero;
        namo.AddTimer(namo.GetSkillFactorSkill2(0), EndEffect);
        namo.statData.attackSpeed += namo.GetSkillFactorSkill2(1)/100;
    }
}
