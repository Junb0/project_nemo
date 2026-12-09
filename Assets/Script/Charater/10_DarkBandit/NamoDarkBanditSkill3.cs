using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
public class NamoDarkBanditSkill3 : SkillDeco
{
    private Namo namo;


    TimeAction timer;

    UnityAction action;

    public NamoDarkBanditSkill3(IComponent component, Namo namo, UnityAction action) : base(component)
    {
        this.namo = namo;
        timer = null;
        this.action = action;
    }

    public override void Operate()
    {
        if (namo.GetTargetDis(0.3f) && namo.IsSkill(2) && !namo.IsState<ShadowBuf>())
        {
            namo.UseSkill(2);
            action();
        }
    }
}