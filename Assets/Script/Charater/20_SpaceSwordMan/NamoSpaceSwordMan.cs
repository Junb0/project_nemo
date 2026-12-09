using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class NamoSpaceSwordMan : Namo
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
    [SerializeField] private GameObject portalEffect;

    public bool isWarp = false;
    public bool isRandomTeleport = false;

    public override void Init()
    {

        id = 1020;
        base.Init();
        SetImage(whiteNamo, whiteRightHand, whiteLeftHand, blackNamo, blackRightHand, blackLeftHand);

        isWarp = false;
        isRandomTeleport = false;

        SetHandEffect(effect, true,522);
        //updateOperate.Add(new FighterSkill(this, this, effect));
        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        updateOperate.Add(new NamoFindEnemy(this, this));
        updateOperate.Add(new NamoNormalAttack(this, this, "NamoDevilAttack"));

        //if(Skill1()) updateOperate.Add(new SkillBase(this, this, null, 10,0,animation:"NamoInFernoSkill1"));
        if(Skill1()) updateOperate.Add(new SpaceTeleport(this, this, TargetTeleport, 0,_addDis:1.2f));
        if(Skill2()) updateOperate.Add(new SkillBase(this, this, null, 1, animation:"SpaceAttack"));
        //if(Skill2()) hitEnemyOperate.Add(new SkillBase(this, this, null));
        if(Skill3()) updateOperate.Add(new SkillBase(this, this, null, 2,animation:"SpaceSpinAttack"));
    }
    public void BaseHandAttack()
    {
        GameObject G = SummonAttackObj(attackObj);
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
    public override float GetDamage(float damage, float CriticalPersent, float CriticalPower, Namo attacker, float persent, AttType attType = AttType.Melee)
    {
        if (IsState<KnightDefenceBuf>()) damage = damage / 100 * GetSkillFactorSkill1(0);
        return base.GetDamage(damage, CriticalPersent, CriticalPower, attacker, persent, attType);
    }
   public void StackUp()
    {
    }
    public void OnOffWarp(int on)
    {
        if(on == 1)
        {
            isWarp = true;
        }
        else
        {
            isWarp = false;
        }   
    }
    public void OnOffRandomTeleport(int on)
    {
        if(on == 1)
        {
            isRandomTeleport = true;
        }
        else
        {
            isRandomTeleport = false;
        }   
    }
    public void TargetTeleport()
    {
        GameObject G = SummonAttackObj(portalEffect);
        G.transform.position = transform.position;

        transform.position = new Vector2(targetPos.x, targetPos.y);
        transform.Translate(0, -0.4f, 0);

        G = SummonAttackObj(portalEffect);
        G.transform.position = transform.position;
    }

    
}

public class SpaceTeleport :  SkillBase
{
    public SpaceTeleport(Namo _owner, Namo _target, UnityAction _action, int _skillNum, string _animation = null,float _addDis = 0) 
    : base(_owner, _target, _action, _skillNum, _animation, _addDis)
    {

    }

    public override void Operate()
    {
        if(type!=-1)
        {
            if (namo.IsSkill(type) && namo.GetDis() + addDis >= namo.GetTargetDisF() && !namo.GetTargetDis())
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
            action();
        }
    } 
}