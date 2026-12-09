using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NamoKingWatermelon : EnemyNamo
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
    private GameObject effectblack;
    [SerializeField]
    private GameObject explodeObj;
    [SerializeField]
    private GameObject DeadObj;

    [SerializeField]
    private GameObject namoSlime;
    [SerializeField]
    private GameObject attackObj;

    [SerializeField]
    private Sprite slow;
    public override void Init()
    {
        id = 3005;
        base.Init();
        SetImage(whiteNamo, whiteRightHand, whiteLeftHand, blackNamo, blackRightHand, blackLeftHand);
        skillSetCoolTime1 = 999999;
        skillSetCoolTime2 = 10;
        skillSetCoolTime3 = 10;
        
        skill1Factor = new float[3]{100,100,100};
        skill2Factor = new float[3]{100,100,100};
        skill3Factor = new float[3]{100,100,100};

        if (GetMyTeam() == Team.White)SetHandEffect(effect, true);
        else SetHandEffect(effectblack, true);
        //updateOperate.Add(new FighterSkill(this, this, effect));
        //updateOperate.Add(new FighterSkill2(this, this));

        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        updateOperate.Add(new NamoNormalAttack(this, this, "Namo_Punch"));
        updateOperate.Add(new NamoFindEnemy(this, this));
        if(Skill1())updateOperate.Add(new SkillBase(this, this,CreateMe,0,addDis:0.5f));
        if(Skill2())updateOperate.Add(new SkillBase(this, this,StartTeleport,1));
    }
        public void BaseHandAttack()
    {
        GameObject G = SummonAttackObj(attackObj);
        AttObject att = G.GetComponent<AttObject>();
        AttObject attObject = new AttThrowObjectBuilder().
        SetMyNamo(this).
        SetMyTeam(GetMyTeam()).
        SetPersent(100).
        SetAttObject(att).
        SetSpeed(0).
        SetMeetDestroy(false).
        SetSize(Vector2.one * 0.16f * GetSize()).
        SetHitEffect(effect, false).
        SetSoundEffect(501).
        SetPosition(GetMyRightHand().position).
        SetLife(0.1f).
        Build();
    }
    public void CreateMe()
    {
        for (int i = 0; i < 25; i++)
        {


            NemoInfoDatabase.NemoStatData data = GetStatData();
            data.hp *= 0.1f;
            data.damage *= 0.1f;
            data.size = 1;

            Namo namo = StageBinder.namoDeckCreate.Spawn(1008, transform.position + Vector3.up * Random.Range(-0.1f, 0.1f) + Vector3.right * Random.Range(-0.1f, 0.1f),
            data, NemoStageStatGetter.GetNull(), false, false, false, Team.Black);
        }
    }
    public void StartTeleport()
    {
        StartCoroutine(Teleport());
    }
    IEnumerator Teleport()
    {
        while(true)
        {
            if(transform.localScale.x >= 0.1f)
            {
                transform.localScale = transform.localScale - new Vector3(2, 2, 2)*GetSize()*Time.deltaTime;
            }
            else break;
            yield return new WaitForEndOfFrame();
        }
        transform.position = new Vector3(Random.Range(-2, 2), Random.Range(-2, 2), 0);
        while(true)
        {
            if(transform.localScale.x < 1*GetSize())
            {
                transform.localScale = transform.localScale + new Vector3(2, 2, 2)*GetSize()*Time.deltaTime;
            }
            else 
            {
                transform.localScale = new Vector3(1, 1, 1) * GetSize();
                break;
            }
            yield return new WaitForEndOfFrame();
        }
    }

}
