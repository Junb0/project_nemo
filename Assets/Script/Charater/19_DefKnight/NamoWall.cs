using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NamoWall : Namo
{
    [SerializeField]
    private Sprite whiteNamo;
    [SerializeField]
    private Sprite blackNamo;
    [SerializeField]
    private Sprite whiteLeftHand;
    [SerializeField]
    private Sprite blackLeftHand;
    [SerializeField]
    private Sprite whiteRightHand;
    [SerializeField]
    private Sprite blackRightHand;
    [SerializeField]
    private GameObject effect;
    [SerializeField]
    private GameObject attackObj;

    [SerializeField]
    private GameObject hitEffect;
    [SerializeField]
    private Sprite icon;

    private float life = 5;
    public void SetLife(float life)
    {
        this.life = life;
    }
    public override void Init()
    {
        base.Init();
        SetImage(whiteNamo, whiteRightHand, whiteLeftHand, blackNamo, blackRightHand, blackLeftHand);

        life = 5;
        //fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        //if (Skill2()) updateOperate.Add(new BowSpeedSkill(this, this, effect));
        //if (Skill3()) updateOperate.Add(new SkillBase(this, this, null, 12,2,animation:"NamoNobleManSkill3"));
        //if (Skill1()) updateOperate.Add(new SkillBase(this, this, null, 10,0,animation:"NamoNobleManSkill1"));
        //if (Skill1()) takeDamageOperate.Add(new SkillBase(this, this, SelfBuf, 16,0,addDis:30));
        updateOperate.Add(new NamoFindEnemy(this, this));
        updateOperate.Add(new NamoNormalAttack(this, this, "Namo_Punch"));
    }

    protected override void NamoPush(Transform other)
    {
        Namo namo = other.GetComponent<Namo>();
        namo.SetXspeed(0);
        namo.SetYspeed(0);
    }
    public override void AddInitUpdateOperate()
    {
        StatAdd(new modifierStat()            
        {
            statType = NamoStat.StatType.TimeScale,
            type = NamoStat.ModifierType.Override,
            value = 0,
            layer = StatLayer.Base,
        });
        GetMyLeftHand().GetComponent<SpriteRenderer>().color = new Color(0f, 0f, 0f, 0f);
        GetMyRightHand().GetComponent<SpriteRenderer>().color = new Color(0f, 0f, 0f, 0f);
    }
    public override void Update()
    {
        life -= Time.deltaTime;
        if (life <= 0)
        {
            SetDie();
        }
    }
}
