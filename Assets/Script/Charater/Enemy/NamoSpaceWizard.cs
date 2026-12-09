using System.Collections;
using System.Collections.Generic;

using Unity.VisualScripting;
using UnityEngine;

public class NamoSpaceWizard : EnemyNamo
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
    private GameObject hitEffect;
    [SerializeField]
    private NightLoadAttObj homingAttObj;
    [SerializeField]
    private GameObject portalEffect;

    public override void Init()
    {
        id = 2015;
        base.Init();
        SetImage(whiteNamo, whiteRightHand, whiteLeftHand, blackNamo, blackRightHand, blackLeftHand);

        skillSetCoolTime1 = 12;
        skillSetCoolTime2 = 18;
        skillSetCoolTime3 = 10;

        skill1Factor = new float[3]{100,100,100};
        skill2Factor = new float[3]{100,100,100};
        skill3Factor = new float[3]{100,100,100};

        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));

        updateOperate.Add(new NamoFindEnemy(this, this));
        updateOperate.Add(new NamoNormalAttack(this, this, "SpaceWizardAttack"));
        if(Skill1()) updateOperate.Add(new SkillBase(this, this, Skill1S, 0));
        if(Skill2()) updateOperate.Add(new SkillBase(this, this, Skill2S, 1));
    }

    public GameObject CreateAttackObj()
    {
        GameObject G = SummonAttackObj(attackObj);

        G.transform.position = transform.position;

        AttThrowObject att = G.transform.GetComponent<AttThrowObject>();
        att.SetDefault(this, 0, GetMyTeam(), 100, critical, criticalDamage, statData.ignoreGuard);

        att.SetSpeed(3);
        att.meetDestroy = true;
        G.transform.rotation = transform.rotation;
        att.SetSprite(attackObjSprite);
        att.SetEndTrail(Color.white);
        att.SetStartTrail(Color.blue);
        return G;
    }

    public void Skill1S()
    {
        //차원 균열 : 적 주위에 4개의 차원문을 열어 코스믹 파편을 발사합니다.
        if(GetTargetNamo() == null) return;
        Vector3 targetPos = GetTargetNamo().GetMyTransform().position;

        for(int p = 0; p < 4; p++)
        {
            Vector3 portalPos = targetPos + (Quaternion.Euler(0, 0, p * 90f) * Vector3.up) * 1.2f;

            GameObject portal = SummonAttackObj(portalEffect);
            portal.transform.position = portalPos;

            for(int i = 0; i < 4; i++)
            {
                GameObject G = SummonAttackObj(homingAttObj.gameObject);
                NightLoadAttObj att = G.transform.GetComponent<NightLoadAttObj>();

                att.SetDefault(this, 0f, GetMyTeam(), attackObjSprite, portalPos, speed: 4, persent: GetSkillFactorSkill1(0));
                att.meetDestroy = false;
                att.Lcount = 3;
                att.SetLife(5f);
                if(GetTargetNamo() != null)
                    att.target = GetTargetNamo().GetMyTransform();
                att.team = GetMyTransform().parent;
                att.transform.rotation = transform.rotation;
                att.transform.Rotate(0, 0, (360f / 4f) * i);
                att.GetComponent<TrailRenderer>().startColor = Color.blue;
                att.GetComponent<TrailRenderer>().endColor = Color.clear;
                att.SetSprite(attackObjSprite);
                att.SetHitEffect(effect, false, 526);
            }
        }
    }

    public void Skill2S()
    {
        //은하 낙하 : 적 위치 상공에서 관통하지 않는 코스믹 유성들이 쏟아집니다.
        Vector3 targetPos = transform.position;
        if(GetTargetNamo() != null)
            targetPos = GetTargetNamo().GetMyTransform().position;

        GameObject portal = SummonAttackObj(portalEffect);
        portal.transform.position = targetPos;

        int count = 6;
        for(int i = 0; i < count; i++)
        {
            Vector3 spawnPos = targetPos + Vector3.up * 4f + Vector3.right * ((i - (count - 1) / 2f) * 0.5f);

            GameObject G = SummonAttackObj(attackObj);
            G.transform.position = spawnPos;
            G.transform.rotation = Quaternion.Euler(0, 0, 180);

            AttThrowObject att = G.transform.GetComponent<AttThrowObject>();
            att.SetDefault(this, 15, GetMyTeam(), GetSkillFactorSkill2(0), critical, criticalDamage, statData.ignoreGuard);

            att.SetSpeed(6);
            att.meetDestroy = true;
            att.SetAttackDebuf(() => new DebufMoveSpeedBuf(this, 2f, -1f));
            att.SetSprite(attackObjSprite);
            att.SetEndTrail(Color.white);
            att.SetStartTrail(Color.blue);
        }
    }
}
