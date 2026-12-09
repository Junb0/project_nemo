using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FighterSkill : SkillDeco
{
    private GameObject effect;
    private Namo namo;

    private GameObject L;
    private GameObject R;

    public FighterSkill(IComponent component, Namo namo, GameObject effect) : base(component)
    {
        this.namo = namo;
        this.effect = effect;
        SkillInfoDatabase skillInfoDatabase = DatabaseCenter.Get<SkillInfoDatabase>();
    }

    public void DeleteLeft()
    {
        if (L != null)
        {
            L.SetActive(false);
        }
    }
    public void DeleteRight()
    {
        if (R != null)
        {
            R.SetActive(false);
        }
    }
    public override void Operate()
    {


        if (namo.GetTargetDis() && namo.IsSkill(0))
        {


            namo.UseSkill(0);
            namo.AddQueueAnimation("Namo_SuperPunch",Effect);
        }

    }
    private void Effect()
    {
        L = BattlePullingManager.InstantiatePulling(effect, namo.GetMyLeftHand());
        L.transform.localPosition = Vector3.zero;
        namo.AddTimer(3f, DeleteLeft);

        R = BattlePullingManager.InstantiatePulling(effect, namo.GetMyRightHand());
        R.transform.localPosition = Vector3.zero;
        namo.AddTimer(3f, DeleteRight);
    }
}
