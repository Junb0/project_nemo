using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class NamoSunbi : Namo
{
    [SerializeField]
    private Sprite whiteNamo;
    [SerializeField]
    private Sprite blackNamo;
    [SerializeField]
    private Sprite whiteLeftHand;
    [SerializeField]
    private Sprite whiteRightHand1;
    [SerializeField]
    private Sprite whiteRightHand2;
    [SerializeField]
    private Sprite whiteRightHand3;
    [SerializeField]
    private Sprite blackLeftHand;
    [SerializeField]
    private Sprite blackRightHand1;
    [SerializeField]
    private Sprite blackRightHand2;
    [SerializeField]
    private Sprite blackRightHand3;
    [SerializeField]
    private GameObject effect;
    [SerializeField]
    private GameObject attackObj;
    [SerializeField]
    private GameObject blueattackObj;
    [SerializeField]
    private GameObject redattackObj;
    [SerializeField]
    private Sprite attackObjSprite;

    [SerializeField]
    private Sprite[] Skill1Icon;

    [SerializeField]
    private GameObject hitEffect;

    [SerializeField]
    private GameObject targetEffect;
    [SerializeField]
    private GameObject targetEffect2;

    private int buffId = 0;


    public override void Init()
    {
        id = 1029;
        base.Init();
        SetImage(whiteNamo, whiteRightHand1, whiteLeftHand, blackNamo, blackRightHand1, blackLeftHand);

        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        if(Skill2()) updateOperate.Add(new SkillBase(this, this, null, 1,animation:"Namo_BlueShot1"));
        if(Skill3()) updateOperate.Add(new SkillBase(this, this, null, 2,animation:"Namo_RedShot"));
        updateOperate.Add(new NamoFindEnemy(this, this));
        updateOperate.Add(new NamoNormalAttack(this, this,"Namo_BowShot"));
    }
    public void ChangeRightArm(int id)
    {
        if (id == 0)
        {
            if (GetMyTeam() == Team.White)
                GetMyRightHand().GetComponent<SpriteRenderer>().sprite = whiteRightHand1;
            else
                GetMyRightHand().GetComponent<SpriteRenderer>().sprite = blackRightHand1;
        }
        else if (id == 1)
        {
            if (GetMyTeam() == Team.White)
                GetMyRightHand().GetComponent<SpriteRenderer>().sprite = whiteRightHand2;
            else
                GetMyRightHand().GetComponent<SpriteRenderer>().sprite = blackRightHand2;
        }
        else if (id == 2)
        {
            if (GetMyTeam() == Team.White)
                GetMyRightHand().GetComponent<SpriteRenderer>().sprite = whiteRightHand3;
            else
                GetMyRightHand().GetComponent<SpriteRenderer>().sprite = blackRightHand3;
        }
    }

    public void CreateAttObj()
    {
        if(Skill1())
        {
            if(IsState<DummyBuff>())
            {
                StatRemove(buffId, NamoStat.StatType.AttackSpeed);
                RemoveState<DummyBuff>();
                buffId = StatAdd(new modifierStat()            
                {
                    statType = NamoStat.StatType.AttackSpeed,
                    type = NamoStat.ModifierType.Additive,
                    value = 0.2f,
                    layer = StatLayer.FinalMultiply,
                });
                AddState(new DummyBuff2(this, 999999), Skill1Icon[1]);
            }
            else if (IsState<DummyBuff2>())
            {
                RemoveState<DummyBuff2>();
                StatRemove(buffId, NamoStat.StatType.AttackSpeed);
                buffId = StatAdd(new modifierStat()            
                {
                    statType = NamoStat.StatType.AttackSpeed,
                    type = NamoStat.ModifierType.Additive,
                    value = 0.3f,
                    layer = StatLayer.FinalMultiply,
                });
                AddState(new DummyBuff3(this, 999999), Skill1Icon[2]);
            }
            else if (IsState<DummyBuff3>())
            {
                RemoveState<DummyBuff3>();
                StatRemove(buffId, NamoStat.StatType.AttackSpeed);
                buffId = StatAdd(new modifierStat()            
                {
                    statType = NamoStat.StatType.AttackSpeed,
                    type = NamoStat.ModifierType.Additive,
                    value = 0.4f,
                    layer = StatLayer.FinalMultiply,
                });
                AddState(new DummyBuff4(this, 999999), Skill1Icon[3]);
            }
            else if (IsState<DummyBuff4>())
            {
            }
            else 
            {
                AddState(new DummyBuff(this, 999999), Skill1Icon[0]);
                buffId = StatAdd(new modifierStat()            
                {
                    statType = NamoStat.StatType.AttackSpeed,
                    type = NamoStat.ModifierType.Additive,
                    value = 0.1f,
                    layer = StatLayer.FinalMultiply,
                });
            }
        }
        EventBroadcaster.Broadcast(new PlaySFX(502, transform.position));
        GameObject G = SummonAttackObj(attackObj);
        G.transform.position = transform.position;
        AttThrowObject att = G.transform.GetComponent<AttThrowObject>();
        att.SetDefault(this, 0, GetMyTeam(),  100, critical, criticalDamage,  statData.ignoreGuard);

        att.SetSpeed(3);
        att.meetDestroy = true;
        att.transform.rotation = transform.rotation;
        att.SetSprite(attackObjSprite);
        att.SetHitEffect(hitEffect,false,503);
        OnCreateAttObj.OnNext(att);

        AttackObjChain(new AttObjectChainData()
        {
            myNamo = this,
            attObject = att,
            attType = AttType.Throw,
            isInjection = false,
            isCopy = false
        });
    }
    public void RedArrow()
    {
        GameObject G = SummonAttackObj(redattackObj);
        G.transform.position = transform.position;
        AttThrowObject att = G.transform.GetComponent<AttThrowObject>();
        att.SetDefault(this, 0, GetMyTeam(),  150*GetSkillDamagePersent(2), critical, criticalDamage,  statData.ignoreGuard);

        EventBroadcaster.Broadcast(new PlaySFX(502, transform.position));
        att.SetSpeed(3);
        att.meetDestroy = false;
        att.transform.rotation = transform.rotation;
        att.SetSprite(attackObjSprite);
        att.SetHitEffect(hitEffect,false,503);

        GameObject T = SummonAttackObj(targetEffect);
        T.GetComponent<EffectPosTarget>().target = G.transform;
        OnCreateAttObjSkill.OnNext(att);

        AttackObjChain(new AttObjectChainData()
        {
            myNamo = this,
            attObject = att,
            attType = AttType.Throw,
            isInjection = false,
            isCopy = false
        });
    }
    public void BlueArrow()
    {
        GameObject G = SummonAttackObj(blueattackObj);
        G.transform.position = transform.position;
        AttThrowObject att = G.transform.GetComponent<AttThrowObject>();
        att.SetDefault(this, 0, GetMyTeam(),  100*GetSkillDamagePersent(1), critical, criticalDamage,  statData.ignoreGuard);

        att.SetSpeed(3);
        att.meetDestroy = false;
        att.transform.rotation = transform.rotation;
        att.SetSprite(attackObjSprite);
        att.SetHitEffect(hitEffect,false,503);
        EventBroadcaster.Broadcast(new PlaySFX(502, transform.position));

        GameObject T = SummonAttackObj(targetEffect2);
        T.GetComponent<EffectPosTarget>().target = G.transform;
        OnCreateAttObjSkill.OnNext(att);

        AttackObjChain(new AttObjectChainData()
        {
            myNamo = this,
            attObject = att,
            attType = AttType.Throw,
            isInjection = false,
            isCopy = false
        });
    }
}
