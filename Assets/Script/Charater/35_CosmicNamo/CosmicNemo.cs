using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class CosmicNemo : Namo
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
    private GameObject effecthit;
    [SerializeField]
    private GameObject effecthitblack;
    [SerializeField]
    private Sprite icon;

    [SerializeField]
    private GameObject attackObj;
    [SerializeField]
    private Sprite attackObjSprite;
    [SerializeField]
    private GameObject attackHomingObj;
    private bool attackPos = false;
    private int attackCount = 0;
    private int skill3Count = 0;
    private bool skill2On = false;

    private float maxCrit = 0; private Color[] colors = new Color[12] { new Color(1,0.8f,0.8f), new Color(1,0.9f,0.8f), new Color(1,1,0.8f),
        new Color(0.9f,1,0.8f), new Color(0.8f,1,0.8f), new Color(0.8f,1,0.9f), new Color(0.8f,1,1), new Color(0.8f,0.9f,1),
        new Color(0.8f,0.8f,1), new Color(0.9f,0.8f,1), new Color(1,0.8f,1), new Color(1,0.8f,0.9f)};
    public override void Init()
    {
        id = 1035;
        base.Init();
        SetImage(whiteNamo, whiteLeftHand, whiteRightHand, blackNamo, blackLeftHand, blackRightHand);

        if (GetMyTeam() == Team.Black)
            SetHandEffect(effecthitblack, true, 501);
        else SetHandEffect(effecthit, true, 501);
        //if (Skill1()) updateOperate.Add(new SkillBase(this, this, OnSkill1, 0));
        //if (Skill2()) updateOperate.Add(new FighterSkill2(this, this));
        //if (Skill3()) updateOperate.Add(new SkillBase(this, this, OnSkill3,2));

        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        updateOperate.Add(new NamoFindEnemy(this, this));
        updateOperate.Add(new NamoNormalAttack(this, this, "CosmicAttack"));
        maxCrit = 0;
        skill2On = false;

    }
    public override float GetDamage(float damage, float CriticalPersent, float CriticalPower, Namo attacker, float persent, AttType attType = AttType.Melee)
    {
        if (hp < hpm * 0.85f && !skill2On)
        {
            AddCriticalDamage(GetSkillFactorSkill2(0));
            AddCritical(GetSkillFactorSkill2(0));
            skill2On = true;
        }
        return base.GetDamage(damage, CriticalPersent, CriticalPower, attacker, persent, attType);
    }

    public void CreateAttackObj()
    {
        GameObject G = SummonAttackObj(attackObj);
        AttThrowObject att = G.transform.GetComponent<AttThrowObject>();
        AttObject attObject = new AttThrowObjectBuilder().
            SetMyNamo(this).
            SetMyTeam(GetMyTeam()).
            SetPersent(16.6f).
            SetAttObject(att as AttThrowObject).
            SetSpeed(3).
            SetMeetDestroy(true).
            SetSprite(attackObjSprite).
            SetHitEffect(effecthit, false).
            SetSoundEffect(501).
            SetRotation(transform.rotation).
            SetPosition(GetMyRightHand().position + transform.right * (attackPos ? 0.1f : -0.1f)).
            Build();

        AttackObjChain(new AttObjectChainData()
        {
            myNamo = this,
            attObject = att,
            attType = AttType.Throw,
            isInjection = false,
            isCopy = false
        });

        G.GetComponent<SpriteRenderer>().color = colors[attackCount % colors.Length];
        attackCount++;
        attackPos = !attackPos;
        OnCreateAttObj.OnNext(att);
        if (Skill1())
        {
            if (maxCrit < GetSkillFactorSkill1(1))
            {
                maxCrit += GetSkillFactorSkill1(0);
                AddCriticalDamage(GetSkillFactorSkill1(0) / 2);
            }
        }
        if (Skill3())
        {
            skill3Count++;
            if (skill3Count >= 6)
            {
                OnSkill3();
                skill3Count = 0;
            }
        }
    }
    public void OnSkill3()
    {
        if(hp > hpm * 0.7f)
            GetDamage(hp * 0.02f, 0, 0, this, 100);
        for (int i = 0; i < 3; i++)
        {
            if (GetTargetNamo() == null)
            {
                break;
            }
            GameObject G = SummonAttackObj(attackHomingObj);
            NightLoadAttObj att = G.transform.GetComponent<NightLoadAttObj>();
            G.GetComponent<SpriteRenderer>().color = colors[attackCount % colors.Length];
            attackCount++;

            att.SetDefault(this, 0f, GetMyTeam(), attackObjSprite, transform.position, speed: 4, persent: GetSkillFactorSkill3(0) * GetSkillDamagePersent(2));

            att.target = GetTargetNamo().GetMyTransform();
            att.team = GetMyTransform().parent;

            att.meetDestroy = true;
            att.SetLife(3f);
            att.transform.rotation = transform.rotation;
            att.transform.Rotate(0, 0, i * 40 - 220);
            att.GetComponent<TrailRenderer>().startColor = Color.red;
            att.GetComponent<TrailRenderer>().endColor = Color.clear;
            att.SetHitEffect(effect, false, 512);

            AttackObjChain(new AttObjectChainData()
            {
                myNamo = this,
                attObject = att,
                attType = AttType.Throw,
                isInjection = false,
                isCopy = false
            });

            OnCreateAttObjSkill.OnNext(att);
        }
    }
}
