using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class DivineGunnerBuf : BufBase
{
    public DivineGunnerBuf(Namo namo,float time) : base(namo,time){}
    public override void Init(){}
}

public class NamoDivineGunner : Namo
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
    private Sprite attackObjSprite;

    [SerializeField]
    private GameObject DivineBuffEffect;
    [SerializeField]
    private GameObject attObjectBullet;
    [SerializeField]
    private GameObject attackObjExplode;
    [SerializeField]
    private Sprite explodeSprite;

    private float Aspeed = 0;
    private bool skill3On = false;
    public override void Init()
    {
        id = 1041;
        base.Init();
        SetImage(whiteNamo, whiteRightHand, whiteLeftHand, blackNamo, blackRightHand, blackLeftHand);

        skill3On = false;

        Aspeed = 0;
        SetHandEffect(effect, true);
        //updateOperate.Add(new FighterSkill(this, this, effect));
        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        updateOperate.Add(new NamoFindEnemy(this, this));
        updateOperate.Add(new NamoNormalAttack(this, this, "GunShot"));
        if(Skill1()) StartCoroutine(Skill1Buff());
        //if(Skill1()) updateOperate.Add(new SkillBase(this, this, null, 12,0,animation:"NamoPsychicSkill1"));
        //if(Skill2()) updateOperate.Add(new SkillBase(this, this, null, 12,1,animation:"NamoPsychicSkill2"));
        if(Skill3()) updateOperate.Add(new SkillBase(this, this, ()=>{ skill3On = true; }, 2,null));
    }
    IEnumerator Skill1Buff()
    {
        yield return new WaitForSeconds(0.5f);
        Namo namo = null;
        float distance = 9999f;
        for (int i = 0; i < transform.parent.childCount; i++)
        {
            Transform child = transform.parent.GetChild(i);
            if (child.gameObject.activeSelf && child.TryGetComponent<Namo>(out Namo temp) && temp.GetMyTeam() == GetMyTeam() && temp != this)
            {
                NemoTypeInfoDatabase typeDB = DatabaseCenter.Get<NemoTypeInfoDatabase>();
                if(typeDB.GetNemoTypeInfo(temp.GetId())==null)
                {
                    continue;
                }
                if(typeDB.GetNemoTypeInfo(temp.GetId()).attackType != NemoTypeInfoDatabase.NemoType.Melee)
                {
                    continue;
                }
                float d = Vector2.Distance(transform.position, child.position);
                if (d < distance)
                {
                    distance = d;
                    namo = temp;
                }
            }
        }
        if (namo != null)
        {
            namo.AddShield(GetSkillFactorSkill1(0));
            namo.AddState(new DivineGunnerBuf(namo,999999));
            GameObject G = Instantiate(DivineBuffEffect, namo.transform);
            G.transform.localPosition = Vector3.zero;
        }
    }
    public void CreateExplodeObj(Vector2 attObjPos, float Damage = 100)
    {
        //if (!gameObject.activeSelf) return;

        GameObject G = SummonAttackObj(attackObjExplode);
        AttExplodeObject att = G.transform.GetComponent<AttExplodeObject>();

        att.SetDefault(this, 0, GetMyTeam(),  explodeSprite, attObjPos, speed: 0, persent: GetSkillFactorSkill3(0)*GetSkillDamagePersent(2));
        att.meetDestroy = false;
        att.transform.rotation = transform.rotation;

        att.SetAttackDebuf(()=>new DebufTimeScaleBuff(this,2,0));

        att.GetComponent<TrailRenderer>().startColor = Color.yellow;
        att.GetComponent<TrailRenderer>().endColor = Color.white;
        att.SetAnimation("ExplodeAnimator");
        att.SetHitEffect(effect,true);

        AttackObjChain(new AttObjectChainData()
        {
            myNamo = this,
            attObject = att,
            attType = AttType.Explode,
            isInjection = false,
            isCopy = false
        });

    }
    public void CreateAttObj()
    {
        for(int k=0;k<abilityStat.attackCopy;k++)
        {
        GameObject G = SummonAttackObj(attackObj);
        //G의 rotation이 타겟을 향하도록 설정
        G.transform.position = GetMyRightHand().position;
        Vector3 quaternionToTarget = Quaternion.Euler(0, 0, 1) * (G.transform.position - GetTargetPos());
        Quaternion targetRotation = Quaternion.LookRotation(forward: Vector3.forward, upwards: quaternionToTarget);
        G.transform.rotation = targetRotation;
        G.transform.GetChild(0).localScale = new Vector3(1, GetTargetDisF()*5, 1f);

            G.transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = attackObjSprite;
            GetTargetNamo().GetDamage(GetAttDamage(), critical, criticalDamage, this, 100);
            GameObject G2 = SummonAttackObj(effect);
            G2.transform.position = GetTargetNamo().GetMyTransform().position;
        
        EventBroadcaster.Broadcast(new PlaySFX(528, transform.position));
        if(skill3On)
        {
            CreateExplodeObj(GetTargetPos(), GetAttDamage());
            skill3On = false;
        }
        
        }
        if(Skill2())
        {
            for (int i = 0; i < transform.parent.childCount; i++)
            {
                Transform child = transform.parent.GetChild(i);
                if (child.gameObject.activeSelf && child.TryGetComponent<Namo>(out Namo temp) && temp.GetMyTeam() == GetMyTeam())
                {
                    if(temp.IsState<DivineGunnerBuf>())
                    {
                        temp.GetHeal(temp.GetHpm()/100);
                    }
                }
            }
            GetHeal(GetHpm()/100);
        }
    }
}