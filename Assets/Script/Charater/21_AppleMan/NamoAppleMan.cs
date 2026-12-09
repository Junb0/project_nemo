using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
public class NamoAppleMan : Namo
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
    [SerializeField] private Sprite AttSprite;

    
    [SerializeField]
    private GameObject appleMan;

    [SerializeField]
    private GameObject goldApple;
    [SerializeField]
    private Sprite goldAppleSprite;
    public override void Init()
    {

        id = 1021;
        base.Init();
        SetImage(whiteNamo, whiteRightHand, whiteLeftHand, blackNamo, blackRightHand, blackLeftHand);
   

        SetHandEffect(effect, true);
        //updateOperate.Add(new FighterSkill(this, this, effect));
        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        updateOperate.Add(new NamoFindEnemy(this, this));
        updateOperate.Add(new NamoNormalAttack(this, this, "IdolAttack"));

        if(Skill1()) updateOperate.Add(new SkillBase(this, this, CreateMe, 0));
        //if(Skill1()) updateOperate.Add(new SkillBase(this, this, null, 12,0,animation:"NamoPsychicSkill1"));
        if(Skill2()) updateOperate.Add(new EatApple(this, this, null, 1,_animation:"AppleEat"));
        if(Skill3()) updateOperate.Add(new SkillBase(this, this,null, 2,animation:"Namo_GoldApple"));
    }
    public void CreateAttObj()
    {
        GameObject G = SummonAttackObj(attackObj);
        AttThrowObject att = G.transform.GetComponent<AttThrowObject>();

        att.SetDefault(this, 0.5f, GetMyTeam(), AttSprite, transform.position, speed: 3);
        att.meetDestroy = true;
        att.SetLife(3f);
        att.transform.rotation = transform.rotation;
        att.GetComponent<TrailRenderer>().startColor = Color.red;
        att.GetComponent<TrailRenderer>().endColor = Color.white;
        att.SetHitEffect(effect,true,502);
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
    public void CreateMe()
    {
        NemoInfoDatabase.NemoStatData data = GetStatData();
        data.hp *= GetSkillFactorSkill1(0) / 100;
        data.range = 0;


        Namo namo = StageBinder.namoDeckCreate.Spawn(3004, transform.position + Vector3.right * Random.Range(-0.1f, 0.1f) + Vector3.up * Random.Range(-0.1f, 0.1f) + transform.up * 0.32f
        , data, plusStatData, false, false, true, GetMyTeam());
        namo.GetComponent<NamoRealAppleMan>().namo = this;
    }
    public void HealHp()
    {
        EventBroadcaster.Broadcast(new PlaySFX(506, transform.position));
        GetHeal((GetHpm()*GetSkillFactorSkill2(0)/200));
    }
    public void ThrowGoldApple()
    {
        GameObject G = SummonAttackObj(goldApple);
        AttThrowObject att = G.transform.GetComponent<AttThrowObject>();

        att.SetDefault(this, 0.5f, GetMyTeam(), goldAppleSprite, transform.position, speed: 3);
        att.meetDestroy = true;
        att.SetLife(3f);
        
        Transform target_ = transform;
        float damage = 0;
        for (int i = 0; i < transform.parent.childCount; i++)
        {
            //가장 높은 공격력을 찾아줘
            if (!transform.parent.GetChild(i).gameObject.activeSelf) continue;
            Namo namo = transform.parent.GetChild(i).GetComponent<Namo>();
            float temp = namo.GetAttDamage();
            if (temp > damage)
            {
                damage = temp;
                target_ = namo.transform;
            }

        }

        G.transform.position = transform.position;
        Vector3 quaternionToTarget = Quaternion.Euler(0, 0, 1) * (target_.position - G.transform.position);
        Quaternion targetRotation = Quaternion.LookRotation(forward: Vector3.forward, upwards: quaternionToTarget);
        att.transform.rotation = targetRotation;
        att.GetComponent<NamoGoldAppleHeal>().target = target_.GetComponent<Namo>();
        att.SetSoundEffect(506);
        att.GetComponent<TrailRenderer>().startColor = Color.yellow;
        att.GetComponent<TrailRenderer>().endColor = Color.white;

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
public class EatApple :  SkillBase
{
    public EatApple(Namo _owner, Namo _target, UnityAction _action,  int _skillNum, string _animation = null,float _addDis = 0) 
    : base(_owner, _target, _action, _skillNum, _animation, _addDis)
    {

    }

    public override void Operate()
    {
        if(namo.GetHp() < namo.GetHpm()/5*3)
        {
            if (namo.IsSkill(type) && namo.GetTargetDis(addDis))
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
            //action();
        }
    } 
}