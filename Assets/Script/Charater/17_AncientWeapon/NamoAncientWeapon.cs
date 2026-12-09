using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NamoAncientWeapon : Namo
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
    [SerializeField] private GameObject missileObj;
    [SerializeField] private GameObject missileEffect;
    [SerializeField]
    private GameObject LazerAttackObj;


    private float spin;
    private Vector2 targetSpinPos;
    public override void Init()
    {
        id = 1017;
        spin = 0f;
        base.Init();
        SetImage(whiteNamo, whiteRightHand, whiteLeftHand, blackNamo, blackRightHand, blackLeftHand);


        l_hand.GetChild(0).GetComponent<AttHandObject>().HandInit(this);
        r_hand.GetChild(0).GetComponent<AttHandObject>().HandInit(this);

        SetHandEffect(effect, true,512);
        l_hand.GetChild(0).GetComponent<AttHandObject>().SetHitEffect   (effect,true);
        r_hand.GetChild(0).GetComponent<AttHandObject>().SetHitEffect   (effect,true);
        //updateOperate.Add(new FighterSkill(this, this, effect));
        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        updateOperate.Add(new NamoFindEnemy(this, this));
        updateOperate.Add(new NamoNormalAttack(this, this, "NamoAncientWeaponAttack"));

        if(Skill1()) updateOperate.Add(new SkillBase(this, this, null, 0,animation:"NamoAncientWeaponSkill1"));
        //if(Skill1()) updateOperate.Add(new SkillBase(this, this, null, 12,0,animation:"NamoPsychicSkill1"));
        if(Skill2()) updateOperate.Add(new SkillBase(this, this, CreateMissile, 1,addDis:0.7f));
        if(Skill3()) updateOperate.Add(new SkillBase(this, this, null, 2,animation:"NamoAncientWeaponSkill3"));
    }
    public void BaseHand()
    {
        //l_hand와 r_hand의 값을 초기화
        l_hand.GetChild(0).GetComponent<AttHandObject>().SetPersent(100);
        l_hand.GetChild(0).GetComponent<AttHandObject>().SetKnockBackPower(0);
        r_hand.GetChild(0).GetComponent<AttHandObject>().SetPersent(100);
        r_hand.GetChild(0).GetComponent<AttHandObject>().SetKnockBackPower(0);
    }
    public void Spin()
    {
        l_hand.GetChild(0).GetComponent<AttHandObject>().SetPersent(GetSkillFactorSkill1(0)*(float)GetSkillDamagePersent(0));
        l_hand.GetChild(0).GetComponent<AttHandObject>().SetKnockBackPower(2);
        r_hand.GetChild(0).GetComponent<AttHandObject>().SetPersent(GetSkillFactorSkill1(0)*(float)GetSkillDamagePersent(0));
        r_hand.GetChild(0).GetComponent<AttHandObject>().SetKnockBackPower(2);
        spin = 1f;
        targetSpinPos = transform.position + transform.up*3.5f;
        StartCoroutine(SpinMove());
    }
    IEnumerator SpinMove()
    {
        float time = 0f;
        Vector2 startPos = transform.position;
        while(time<1f)
        {
            time += Time.deltaTime;
            transform.position = Vector2.Lerp(startPos,targetSpinPos, time);
            MapCheck();

            yield return null;
        }
    }
    private void MapCheck()
    {
        
        Vector3 pos = GetMyTransform().position;
        if(NamoOutLine.outLeft > pos.x - GetSize()*0.16f) pos.x = NamoOutLine.outLeft + GetSize()*0.16f;
        if(NamoOutLine.outRight < pos.x + GetSize()*0.16f) pos.x = NamoOutLine.outRight - GetSize()*0.16f;
        if(NamoOutLine.outBottom > pos.y - GetSize()*0.16f) pos.y = NamoOutLine.outBottom + GetSize()*0.16f;
        if(NamoOutLine.outTop < pos.y + GetSize()*0.16f && pos.y < 500) pos.y = NamoOutLine.outTop - GetSize()*0.16f;
        transform.position = pos;
    }
    public void CreateDefaultAttack()
    {
        Vector2[] pos = {new Vector2(-0.4f,0.7f),new Vector2(0.4f,0.7f)};
        for(int i=0;i<2;i++)
        {
        GameObject G = SummonAttackObj(attackObj);
        AttObject att = G.GetComponent<AttObject>();
        AttObject attObject = new AttThrowObjectBuilder().
        SetMyNamo(this).
        SetMyTeam(GetMyTeam()).
        SetPersent(100).
        SetAttObject(att).
        SetAttType(AttType.Melee).
        SetSpeed(0).
        SetMeetDestroy(false).
        SetSize((Vector2.right * 1.1f + Vector2.up * 1f) * GetSize()).
        SetOffset(pos[i] * GetSize()).
        SetHitEffect(effect, true).
        SetSoundEffect(512).
        SetKnockPower(0).
        SetPosition(transform.position).
        SetRotation(this.transform.rotation).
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
    }

    public void CreateSkill1Attack()
    {
        GameObject G = SummonAttackObj(attackObj);
        AttObject att = G.GetComponent<AttObject>();
        AttObject attObject = new AttThrowObjectBuilder().
        SetMyNamo(this).
        SetMyTeam(GetMyTeam()).
        SetPersent(GetSkillFactorSkill1(0)*(float)GetSkillDamagePersent(0)).
        SetAttObject(att).
        SetAttType(AttType.Melee).
        SetSpeed(0).
        SetMeetDestroy(false).
        SetSize((Vector2.right * 2.5f + Vector2.up * 2.5f) * GetSize()).
        SetOffset(transform.position * GetSize()).
        SetHitEffect(effect, true).
        SetSoundEffect(512).
        SetKnockPower(2).
        SetPosition(transform.position).
        SetRotation(this.transform.rotation).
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
    public override void Update() {
        base.Update();
        if(spin > 0f)
        {
            spin -= Time.deltaTime;
            transform.Rotate(0,0,Time.deltaTime*720*spin*2.3f);
        }
    }
    public void CreateMissile()
    {

        for(int i=0;i<16;i++)
        {
        GameObject G = SummonAttackObj(missileObj);
        NightLoadAttObj att = G.transform.GetComponent<NightLoadAttObj>();

        if(i<8)
        att.SetDefault(this, 0f, GetMyTeam(), null, transform.position, speed: 2,persent:GetSkillFactorSkill2(0)*GetSkillDamagePersent(1));
        else
        att.SetDefault(this, 0f, GetMyTeam(),  null, transform.position, speed: 4,persent:GetSkillFactorSkill2(0)*GetSkillDamagePersent(1));

        att.target = GetTargetNamo().GetMyTransform();
        att.team = GetMyTransform().parent;

        att.meetDestroy = true;
        att.SetLife(3f);
        att.transform.rotation = transform.rotation;
        att.transform.Rotate(0,0,i%8*15 - 55f);
        att.GetComponent<TrailRenderer>().startColor = Color.red;
        att.GetComponent<TrailRenderer>().endColor = Color.clear;
        att.SetHitEffect(effect,false,512);

        G = SummonAttackObj(missileEffect);
        G.GetComponent<EffectPosTarget>().target = att.transform;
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
    public void CreateLazer()
    {
        
        AddState(new SleepBuf(this,3));
        GameObject G = SummonAttackObj(LazerAttackObj);
        AttThrowObject att = G.transform.GetComponent<AttThrowObject>();

        att.SetDefault(this, 3f, GetMyTeam(), null, transform.position, speed: 0,persent:GetSkillFactorSkill3(0)*GetSkillDamagePersent(2));

        att.meetDestroy = false;
        att.SetLife(5f);
        att.SetHitEffect(effect,true,512);
        att.transform.rotation = transform.rotation;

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