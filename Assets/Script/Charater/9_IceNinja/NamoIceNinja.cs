using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NamoIceNinja : Namo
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
    private GameObject SkillEffect;

    [SerializeField]
    private GameObject selfObjAttack;


    public override void Init()
    {
        id = 1009;
        base.Init();
        SetImage(whiteNamo, whiteRightHand, whiteLeftHand, blackNamo, blackRightHand, blackLeftHand);


        SetHandEffect(effect, true);
        //updateOperate.Add(new FighterSkill(this, this, effect));
        if (Skill2()) updateOperate.Add(new NamoIceNinjaSkill2(this, this, CreateMe));
        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        updateOperate.Add(new NamoFindEnemy(this, this));
        updateOperate.Add(new NamoNormalAttack(this, this, "IceAttack"));
        if (Skill1()) updateOperate.Add(new SkillBase(this, this, null, 0, "IceSkill1"));
    }
    public void CreateAttObj()
    {
        if (Skill3())
            CoolSkillReduce(0, GetSkillFactorSkill3(0));

        GameObject G = SummonAttackObj(attackObj);
        AttThrowObject att = G.transform.GetComponent<AttThrowObject>();

        att.SetDefault(this, 0.1f, GetMyTeam(), attackObjSprite, transform.position, speed: 3, persent: 35);
        att.meetDestroy = true;
        att.transform.rotation = transform.rotation;
        att.transform.localScale = Vector3.one;
        att.GetComponent<TrailRenderer>().startColor = Color.blue;
        att.GetComponent<TrailRenderer>().endColor = Color.white;
        att.SetHitEffect(effect, true, 511);
        OnCreateAttObj.OnNext(att);
        EventBroadcaster.Broadcast(new PlaySFX(502, transform.position));

        AttackObjChain(new AttObjectChainData()
        {
            myNamo = this,
            attObject = att,
            attType = AttType.Throw,
            isInjection = false,
            isCopy = false
        });
    }
    public void CreateSkill1AttObj()
    {
        for (int i = 0; i < 12; i++)
        {
            GameObject G = SummonAttackObj(attackObj);
            AttThrowObject att = G.transform.GetComponent<AttThrowObject>();

            att.SetDefault(this, 0.1f, GetMyTeam(), attackObjSprite, transform.position, speed: 3, persent: GetSkillFactorSkill1(0) * GetSkillDamagePersent(0));
            att.meetDestroy = false;
            att.transform.rotation = transform.rotation;
            att.transform.localScale = Vector3.one;
            att.GetComponent<TrailRenderer>().startColor = Color.blue;
            att.GetComponent<TrailRenderer>().endColor = Color.white;
            att.SetLife(i * 2 / (float)60 + 0.5f);
            att.AddEventDead(Dead);
            att.transform.Rotate(0, 0, 30 * i);
            att.SetHitEffect(effect, true, 511);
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
        EventBroadcaster.Broadcast(new PlaySFX(502, transform.position));
    }
    public void Dead(Vector2 attObjPos)
    {
        transform.position = attObjPos;
        Vector3 quaternionToTarget = Quaternion.Euler(0, 0, 1) * (GetTargetPos() - transform.position);
        transform.rotation = Quaternion.LookRotation(forward: Vector3.forward, upwards: quaternionToTarget);
        CreateAttObj2();
        void CreateAttObj2()
        {
            GameObject G = SummonAttackObj(attackObj);
            AttThrowObject att = G.transform.GetComponent<AttThrowObject>();

            att.SetDefault(this, 0.1f, GetMyTeam(), attackObjSprite, transform.position, speed: 3, persent: GetSkillFactorSkill1(0) * GetSkillDamagePersent(0));
            att.meetDestroy = true;
            att.transform.rotation = transform.rotation;
            att.transform.localScale = Vector3.one;
            att.GetComponent<TrailRenderer>().startColor = Color.blue;
            att.GetComponent<TrailRenderer>().endColor = Color.white;
            att.SetHitEffect(effect, true, 504);

            G = SummonAttackObj(SkillEffect);
            G.transform.position = transform.position;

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
    public void CreateMe()
    {
        NemoInfoDatabase.NemoStatData data = GetStatData();
        data.hp /= 2;
        data.speed *= 2;
        data.range = 0;

        Namo namo = StageBinder.namoDeckCreate.Spawn(1009, transform.position + Vector3.right * Random.Range(-0.1f, 0.1f) + Vector3.up * Random.Range(-0.1f, 0.1f) + transform.up * 0.32f
        , data, plusStatData, false, false, true, GetMyTeam());
        namo.GetComponent<NamoIceNinja>().StartCoroutine(namo.GetComponent<NamoIceNinja>().StartDead());
    }

    IEnumerator StartDead()
    {
        yield return new WaitForSeconds(3);
        GetDamage(GetHpm(), 0, 100, this, 100);
        GameObject G = SummonAttackObj(selfObjAttack);
        G.transform.position = GetMyTransform().position;
        G.GetComponent<AttExplodeObject>().SetDefault(this, 5, GetMyTeam(), persent: 200);
        G.GetComponent<AttExplodeObject>().SetAttackDebuf(() => new DebufMoveSpeedBuf(this, 2, -1));

        AttackObjChain(new AttObjectChainData()
        {
            myNamo = this,
            attObject = G.GetComponent<AttObject>(),
            attType = AttType.Explode,
            isInjection = false,
            isCopy = false
        });
    }
}
