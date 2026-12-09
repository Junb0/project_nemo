using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NamoHealer : Namo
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
    private GameObject attackObjExp;
    [SerializeField]
    private Sprite attackObjSprite;
    [SerializeField]
    private Sprite explodeObjSprite;

    [SerializeField]
    private GameObject healOtherEffect;

    [SerializeField]
    private GameObject healMagic;
    [SerializeField]
    private GameObject hitEffect;

    public override void Init()
    {
        id = 1006;
        base.Init();
        SetImage(whiteNamo, whiteRightHand, whiteLeftHand, blackNamo, blackRightHand, blackLeftHand);


        if (Skill1()) updateOperate.Add(new NamoHealerSkill1(this, this, healMagic));
        if (Skill2()) updateOperate.Add(new NamoHealerSkill2(this, this));
        if (Skill3()) updateOperate.Add(new NamoHealerSkill3(this, this));
        updateOperate.Add(new NamoFindEnemy(this, this));
        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        updateOperate.Add(new NamoNormalAttack(this, this, "Namo_MagicAttack"));
    }
    public void Heal()
    {
        Transform t = transform.parent;
        float a = 11;
        Namo n = null;
        for (int i = 0; i < t.childCount; i++)
        {
            if (t.GetChild(i).gameObject.activeSelf == false)
            {
                continue;
            }
            if ((t.GetChild(i).position - transform.position).magnitude < 1.5f)
            {
                Namo namo = t.GetChild(i).GetComponent<Namo>();
                if (namo.GetHp() / namo.GetHpm() < a)
                {
                    a = namo.GetHp() / namo.GetHpm();
                    n = namo;
                }
            }
        }
        if (n != null)
        {
            GameObject G = SummonAttackObj(healOtherEffect, n.GetMyTransform());
            G.transform.localPosition = Vector3.zero;
            n.GetHeal(n.GetHpm() / 100f * GetSkillFactorSkill2(0));
        }
        PlayHeal();
    }
    public void PlayHeal()
    {
        EventBroadcaster.Broadcast(new PlaySFX(506, transform.position));
    }
    public void CreateAttObj()
    {
        GameObject G = SummonAttackObj(attackObj);
        AttThrowObject att = G.transform.GetComponent<AttThrowObject>();
        att.SetDefault(this, 1, GetMyTeam(), attackObjSprite, transform.position, speed: 3);
        att.meetDestroy = true;
        att.transform.rotation = transform.rotation;
        att.SetStartTrail(Color.yellow);
        att.SetEndTrail(Color.white);
        att.SetHitEffect(hitEffect,true,504);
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
    public void CreateAttObjEffect()
    {
        for (int i = 0; i < 3; i++)
        {
            GameObject G = SummonAttackObj(attackObjExp);
            AttExplodeObject att = G.transform.GetComponent<AttExplodeObject>();
            att.SetDefault(this, 1, GetMyTeam(),  explodeObjSprite, targetPos, speed: 0,persent:GetSkillFactorSkill3(0)*GetSkillDamagePersent(2));
            att.meetDestroy = false;
            att.transform.rotation= transform.rotation;
            att.transform.Rotate(Vector3.forward*(120*i));
            att.transform.Translate(Vector3.up * 0.3f);
            att.SetHitEffect(hitEffect, false, 507);
            att.SetAnimation("ExplodeAnimator");

            AttackObjChain(new AttObjectChainData()
            {
                myNamo = this,
                attObject = att,
                attType = AttType.Explode,
                isInjection = false,
                isCopy = false
            });
        }
    }
}
