using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FighterSkill3 : SkillDeco, IComponentGet
{
    private Namo namo;
    private Sprite icon;

    public FighterSkill3(IComponent component, Namo namo, Sprite icon) : base(component)
    {
        this.namo = namo;
        this.icon = icon;
    }

    public void GetData(Type obj)
    {
        if (namo.IsSkill(2))
        {
            namo.RemoveState(obj);
        }
    }

    public override void Operate()
    {
        if (namo.IsSkill(2))
        {
            namo.AddState(new DefBuf(namo,2,50), icon);
            namo.UseSkill(2);
        }
    }
}