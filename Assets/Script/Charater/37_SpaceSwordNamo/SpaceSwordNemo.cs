using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Unity.VisualScripting;
using UnityEngine;

public class SpaceSwordNemo : Namo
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
    private GameObject hitEffect;
    [SerializeField]
    private GameObject hitEffectBlack;
    [SerializeField]
    private Sprite skill1Sprite;

    [SerializeField]
    private GameObject attackObj;

    [SerializeField]
    private ParticleSystem swordEffect;
    [SerializeField]
    private GameObject skill1AttackObj;
    [SerializeField]
    private ParticleSystem skill2Effect;

    private Namo skill3Target;
    public override void Init()
    {
        id = 1037;
        base.Init();
        SetImage(whiteNamo, whiteRightHand, whiteLeftHand, blackNamo, blackRightHand, blackLeftHand);

        if (GetMyTeam() == Team.Black)
            SetHandEffect(hitEffectBlack, true, 501);
        else SetHandEffect(hitEffect, true, 501);
        if (Skill1()) updateOperate.Add(new SkillBase(this, this, null, 0, "SpaceSwordSkill1"));
        if (Skill2()) updateOperate.Add(new SkillBase(this, this, null, 1, "SpaceSwordSkill2"));
        if (Skill3()) updateOperate.Add(new SkillBase(this, this, null, 2, "SpaceSwordSkill3"));

        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        updateOperate.Add(new NamoFindEnemy(this, this));
        updateOperate.Add(new NamoNormalAttack(this, this, "SpaceSwordAttack"));

    }
    public void SwordEffectOn()
    {
        swordEffect.Play();
    }
    public void CreateRightHandAttack()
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
        SetMeetDestroy(false).
        SetSize((Vector2.right * 1 + Vector2.up * 0.8f) * GetSize()).
        SetOffset((Vector2.right * -0.2f + Vector2.up * 0.4f) * GetSize()).
        SetHitEffect(hitEffect, true).
        SetSoundEffect(524).
        SetKnockPower(1).
        SetPosition(GetMyRightHand().position).
        SetRotation(GetMyRightHand().rotation).
        SetLife(0.1f).
        Build();

        AttackObjChain(new AttObjectChainData()
        {
            myNamo = this,
            attObject = att,
            attType = AttType.Melee,
            isInjection = false,
            isCopy = false
        });
    }
    public void Skill1BuffOn()
    {
        AddState(new DefBuf(this, 2f, 50f));
    }
    public void PushEnemy()
    {
        Vector3 myPos = GetMyTransform().position;
        Vector3 quaternionToTarget;
        quaternionToTarget = Quaternion.Euler(0, 0, 1) * (GetTargetPos() - myPos);
        Quaternion targetRotation = Quaternion.LookRotation(forward: Vector3.forward, upwards: quaternionToTarget);
        transform.rotation = targetRotation;

        SetFrontSpeed(20);
    }
    public void CreateSkill1Attack()
    {
        GameObject G = SummonAttackObj(skill1AttackObj);
        AttObject att = G.GetComponent<AttObject>();
        AttObject attObject = new AttThrowObjectBuilder().
        SetMyNamo(this).
        SetMyTeam(GetMyTeam()).
        SetAttType(AttType.Melee).
        SetPersent(100).
        SetAttObject(att).
        SetSpeed(0).
        SetMeetDestroy(false).
        SetSize((Vector2.right * 1.7f + Vector2.up * 1.7f) * GetSize()).
        SetOffset((Vector2.right * 0f + Vector2.up * 0f) * GetSize()).
        SetHitEffect(hitEffect, true).
        SetSoundEffect(524).
        SetKnockPower(1).
        SetSprite(skill1Sprite).
        SetPosition(transform.position).
        SetRotation(transform.rotation).
        SetLife(1f).
        Build();
        G.transform.GetChild(0).GetComponent<ParticleSystem>().Play();
        G.transform.GetChild(1).GetComponent<ParticleSystem>().Play();

        AttackObjChain(new AttObjectChainData()
        {
            myNamo = this,
            attObject = att,
            attType = AttType.Melee,
            isInjection = false,
            isCopy = false
        });
    }
    public void Skill2EffectOn()
    {
        skill2Effect.Play();
    }
    public void CreateSkill2Attack()
    {
        GameObject G = SummonAttackObj(attackObj);
        AttObject att = G.GetComponent<AttObject>();
        AttObject attObject = new AttThrowObjectBuilder().
        SetMyNamo(this).
        SetMyTeam(GetMyTeam()).
        SetAttType(AttType.Melee).
        SetPersent(300 / 12f).
        SetAttObject(att).
        SetSpeed(0).
        SetMeetDestroy(false).
        SetSize((Vector2.right * 0.7f + Vector2.up * 2f) * GetSize()).
        SetOffset((Vector2.right * 0f + Vector2.up * 1f) * GetSize()).
        SetHitEffect(hitEffect, true).
        SetSoundEffect(524).
        SetKnockPower(1).
        SetPosition(transform.position).
        SetRotation(transform.rotation).
        SetLife(0.1f).
        Build();
        AttackObjChain(new AttObjectChainData()
        {
            myNamo = this,
            attObject = att,
            attType = AttType.Melee,
            isInjection = false,
            isCopy = false
        });

    }
    public void CreateSkill3Attack()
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
        SetMeetDestroy(false).
        SetSize((Vector2.right * 1 + Vector2.up * 0.8f) * GetSize()).
        SetOffset((Vector2.right * -0.2f + Vector2.up * 0.4f) * GetSize()).
        SetHitEffect(hitEffect, true).
        SetSoundEffect(524).
        SetKnockPower(1).
        SetPosition(GetMyRightHand().position).
        SetRotation(GetMyRightHand().rotation).
        SetLife(0.1f).
        Build();
        AttackObjChain(new AttObjectChainData()
        {
            myNamo = this,
            attObject = att,
            attType = AttType.Melee,
            isInjection = false,
            isCopy = false
        });
    }
    public void Skill3Push()
    {
        transform.position += transform.up * 5f;
        SetFrontSpeed(-10);
        skill3Target = GetTargetNamo();
        if (skill3Target != null)
        {
            skill3Target.AddState(new DebufTimeScaleBuff(skill3Target, 3f, 0));
            StartCoroutine(OnSkill3());
        }
    }
    IEnumerator OnSkill3()
    {
        float time = 0;
        while (time < 1)
        {
            time += Time.deltaTime;
            if (skill3Target != null)
                skill3Target.transform.position = transform.position + transform.up * 0.5f;
            yield return null;
        }
    }
}
