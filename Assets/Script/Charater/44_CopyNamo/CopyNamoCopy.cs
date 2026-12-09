using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class CopyNamoCopy : Namo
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

    public Namo originalNamo;
    private float life = 10;

    public override void Init()
    {
        id = 1044;
        base.Init();
        SetImage(whiteNamo, whiteRightHand, whiteLeftHand, blackNamo, blackRightHand, blackLeftHand);

        if (GetMyTeam() == Team.Black)
            SetHandEffect(effecthitblack, true, 525);
        else SetHandEffect(effecthit, true, 525);
        //if (Skill1()) updateOperate.Add(new SkillBase(this, this, null, 0,"CopyNamoSkill1"));
        //if (Skill2()) updateOperate.Add(new SkillBase(this, this, OnSkill2, 1));
        //if (Skill3()) updateOperate.Add(new SkillBase(this, this, OnSkill3,2));

        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        updateOperate.Add(new NamoFindEnemy(this, this));
        updateOperate.Add(new NamoNormalAttack(this, this, "CopyNamoAttack"));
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
        SetHitEffect(effect, false).
        SetSoundEffect(525).
        SetRotation(transform.rotation).
        SetPosition(transform.position).
        Build();
        OnCreateAttObj.OnNext(att);
    }
    public void SetOriginalNamo(Namo namo)
    {
        originalNamo = namo;
        life = 10f;
        hp = namo.GetHp();
        UpdateHpBar();
    }

    public override void Update()
    {
        base.Update();
        if(life >= 0)
        {
            life -= Time.deltaTime;
        }
        else
        {
            if(originalNamo != null && originalNamo.gameObject.activeSelf)
            {
                if(originalNamo.GetHp() < GetHp())
                {
                    originalNamo.GetHeal(GetHp() - originalNamo.GetHp());
                    originalNamo.transform.position = transform.position;
                }
            }
            SetDie();
            life = 1000;
        }
    }
}

