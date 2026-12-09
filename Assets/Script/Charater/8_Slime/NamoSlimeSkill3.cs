using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class NamoSlimeSkill3 : SkillDeco
{
    private Namo namo;


    TimeAction timer;

    UnityAction action;

    public NamoSlimeSkill3(IComponent component, Namo namo, UnityAction action) : base(component)
    {
        this.namo = namo;
        timer = null;
        this.action = action;
    }

    public override void Operate()
    {
        action();
    }
}