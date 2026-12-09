using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class NamoDevil : Namo
{
    [SerializeField]
    private Sprite whiteNamo;
    [SerializeField]
    private Sprite blackNamo;
    [SerializeField]
    private Sprite whiteLeftHand;
    [SerializeField]
    private Sprite whiteRightHand;
    [SerializeField]
    private Sprite blackLeftHand;
    [SerializeField]
    private Sprite blackRightHand;
    [SerializeField]
    private GameObject effect;

    [SerializeField]
    private GameObject attackObj;
    [SerializeField]
    private GameObject attackObj2;
    [SerializeField] private Sprite[] icon;

    [SerializeField] private GameObject effectPosTarget;
    [SerializeField] private Sprite fieldSprite;
    public override void Init()
    {
        id = 1014;

        base.Init();
        SetImage(whiteNamo, whiteRightHand, whiteLeftHand, blackNamo, blackRightHand, blackLeftHand);


        SetHandEffect(effect, true, 524);
        //updateOperate.Add(new FighterSkill(this, this, effect));
        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        updateOperate.Add(new NamoFindEnemy(this, this));
        updateOperate.Add(new NamoNormalAttack(this, this, "NamoDevilAttack"));

        //if(Skill1()) updateOperate.Add(new SkillBase(this, this, null, 10,0,animation:"NamoInFernoSkill1"));
        //if(Skill1()) updateOperate.Add(new SkillBase(this, this, null, 12,0,animation:"NamoPsychicSkill1"));
        if(Skill2()) takeDamageOperate.Add(new SkillBase(this, this, Barrier, 1, addDis:554f));
        if(Skill3()) updateOperate.Add(new Skill3(this, this, Skill3Field));
        // 각성(NemoAwakening, 테스트에서만 켜짐): 체력 50% 미만인 동안 공격속도 2배
        updateOperate.Add(new AwakenRage(this, this));
    }

    public void BaseHandAttack()
    {
        GameObject G = SummonAttackObj(attackObj2);
        AttObject att = G.GetComponent<AttObject>();
        AttObject attObject = new AttThrowObjectBuilder().
        SetMyNamo(this).
        SetMyTeam(GetMyTeam()).
        SetAttType(AttType.Melee).
        SetPersent(100).
        SetAttObject(att).
        SetSpeed(0).
        SetRotation(transform.rotation).
        SetMeetDestroy(false).
        SetSize(Vector2.one * 0.48f  * GetSize()).
        SetOffset((Vector2.right * 0f + Vector2.up * 0.16f) * GetSize()).
        SetHitEffect(effect, false).
        SetSoundEffect(524).
        SetPosition(this.transform.position).
        SetLife(0.1f).
        Build();

        AttackObjChain(new AttObjectChainData()
        {
            myNamo = this,
            attObject = attObject,
            attType = AttType.Melee,
            isInjection = false,
            isCopy = false
        });
    }

    public void PowerAttack()
    {
        GameObject G = SummonAttackObj(attackObj2);
        AttObject att = G.GetComponent<AttObject>();
        AttObject attObject = new AttThrowObjectBuilder().
        SetMyNamo(this).
        SetMyTeam(GetMyTeam()).
        SetAttType(AttType.Melee).
        SetPersent(100).
        SetAttObject(att).
        SetSpeed(0).
        SetMeetDestroy(false).
        SetRotation(transform.rotation).
        SetKnockPower(15).
        SetSize(Vector2.one * 0.96f  * GetSize()).
        SetOffset((Vector2.right * 0f + Vector2.up * 0.48f) * GetSize()).
        SetHitEffect(effect, false).
        SetSoundEffect(524).
        SetPosition(this.transform.position).
        SetLife(0.1f).
        Build();

        AttackObjChain(new AttObjectChainData()
        {
            myNamo = this,
            attObject = attObject,
            attType = AttType.Melee,
            isInjection = false,
            isCopy = false
        });
    }
    public void Barrier()
    {
        GameObject G = SummonAttackObj(effectPosTarget);
        G.GetComponent<EffectPosTarget>().target = this.transform;

        AddState(new DevilBarrierBuf(this,GetSkillFactorSkill2(0)),icon[3]);
    }
    public override float GetDamage(float damage, float CriticalPersent, float CriticalPower, Namo attacker, float persent, AttType attType = AttType.Melee)
    {
        if (IsState<DevilBarrierBuf>()) damage = damage / 2;
        SetXspeed(0);
        SetYspeed(0);
        return base.GetDamage(damage, CriticalPersent, CriticalPower, attacker, persent, attType);
    }

    public void Skill3Field()
    {
        GameObject G = SummonAttackObj(attackObj);
        G.transform.position = GetMyTransform().position;

        // 각성하면 영역 피해 2배, 무적·영역 4초 → 6초(영역은 무적보다 1초 길게 남는 원래 비율 유지)
        bool awakened = NemoAwakening.IsAwakened(this);
        float persent = GetSkillFactorSkill3(0)*GetSkillDamagePersent(2) * (awakened ? 2 : 1);
        AttExplodeObject att =  G.GetComponent<AttExplodeObject>();
        att.SetDefault(this, 0, GetMyTeam(), fieldSprite,transform.position, persent:persent);
        att.SetLife(awakened ? 7 : 5);
        att.SetAnimation("DevilField");
        AddState(new HideBuf(this,awakened ? 6 : 4),null);
    
    }

    public void StackUp()
    {
        if(!Skill1())return;
        if(IsState<DevilAttack1Buf>())
        {
            AddState(new DevilAttack2Buf(this,999999),icon[1]);
            RemoveState<DevilAttack1Buf>();
        }
        else if(IsState<DevilAttack2Buf>())
        {
            AddState(new DevilAttack3Buf(this,999999),icon[2]);
            RemoveState<DevilAttack2Buf>();
        }
        else if(IsState<DevilAttack3Buf>())
        {
            RemoveState<DevilAttack3Buf>();
            AddQueueAnimation("NamoDevilPowerAttack");
        }
        else
        {
            AddState(new DevilAttack1Buf(this,999999),icon[0]);
        }
    }
public class AwakenRage : SkillBase
{
    public AwakenRage(IComponent component, Namo namo) : base(component, namo, null)
    {
    }
    public override void Operate()
    {
        if (!NemoAwakening.IsAwakened(namo)) return;
        bool low = namo.GetHp() / namo.GetHpm() < 0.5f;
        bool on = namo.IsState<DevilAwakenSpeedBuf>();
        if (low && !on) namo.AddState(new DevilAwakenSpeedBuf(namo, 999999, 1f), null);
        else if (!low && on) namo.RemoveState<DevilAwakenSpeedBuf>();
    }
}
public class Skill3 : SkillBase
{
    GameObject effectPosTarget;
    public Skill3(IComponent component, Namo namo, UnityAction action) : base(component, namo, action)
    {
    }
    public override void Operate()
    {
        if (namo.GetHp() / namo.GetHpm() <= 0.5f && namo.IsSkill(2))
        {
            action();
            namo.UseSkill(2);
        }
    }

}
}
public class DevilAttack1Buf : BufBase
{
    public DevilAttack1Buf(Namo namo, float time) : base(namo, time){}
    public override void Init(){}
}
public class DevilAttack2Buf : BufBase
{
    public DevilAttack2Buf(Namo namo, float time) : base(namo, time){}
    public override void Init(){}
}
public class DevilAttack3Buf : BufBase
{
    public DevilAttack3Buf(Namo namo, float time) : base(namo, time){}
    public override void Init(){}
}
// 각성 공속 버프. 다른 유닛이 거는 AnimationSpeedBuf와 겹침 판정이 섞이지 않게 따로 둔다(같은 종류 판정은 정확한 클래스 기준).
public class DevilAwakenSpeedBuf : AnimationSpeedBuf
{
    public DevilAwakenSpeedBuf(Namo namo, float time, float speed) : base(namo, time, speed){}
}
public class DevilBarrierBuf : BufBase
{
    public DevilBarrierBuf(Namo namo, float time) : base(namo, time){}
    public override void Init(){}
}