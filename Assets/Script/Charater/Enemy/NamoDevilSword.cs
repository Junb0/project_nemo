using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NamoDevilSword  : EnemyNamo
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
    private ParticleSystem[] partEffect;
    [SerializeField]
    
    private GameObject attackObjExplode;
    [SerializeField]
    private ParticleSystem guardEffect;

    public override void Init()
    {
        id = 2004;
        base.Init();
        SetImage(whiteNamo, whiteRightHand, whiteLeftHand, blackNamo, blackRightHand, blackLeftHand);

        skillSetCoolTime1 = 16;
        skillSetCoolTime2 = 4;
        skillSetCoolTime3 = 10;
        
        skill1Factor = new float[3]{100,100,100};
        skill2Factor = new float[3]{100,100,100};
        skill3Factor = new float[3]{100,100,100};

        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        //updateOperate.Add(new SkillBase(this, this, null,  0, animation: "NamoAncientWeaponSkill1"));

        updateOperate.Add(new NamoFindEnemy(this, this));
        updateOperate.Add(new NamoNormalAttack(this, this,"DevilSwordAttack"));
        Debug.Log("NamoBlueDuelSword Init" + Skill2());
        if(Skill1()) updateOperate.Add(new SkillBase(this, this, null, 0,animation:"DevilSwordAttackSuper"));
        if(Skill2()) hitEnemyOperate.Add(new SkillBase(this, this,Heal, 1));
    }

    public void StartSwordEffect()
    {
        foreach (ParticleSystem ps in partEffect)
        {
            ps.Play();
        }
    }
    public void Heal()
    {
        GetHeal(GetHpm() * 0.01f);
    }
    public void StartSuperAttack()
    {
        StartCoroutine(superAttack());
    }
    IEnumerator superAttack()
    {
        Quaternion q = transform.rotation;
        Namo target = GetTargetNamo();
        int count = 0;
        while (true)
        {
            target.GetMyTransform().position = transform.position + transform.up.normalized;
            transform.rotation = q;
            xSpeed = transform.up.x*3;
            ySpeed = transform.up.y*3;
            count++;
            yield return new WaitForEndOfFrame();
            if (count > 120) break;
        }
         StartTeleport();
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
