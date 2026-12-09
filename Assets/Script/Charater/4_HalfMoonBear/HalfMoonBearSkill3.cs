using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HalfMoonBearSkill3 : SkillDeco
{
    private Namo namo;
    private GameObject effect;

    private Sprite icon;

    private GameObject G;


    public HalfMoonBearSkill3(IComponent component, Namo namo, GameObject effect, Sprite icon) : base(component)
    {
        this.namo = namo;
        this.effect = effect;
        this.icon = icon;

    }

    public override void Operate()
    {
        if ( namo.GetTargetDis(0.4f) && namo.IsSkill(2))
        {
            namo.UseSkill(2);
            namo.AddQueueAnimation("Namo_Idle", Effect);
        }
    }
    private void Effect()
    {
        float ignoreGuard = 1;
        if(this.namo is Namo)
        {
            ignoreGuard = (this.namo as Namo).GetStatData().ignoreGuard;
        }

        G = BattlePullingManager.InstantiatePulling(effect);
        G.transform.position = namo.GetMyTransform().position;
        G.GetComponent<HalfMoonBearCryAttack>().SetDebufSprite(icon);
        G.GetComponent<HalfMoonBearCryAttack>().SetDefault(namo, 0, namo.GetMyTeam(), 0, 0, ignoreGuard);
        G.GetComponent<HalfMoonBearCryAttack>().time = namo.GetSkillFactorSkill3(0);
        G.GetComponent<CircleCollider2D>().radius = 1;

        namo.AttackObjChain(new AttObjectChainData()
        {
            myNamo = namo,
            attObject = G.GetComponent<AttObject>(),
            attType = AttType.Explode,
            isInjection = false,
            isCopy = false
        });
        //G = SummonAttackObj(Magicaleffect, namo.GetMyTransform());
        //G.transform.localPosition = Vector3.zero;
    }
}
