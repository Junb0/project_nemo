using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NamoShineSkill2 : SkillDeco
{
    private Namo namo;

    private GameObject G;

    private int dep;
    Sprite[] icon;

    TimeAction timer;

    public NamoShineSkill2(IComponent component, Namo namo, Sprite[] icon) : base(component)
    {
        this.namo = namo;
        dep = 0;
        timer = null;
        this.icon = new Sprite[icon.Length];
        this.icon = icon;
    }

    public override void Operate()
    {
        if(dep < namo.GetSkillFactorSkill2(1))
        {
            dep++;
            namo.RemoveState<ShineSpeedBuf>();
            namo.AddState(new ShineSpeedBuf(namo,999999), icon[dep - 1]);
            namo.statData.attackSpeed += namo.GetSkillFactorSkill2(0)/100;
        }
        
        if(timer != null)
        {
            timer.Cancel();
        }
        timer = Timer.AddTimer(2,Clear);
    }
    private void Clear()
    {
        namo.statData.attackSpeed -= namo.GetSkillFactorSkill2(0)/100*dep;
        dep = 0;
        namo.RemoveState<ShineSpeedBuf>();
    }
}

public class ShineSpeedBuf : BufBase
{
    public ShineSpeedBuf(Namo namo, float time) : base(namo, time)
    {
    }

    public override void Init()
    {    }

}