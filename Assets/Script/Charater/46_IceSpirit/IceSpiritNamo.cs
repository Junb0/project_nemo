using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;

public class IceSpiritNamo : Namo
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
    private GameObject iceArea;
    private bool isSkill1Active = false;
    public override void Init()
    {
        isSkill1Active = false;
        id = 1046;
        base.Init();
        SetImage(whiteNamo, whiteRightHand, whiteLeftHand, blackNamo, blackRightHand, blackLeftHand);


        if (Skill1()) updateOperate.Add(new SkillBase(this,this, OnSkill1, 0));
        if (Skill2())
        {
            OnHitDamage.Subscribe((data) =>
            {
                    OnSkill2(data);
            }).AddTo(this);
        }
        if (Skill3()) updateOperate.Add(new SkillBase(this, this, OnSkill3, 2));

        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        updateOperate.Add(new NamoFindEnemy(this, this));
        updateOperate.Add(new NamoNormalAttack(this, this, "IceSpiritAttack"));
    }
    public void OnSkill1()
    {
        iceArea = SummonAttackObj(iceArea);
        AttExplodeObject att = iceArea.transform.GetComponent<AttExplodeObject>();
        iceArea.gameObject.SetActive(true);

        att.SetDefault(this, 0, GetMyTeam(),  null, transform.position, speed: 0, persent: 0,life: 3);
        att.meetDestroy = false;
        att.transform.rotation = transform.rotation;

		att.SetAttackDebuf(() => new TimeScaleBuff(this, 0.5f, 0));
		att.SetAnimation("BlackHole");
        att.SetSoundEffect(530);

        AddState(new TimeScaleBuff(this, 3f, 0));
        AddState(new DefBuf(this, 3f, 100));
    }
    public override void Update() {
        base.Update();
        if (!isSkill1Active && GetHp() / GetHpm() < 0.2f)
        {
            isSkill1Active = true;
            OnSkill1();
        }
    }
    public void OnSkill2((Namo attacker, float damage) data)
    {
        if(data.attacker.GetMyTeam() == GetMyTeam()) return;
        if(Vector2.Distance(data.attacker.GetMyTransform().position, transform.position) < 1f) return;
        if(!IsSkill(1)) return;
        UseSkill(1);
        
        StartCoroutine(Skill2Delay(data.attacker));
    }
    public IEnumerator Skill2Delay(Namo target)
    {
        for(int i=0;i<10;i++)
        {
            
        GameObject G = SummonAttackObj(attackObj);
        AttThrowObject att = G.transform.GetComponent<AttThrowObject>();

        att.SetDefault(this, 7, GetMyTeam(), attackObjSprite, transform.position, speed: 3,persent: GetSkillFactorSkill2(0));
        att.meetDestroy = true;
        att.SetLife(3f);
        
        Transform target_ = target.GetMyTransform();


        G.transform.position = transform.position;
        Vector3 quaternionToTarget = Quaternion.Euler(0, 0, 1) * (target_.position - G.transform.position);
        Quaternion targetRotation = Quaternion.LookRotation(forward: Vector3.forward, upwards: quaternionToTarget);
        att.transform.rotation = targetRotation;
        att.GetComponent<NamoIceSpiritKnockBack>().target = target_.GetComponent<Namo>();
        att.SetSoundEffect(506);
        att.GetComponent<TrailRenderer>().startColor = Color.blue;
        att.GetComponent<TrailRenderer>().endColor = Color.white;

        AttackObjChain(new AttObjectChainData()
        {
            myNamo = this,
            attObject = att,
            attType = AttType.Throw,
            isInjection = false,
            isCopy = false
        });
        yield return new WaitForSeconds(0.1f);
        }
    }
    public void OnSkill3()
    {
        transform.position = targetPos;
        for (int i = 0; i < 3; i++)
        {

            NemoInfoDatabase.NemoStatData s = statData;
            s.damage = 0;
            s.hp = statData.hp * GetSkillFactorSkill3(0) / 100;
            Namo namo = StageBinder.namoDeckCreate.Spawn(1046, transform.position + transform.right * (i * 0.32f - 0.32f) + transform.up * 0.4f, s, plusStatData, false, false, false, GetMyTeam());
            namo.transform.rotation = transform.rotation;
            namo.SetParent(3, this);
        }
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
}
