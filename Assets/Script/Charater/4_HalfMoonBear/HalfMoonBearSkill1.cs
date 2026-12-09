using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HalfMoonBearSkill1 : SkillDeco
{
    private Namo namo;
    private GameObject earthquakeEffect;
    private GameObject Magicaleffect;

    private Vector3 undo_pos;
    private Vector3 pos;

    private float time;

    GameObject G;

    public HalfMoonBearSkill1(IComponent component, Namo namo, GameObject effect, GameObject effect2) : base(component)
    {
        this.namo = namo;
        this.earthquakeEffect = effect;
        this.Magicaleffect = effect2;
        pos = Vector2.zero+ Vector2.right * 20;
    }

    public override void Operate()
    {
        if (pos.x != 20)
        {
            namo.GetMyTransform().position = undo_pos + (pos - undo_pos) * time;
            time += Time.deltaTime;
            if(time > 1)
            {
                Skill1();
            }
        }
        if (namo.GetTargetDis(1.5f) && namo.IsSkill(0) && !namo.IsState<SleepBuf>())
        {
            namo.UseSkill(0);
            namo.AddQueueAnimation("HalfMoonBearJump", Effect);
        }
    }
    private void Effect()
    {
        time = 0;
        undo_pos = namo.GetMyTransform().position;
        pos = namo.GetTargetPos();
        //GameObject G = SummonAttackObj(effect, namo.GetMyRightHand());
        //G.transform.localPosition = Vector3.zero + Vector3.up * 0.2f;

        //G = SummonAttackObj(Magicaleffect, namo.GetMyTransform());
        //G.transform.localPosition = Vector3.zero;
    }
    private void Skill1()
    {
        G = BattlePullingManager.InstantiatePulling(earthquakeEffect);
        G.GetComponent<CircleCollider2D>().enabled = true;
        G.transform.position = pos;
        namo.AddTimer(0.1f, Call);
        pos = Vector2.zero + Vector2.right * 20;

        AttExplodeObject att = G.transform.GetComponent<AttExplodeObject>();
        att.SetDefault(namo, 10, namo.GetMyTeam(), null, namo.GetMyTransform().position,persent:namo.GetSkillFactorSkill1(0)*namo.GetSkillDamagePersent(0));

        namo.AttackObjChain(new AttObjectChainData()
        {
            myNamo = namo,
            attObject = att,
            attType = AttType.Explode,
            isInjection = false,
            isCopy = false
        });
    }
    private void Call()
    {
        if(G != null)
        {
            G.GetComponent<CircleCollider2D>().enabled = false;
        }
    }
}
