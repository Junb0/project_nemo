using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;

public class GodFigherNamo : Namo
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
    private GameObject attackEffect;
    [SerializeField]
    private GameObject explodeObj;
    [SerializeField]
    private Sprite attackObjSprite;
    [SerializeField]
    private Sprite guardEffectSprite;
    [SerializeField]
    private ParticleSystem punchEffect;
    [SerializeField]
    private ParticleSystem guardEffect;

    public override void Init()
    {
        id = 1040;
        base.Init();
        SetImage(whiteNamo, whiteRightHand, whiteLeftHand, blackNamo, blackRightHand, blackLeftHand);


        if (Skill1()) updateOperate.Add(new SkillBase(this,this, null, 0, "GodPunch Explode"));
        if (Skill2()) takeDamageOperate.Add(new SkillBase(this,this, OnSkill2,1,addDis:30));
        if (Skill3()) updateOperate.Add(new SkillBase(this, this, null, 2,"GodPunch Lazer",addDis:15));

        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        updateOperate.Add(new NamoFindEnemy(this, this));
        updateOperate.Add(new NamoNormalAttack(this, this, "GodPunch"));
    }
    public void OnSkill2()
    {
        StartCoroutine(Skill2Coroutine());
    }
    IEnumerator Skill2Coroutine()
    {
        GetHeal(GetHpm()*0.15f);
        AddState(new KnightDefenceBuf(this,5));
        guardEffect.Play();
        yield return new WaitForSeconds(5);
        for(int i=0;i<10;i++)
        {
            float r = 1;
            int dir = i*36;
            Vector3 pos = transform.position + new Vector3(Mathf.Cos(dir * Mathf.Deg2Rad), Mathf.Sin(dir * Mathf.Deg2Rad), 0) * r;
            ExplodeGuardAttack(pos);

        }
        for(int i=0;i<5;i++)
        {
            float r = 0.5f;
            int dir = i*72 + 36;
            Vector3 pos = transform.position + new Vector3(Mathf.Cos(dir * Mathf.Deg2Rad), Mathf.Sin(dir * Mathf.Deg2Rad), 0) * r;
            ExplodeGuardAttack(pos);
        }
    }
    public void ExplodeGuardAttack(Vector3 pos)
    {
            GameObject G = SummonAttackObj(explodeObj);
            AttExplodeObject att = G.transform.GetComponent<AttExplodeObject>();

            att.SetDefault(this, 10, GetMyTeam(),  guardEffectSprite, pos, speed: 0, persent: GetSkillFactorSkill2(1)*GetSkillDamagePersent(1));
            att.meetDestroy = false;
            att.transform.rotation = transform.rotation;
            att.SetHpDrain(30);

            att.SetAnimation("ExplodeAnimator");
            att.SetSoundEffect(530);

        AttackObjChain(new AttObjectChainData()
        {
            myNamo = this,
            attObject = att,
            attType = AttType.Explode,
            isInjection = false,
            isCopy = false
        });
    }
    public override float GetDamage(float damage, float CriticalPersent, float CriticalPower, Namo attacker, float persent, AttType attType = AttType.Melee)
    {
        if (IsState<KnightDefenceBuf>()) damage = damage / 100 * GetSkillFactorSkill2(0);
        return base.GetDamage(damage, CriticalPersent, CriticalPower, attacker, persent, attType);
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
        SetMeetDestroy(false).
        SetSize(Vector2.one * 0.4f  * GetSize()).
        SetHitEffect(effect, false).
        SetSoundEffect(501).
        SetPosition(GetMyRightHand().position).
        SetLife(0.3f).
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
    public void StartRightHandEffect()
    {
        punchEffect.Play();
    }
    public void CreateExplode()
    {
        GameObject G = SummonAttackObj(explodeObj);
        AttExplodeObject att = G.transform.GetComponent<AttExplodeObject>();

        att.SetDefault(this, 10, GetMyTeam(),  attackObjSprite, GetMyRightHand().position, speed: 0, persent: GetSkillFactorSkill1(0)*GetSkillDamagePersent(0));
        att.meetDestroy = false;
        att.transform.rotation = transform.rotation;

		att.SetAttackDebuf(() => new FinalDamageBuff(this, 3, -0.3f));
		att.SetAnimation("DragonExplode");
        att.SetSoundEffect(530);
    }
    public void OnSkill3()
    {
        StartCoroutine(AttackCoroutine());
    }
    IEnumerator AttackCoroutine()
    {

        AddState(new SleepBuf(this,1));
        GameObject layer = BattlePullingManager.InstantiatePulling(AddressableLoader.Load<GameObject>("AttObject/GodFighterLazer"));
        layer.transform.position = transform.position;
        layer.transform.rotation = transform.rotation;

        for (int i = 0; i < 9; i++)
        {
            yield return new WaitForSeconds(0.1f);
            GameObject G = BattlePullingManager.InstantiatePulling(AddressableLoader.Load<GameObject>("Nemo/AttackObj/AttackObj"));
            AttObject att = G.GetComponent<AttObject>();
            AttObject attObject = new AttThrowObjectBuilder().
            SetMyNamo(this).
            SetMyTeam(GetMyTeam()).
            SetPersent(GetSkillFactorSkill3(0)*GetSkillDamagePersent(2) / 9f).
            SetAttObject(att).
            SetSpeed(0).
            SetMeetDestroy(false).
            SetSize(Vector2.right*1.2f + Vector2.up*20).
            SetOffset(Vector2.up*10).
            SetSoundEffect(501).
            SetKnockPower(2.5f).
            SetPosition(layer.transform.position).
            SetRotation(layer.transform.rotation).
            SetLife(0.1f).
            Build();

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
}
