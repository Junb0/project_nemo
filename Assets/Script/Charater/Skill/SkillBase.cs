using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class SkillBase : SkillDeco
{
    protected Namo namo;


    protected TimeAction timer;

    protected UnityAction action;

    protected string animation;
    protected float cooltime;
    protected int type;
    
    protected float addDis;

    public SkillBase(IComponent component, Namo namo, UnityAction action) : base(component)
    {
        this.namo = namo;
        timer = null;
        this.action = action;
        animation = "";
        cooltime = -1;
        type = -1;
        addDis = 0;
    }

    public SkillBase(IComponent component, Namo namo, UnityAction action, int type, string animation = null, float addDis = 0) : base(component)
    {
        this.namo = namo;
        timer = null;
        this.action = action;
        this.animation = animation;
        this.type = type;
        this.addDis = addDis;
    }

    public override void Operate()
    {
        if(type!=-1)
        {
            if (namo.IsSkill(type) &&  namo.GetTargetDis(addDis))
            {
                namo.UseSkill(type);
                if(animation != null)
                {
                    namo.AddQueueAnimation(animation, action);
                }
                else
                {
                    action();
                }
            }
        }
        else
        {
            if(namo.IsSkill(-1))   
            action();
        }
    }
}