using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MagicNamoSkill3 : SkillDeco
{
    private Namo namo;
    private Sprite[] icon;

    private int id;
    private GameObject effect;

    public MagicNamoSkill3(IComponent component, Namo namo, Sprite[] icon, GameObject effect) : base(component)
    {
        id = 0;
        this.namo = namo;
        this.icon = icon;
        this.effect = effect;
    }

    public override void Operate()
    {
        if(id < 3)
        {
            if (namo.IsState<MagicCoolDownBuf>())
            {
                namo.RemoveState<MagicCoolDownBuf>();
            }
            namo.AddState(new MagicCoolDownBuf(namo,999999), icon[id]);
            id++;
        }
        else
        {
            if (namo.IsState<MagicCoolDownBuf>())
            {
                namo.RemoveState<MagicCoolDownBuf>();
            }
            id = 0;
            namo.CoolSkillReduce(0, namo.GetSkillFactorSkill3(0));
            namo.CoolSkillReduce(1, namo.GetSkillFactorSkill3(0));
            namo.CoolSkillReduce(2, namo.GetSkillFactorSkill3(0));
            GameObject G = BattlePullingManager.InstantiatePulling(effect,namo.GetMyTransform());
            G.transform.localPosition = Vector2.zero;
        }
    }
}
 public class MagicCoolDownBuf : BufBase
 {
        public MagicCoolDownBuf(Namo namo, float time) : base(namo,time){}
        public override void Init()
        {
        }
 }