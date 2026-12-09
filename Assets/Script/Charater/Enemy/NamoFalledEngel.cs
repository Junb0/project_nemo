using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
public class NamoFalledEngel   : EnemyNamo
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
    private GameObject partEffect;

    private int statId = -1;    

    public override void Init()
    {
        id = 2005;
        base.Init();
        SetImage(whiteNamo, whiteRightHand, whiteLeftHand, blackNamo, blackRightHand, blackLeftHand);

        skillSetCoolTime1 = 7;
        skillSetCoolTime2 = 16;
        skillSetCoolTime3 = 10;
        
        skill1Factor = new float[3]{100,100,100};
        skill2Factor = new float[3]{100,100,100};
        skill3Factor = new float[3]{100,100,100};

        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        //updateOperate.Add(new SkillBase(this, this, null,  0, animation: "NamoAncientWeaponSkill1"));

        updateOperate.Add(new NamoFindEnemy(this, this));
        updateOperate.Add(new NamoNormalAttack(this, this,"FalledEngelAttack"));

        if(Skill1())GetMyRightHand().GetComponent<AttHandObject>().hitNamo.Subscribe(n =>
        {
            n.StartCoroutine(Teleport(n));
        });
        //if(Skill1()) updateOperate.Add(new SkillBase(this, this, null, 0,animation:"DevilSwordAttackSuper"));
        if(Skill2()) updateOperate.Add(new SkillBase(this, this,null, 1,animation:"FalledEngelExplode",addDis:1.2f));
    }

private Namo targetTemp;

public void Effect()
{
    statId = StatAdd(new modifierStat()            
    {
        statType = NamoStat.StatType.MoveSpeed,
        type = NamoStat.ModifierType.Override,
        value = 0,
        layer = StatLayer.Base,
    });
    targetTemp = GetTargetNamo().GetMyTransform().GetComponent<Namo>();
    GetTargetNamo().SetXspeed(transform.up.x*40);
    GetTargetNamo().SetYspeed(transform.up.y*40);
    targetTemp.AddState(new SleepBuf(targetTemp,3));
    StartCoroutine(FalledEngelAttack());
}
IEnumerator FalledEngelAttack()
{
    yield return new WaitForSeconds(0.5f);
    StatRemove(statId, NamoStat.StatType.MoveSpeed);
    GameObject G = SummonAttackObj(partEffect);
    G.transform.localScale = Vector3.one * targetTemp.GetSize();
    G.transform.position = targetTemp.GetMyTransform().position;
    G.GetComponent<ParticleSystem>().Play();
    G.transform.GetChild(0).GetComponent<ParticleSystem>().Play();

    yield return new WaitForSeconds(0.4f);
    if (targetTemp != null && targetTemp.gameObject.activeInHierarchy)
        targetTemp.GetDamage(GetAttDamage(),100,2,this,30);
    yield return new WaitForSeconds(0.4f);
    if (targetTemp != null && targetTemp.gameObject.activeInHierarchy)
        targetTemp.GetDamage(GetAttDamage(),100,2,this,30);
    yield return new WaitForSeconds(0.4f);
    if (targetTemp != null && targetTemp.gameObject.activeInHierarchy)
        targetTemp.GetDamage(GetAttDamage(),100,2,this,30);
    yield return new WaitForSeconds(0.4f);
    if (targetTemp != null && targetTemp.gameObject.activeInHierarchy)
        targetTemp.GetDamage(GetAttDamage(),100,2,this,30);
    yield return new WaitForSeconds(0.4f);
    if (targetTemp != null && targetTemp.gameObject.activeInHierarchy)
        targetTemp.GetDamage(GetAttDamage(),100,2,this,150);
}
IEnumerator Teleport(Namo target)
{
    while(true)
    {
        if(target.transform.localScale.x >= 0.1f)
        {
            target.transform.localScale -= Vector3.one * 2 * target.GetSize() * Time.deltaTime;
        }
        else break;
        yield return new WaitForEndOfFrame();
    }
    target.transform.position = new Vector3(Random.Range(-2, 2), Random.Range(-2, 2), 0);
    while(true)
    {
        if(target.transform.localScale.x < 1 * target.GetSize())
        {
            target.transform.localScale += Vector3.one * 2 * target.GetSize() * Time.deltaTime;
        }
        else 
        {
            target.transform.localScale = Vector3.one * target.GetSize();
            break;
        }
        yield return new WaitForEndOfFrame();
    }
}


}
