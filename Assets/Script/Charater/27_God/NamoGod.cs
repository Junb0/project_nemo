using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NamoGod : Namo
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
    [SerializeField] private Sprite godAreaSprite;

    [SerializeField] private Sprite AttackupSprite;
    [SerializeField] private Sprite AttackDownSprite;


    private AttackGodArea godArea;
    public override void Init()
    {
        id = 1027;
        base.Init();
        SetImage(whiteNamo, whiteRightHand, whiteLeftHand, blackNamo, blackRightHand, blackLeftHand);

        godArea = GetMyTransform().GetChild(5).GetComponent<AttackGodArea>();
        godArea.SetInit(this, AttackupSprite, AttackDownSprite);

        SetHandEffect(effect, true);
        //updateOperate.Add(new FighterSkill(this, this, effect));
        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        updateOperate.Add(new NamoFindEnemy(this, this));
        updateOperate.Add(new NamoNormalAttack(this, this, "Namo_MagicAttack"));
        //if(Skill1()) updateOperate.Add(new SkillBase(this, this, null, 10,0,animation:"NamoInFernoSkill1"));
        //if(Skill1()) updateOperate.Add(new SkillBase(this, this, null, 12,0,animation:"NamoPsychicSkill1"));
        if(Skill2()) updateOperate.Add(new skill2(this, this, godArea));
        if(Skill3()) updateOperate.Add(new skill3(this, this, godArea));
        //if(Skill3()) updateOperate.Add(new SkillBase(this, this, CreateDefObj, 15,2));
    }
    public void CreateAttObj()
    {
        GameObject G = SummonAttackObj(attackObj);
        G.transform.position = targetPos;
        AttThrowObject att = G.transform.GetComponent<AttThrowObject>();
        att.SetDefault(this, 0, GetMyTeam(),  50, critical, criticalDamage,  statData.ignoreGuard);

        att.SetSpeed(0);
        att.meetDestroy = false;
        att.transform.Rotate(Vector3.forward*Random.Range(0,360));
        att.SetSprite(attackObjSprite);
        //att.SetHitEffect(hitEffect);
        att.SetHitEffect(effect,false,507);

        AttackObjChain(new AttObjectChainData()
        {
            myNamo = this,
            attObject = att,
            attType = AttType.Throw,
            isInjection = false,
            isCopy = false
        });

    }
    public class skill2 : SkillBase
    {
        AttackGodArea godArea;
    public skill2(IComponent component, Namo namo, AttackGodArea god) : base(component, namo, null)
    {
        godArea = god;
    }
    public override void Operate()
    {
        if (godArea.mode == 0 && namo.IsSkill(1) &&namo.GetTargetDis(addDis) )
        {
            godArea.SetAttackUpMode();
            namo.UseSkill(1);
        }
    }

}
    public class skill3 : SkillBase
    {
        AttackGodArea godArea;
    public skill3(IComponent component, Namo namo, AttackGodArea god) : base(component, namo, null)
    {
        godArea = god;
    }
    public override void Operate()
    {
        if (godArea.mode == 0 && namo.IsSkill(2) && namo.GetTargetDis(addDis))
        {
            godArea.SetAttackDownMode();
            namo.UseSkill(2);
        }
    }

}

}