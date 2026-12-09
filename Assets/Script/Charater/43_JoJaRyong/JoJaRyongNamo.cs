using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;

public class JoJaRyongNamo : Namo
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

    private float plusSkillPower = 1;

    public override void Init()
    {
        id = 1043;
        base.Init();
        plusSkillPower = 1;
        SetImage(whiteNamo, whiteRightHand, whiteLeftHand, blackNamo, blackRightHand, blackLeftHand);


        if (Skill1()) updateOperate.Add(new SkillBase(this,this, null, 0, "JoJaRyongAttackSkill"));
        if(Skill2())
        {
            if(NormalStageSystem.IsStage())
            {
                Invoke("OnSkill2", 0.1f);
            }
        }
        if(Skill3())
        {
            float stat = NemoStageStatGetter.GetStat(StatType.Damage)+NemoStageStatGetter.GetStat(StatType.Hp);
            if(stat >= 2000)
            {
                plusSkillPower = 2.5f;
            }
            else if(stat >= 1300)
            {
                plusSkillPower = 2f;
            }
            else if(stat >= 600)
            {
                plusSkillPower = 1.5f;
            }
        }
        //if (Skill2()) takeDamageOperate.Add(new SkillBase(this,this, OnSkill2,1,addDis:30));
        //if (Skill3()) updateOperate.Add(new SkillBase(this, this, null, 2,"GodPunch Lazer",addDis:15));

        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        updateOperate.Add(new NamoFindEnemy(this, this));
        updateOperate.Add(new NamoNormalAttack(this, this, "JoJaRyongAttack"));
    }
    public void OnSkill2()
    {
        if(deckPos < 0) return;
        
                int count = NemoStageStatGetter.GetArtifactCount(deckPos);
                Debug.Log("Artifact Count : " + count);
                if(count>0)
                if(count>3)count = 3;
                StatAdd(new modifierStat()            
                {
                    statType = NamoStat.StatType.Hp,
                    type = NamoStat.ModifierType.Additive,
                    value = 0.3f*count,
                    layer = StatLayer.FinalMultiply,
                });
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
            attObject = attObject,
            attType = AttType.Melee,
            isInjection = false,
            isCopy = false
        });
    }
    public void AttackSkill()
    {
        GameObject G = SummonAttackObj(attackObj);
        AttObject att = G.GetComponent<AttObject>();
        AttObject attObject = new AttThrowObjectBuilder().
        SetMyNamo(this).
        SetMyTeam(GetMyTeam()).
        SetAttType(AttType.Melee).
        SetPersent(GetSkillFactorSkill1(0)*GetSkillDamagePersent(0)*plusSkillPower).
        SetAttObject(att).
        SetSpeed(0).
        SetHpDrain(50).
        SetMeetDestroy(false).
        SetSize(Vector2.one * 2.2f  * GetSize()).
        SetHitEffect(effect, false).
        SetSoundEffect(501).
        SetPosition(transform.position).
        SetLife(0.3f).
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
}
