using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HalfMoonBearSkill2 : SkillDeco
{
    private Namo namo;
    private GameObject effect;

    private Sprite white_base;
    private Sprite white_other;
    private Sprite black_base;
    private Sprite black_other;

    private Sprite icon;

    private GameObject G;

    private SleepBuf sleepBuf;

    private float timer;
    private float check;
    private bool mode;

    public HalfMoonBearSkill2(IComponent component, Namo namo, GameObject effect, Sprite w, Sprite w2, Sprite b, Sprite b2,Sprite icon) : base(component)
    {
        this.namo = namo;
        this.effect = effect;
        white_base = w;
        white_other = w2;
        black_base = b;
        black_other = b2;
        this.icon = icon;
        mode = false;
    }

    public override void Operate()
    {
        if (namo.GetHp() / namo.GetHpm() <= 0.2f && namo.IsSkill(1))
        {
            namo.UseSkill(1);
            namo.AddQueueAnimation("Namo_Idle", Effect);
        }
    }
    private void Effect()
    {
        sleepBuf = new SleepBuf(namo, 999999);
        namo.AddState(sleepBuf,icon);
        timer = 0;
        mode = true;
        check = 1;
        G = BattlePullingManager.InstantiatePulling(effect, namo.GetMyTransform());
        G.transform.localPosition = Vector3.zero;
        namo.SetImage(wbody: white_other,bbody: black_other);
        namo.AddTimer(1, Heal);
        //G = SummonAttackObj(Magicaleffect, namo.GetMyTransform());
        //G.transform.localPosition = Vector3.zero;
    }
    void Heal()
    {
        namo.GetHeal((int)(namo.GetHpm() * namo.GetSkillFactorSkill2(0) / 600));
        check += 1;
        if (check > 6)
        {
            Skill2();
        }
        else
        {
            namo.AddTimer(1, Heal);
        }
    }
    void Skill2()
    {
        sleepBuf.RemoveBuf();
        namo.RemoveState(sleepBuf);
        mode = false;
        G.SetActive(false);
        namo.SetImage(wbody: white_base, bbody: black_base);
    }

}
