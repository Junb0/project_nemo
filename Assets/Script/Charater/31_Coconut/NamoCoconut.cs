using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class NamoCoconut : Namo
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
    private GameObject attackObj;
    [SerializeField]
    private Sprite attackObjSprite;

    [SerializeField]
    private GameObject hitEffect;

    [SerializeField]
    private CoconutRain coconutRain;

    [SerializeField]
    private GameObject CoconutBuffEffect;

    public override void Init()
    {
        id = 1031;
        base.Init();
        SetImage(whiteNamo, whiteRightHand, whiteLeftHand, blackNamo, blackRightHand, blackLeftHand);

        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        if (Skill1()) StartCoroutine(Skill1Buff());
        if (Skill2()) updateOperate.Add(new SkillBase(this, this, null, 1, "CoconutBigAttack"));
        if (Skill3()) updateOperate.Add(new SkillBase(this, this, CreateCoconutRain, 2));
        updateOperate.Add(new NamoFindEnemy(this, this));
        updateOperate.Add(new NamoNormalAttack(this, this, "CoconutAttack"));
    }

    IEnumerator Skill1Buff()
    {
        yield return new WaitForSeconds(0.1f);
        Namo namo = null;
        float distance = 9999f;
        for (int i = 0; i < transform.parent.childCount; i++)
        {
            Transform child = transform.parent.GetChild(i);
            if (child.gameObject.activeSelf && child.TryGetComponent<Namo>(out Namo temp) && temp.GetMyTeam() == GetMyTeam() && temp != this)
            {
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
            namo.StatAdd(new modifierStat()            
            {
                statType = NamoStat.StatType.Damage,
                type = NamoStat.ModifierType.Additive,
                value = GetSkillFactorSkill1(0) / 100f,
                layer = StatLayer.FinalMultiply,
            });
            GameObject G = Instantiate(CoconutBuffEffect, namo.transform);
            G.transform.localPosition = Vector3.zero;
        }
    }

    public void createAttackObj()
    {
        GameObject G = SummonAttackObj(attackObj);
        AttThrowObject att = G.transform.GetComponent<AttThrowObject>();
        AttObject attObject = new AttThrowObjectBuilder().
            SetMyNamo(this).
            SetMyTeam(GetMyTeam()).
            SetPersent(100).
            SetAttObject(att as AttThrowObject).
            SetSpeed(3).
            SetMeetDestroy(true).
            SetSprite(attackObjSprite).
            SetHitEffect(hitEffect, false).
            SetSoundEffect(501).
            SetRotation(transform.rotation).
            SetPosition(transform.position).
            Build();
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
    public void CreateAttackSkill2()
    {
        GameObject G = SummonAttackObj(attackObj);
        AttThrowObject att = G.transform.GetComponent<AttThrowObject>();
        AttObject attObject = new AttThrowObjectBuilder().
            SetMyNamo(this).
            SetMyTeam(GetMyTeam()).
            SetPersent(GetSkillFactorSkill2(0) * GetSkillDamagePersent(1)).
            SetAttObject(att as AttThrowObject).
            SetSpeed(3).
            SetMeetDestroy(false).
            SetSprite(attackObjSprite).
            SetHitEffect(hitEffect, false).
            SetSoundEffect(501).
            SetRotation(transform.rotation).
            SetPosition(transform.position).
            SetScale(Vector2.one * 3).
            Build();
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
    public void CreateCoconutRain()
    {
        GameObject G = BattlePullingManager.InstantiatePulling(coconutRain.gameObject);
        CoconutRain rain = G.GetComponent<CoconutRain>();
        rain.namo = this;
        rain.target = GetTargetNamo().transform;
    }
}

