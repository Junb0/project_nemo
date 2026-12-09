using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;

public class TraitSuperKingdom : TraitList
{
    public static float finalDamageMultiplier = 0;
    public static float finalDamageMultiplierMax = 0;
    Coroutine coroutine;
    GameObject attobj;
    Sprite attackObjSprite;
    Sprite attackObjLazer;
    float damage;
    NamoDeckCreate namoDeckCreateManager;
    List<Namo> summonedNamoList = new List<Namo>();

    private int arrowCount = 0;
    public TraitSuperKingdom(TraitListInput input)
    {
        level = 0;
        maxLevel = input.maxLevel;
        attackObjSprite = AddressableLoader.Load<Sprite>("Namo/Sprite/1003/MagicBall");
        attobj = AddressableLoader.Load<GameObject>("Nemo/AttackObj/ExplodeObj");
        attackObjLazer = AddressableLoader.Load<Sprite>("Sprite/Trait/KingdomAttack");
        namoDeckCreateManager = StageBinder.namoDeckCreate;

    }
    public IEnumerator KingdomArrowCoroutine()
    {
        ArtifactInfoDB artiDB = DatabaseCenter.Get<ArtifactInfoDB>();
        while (true)
        {
            Transform t = StageBinder.namoDeckCreate.transform;
            t = t.Find("DamageEffect").Find("NemoList").Find("Black");
            Transform t2 = GetRandomTransform(t);
            if(t2 == null)
            {
                yield return new WaitForSeconds(1f);
                continue;
            }
            NamoDeckCreate namoDeckCreate = StageBinder.namoDeckCreate;
            if(level >= 6)
            {
                damage = namoDeckCreate.GetUnitAllDamage() * 0.03f * damageMultiplier * (1+level*0.1f);
            }
            else
            {
                damage = namoDeckCreate.GetUnitAllDamage() * 0.03f * damageMultiplier;
            }
            float highDamage = namoDeckCreate.GetMaxUnitDamage();

            int countUp = level * 4;
            int count = countUp;
            //일반 화살
            for(int k=0;k<20+count*3;k++)
            {
                arrowCount++;
                if(arrowCount >= 10 && level >= 2)
                {
                    CreateExplodeArrow(highDamage/2);
                    arrowCount = 0;
                }
                    CreateArrow(damage,"Trait/Temp/KingdomHealArrow");
                yield return new WaitForSeconds(0.05f);
            }

            {

            }
            yield return new WaitForSeconds(8f -((countUp) + 20) * 0.05f);
        }
    }
    public AttThrowObject CreateExplodeArrow(float damage)
    {
        AttThrowObject att = CreateArrow(damage*2f, "Trait/Temp/KingdomArrowBlue");
        att.AddEventDead(CreateExplodeObj);
        att.SetStartTrail(Color.blue);
        att.SetEndTrail(Color.blue);
        return att;
    }
    public AttThrowObject CreateArrow(float damage,string name)
    {
        GameObject G = BattlePullingManager.InstantiatePulling(AddressableLoader.Load<GameObject>(name));
        G.transform.position = Vector2.down*2;
        AttThrowObject att = G.GetComponent<AttThrowObject>();
        if(att is ILevel levelAtt)
        {
            levelAtt.SetLevel(level);
        }

        Sprite sprite = att.GetComponent<SpriteRenderer>().sprite;


        Transform t = StageBinder.namoDeckCreate.transform;
        t = t.Find("DamageEffect").Find("NemoList").Find("Black");

        EventBroadcaster.Broadcast(new PlaySFX(502, t.position));

        //t안의 자식중 랜덤한 객체를 쳐다보도록 구현하시오(활성화 되있는 오브젝트 안에서만)

        Vector2 pos = Vector2.zero;
        if(GetRandomTransform(t) != null)pos = GetRandomTransform(t).position;

        int critical = 0;
        float tempCri = 0;
        if(level >= 9)
        {
            tempCri = 0.6f;
        }
        else if(level >= 5)
        {
            tempCri = 0.3f;
        }
        if(Random.Range(0f,1f) < tempCri)
        {
            critical = 100;
        }
        att.SetDefault(null,1,Team.White,Vector2.down*2 + Random.Range(-0.5f,0.5f)*Vector2.down + Random.Range(-0.5f,0.5f)*Vector2.right,100,3,life:6);
        if(critical >= 100)
        {
            att.AddEventDead((Vector2 pos, float damage) =>
            {
                CreateLazer(pos, damage);
            });
        }
        if(level >= 6)
        {
            att.AddEventDead((Vector2 pos, float damage) =>
            {
                if(Random.Range(0f,1f) < 0.03f)
                {
                    SpawnKnight(pos);
                }
            });
        }
        att.SetPlusCritical(critical);
        att.SetPlusCriticalDamage(50);
        att.SetNetureDamage(damage);
        att.SetSprite(sprite);
        att.SetSoundEffect(503);
        att.meetDestroy = true;
        att.transform.rotation = Quaternion.Euler(0,0,Mathf.Atan2(pos.y - att.transform.position.y, pos.x-att.transform.position.x)*Mathf.Rad2Deg);
        att.transform.Rotate(0,0,-90);
        att.SetStartTrail(Color.red);
        att.SetEndTrail(Color.red);
        return att;
    }    
    
    public void CreateLazer(Vector2 pos,float damageMultiplier = 1)
    {
        GameObject G = BattlePullingManager.InstantiatePulling(AddressableLoader.Load<GameObject>("Trait/Temp/KingdomLazer"));
        G.transform.position = pos;
        AttThrowObject att = G.transform.GetComponent<AttThrowObject>();
        att.SetDefault(null, 0, Team.White,  100, 0, 50, 0f);
        if(level >= 9)
        {
            att.SetNetureDamage(damage/4*3);
        }
        else
        {
            att.SetNetureDamage(damage/2);
        }
        att.SetSpeed(0);
        att.meetDestroy = false;
        att.SetSize(Vector2.right*1 + Vector2.up*0.2f);
        att.transform.Rotate(Vector3.forward*Random.Range(0,360));
        att.SetSprite(attackObjLazer);
        //att.SetHitEffect(hitEffect);

    }
    public void CreateExplodeObj(Vector2 pos, float persent)
    {
        //if (!gameObject.activeSelf) return;
        GameObject G = BattlePullingManager.InstantiatePulling(attobj);
        AttExplodeObject att = G.transform.GetComponent<AttExplodeObject>();

        att.SetDefault(null, 0, Team.White, attackObjSprite, pos, speed: 0, persent: 100);
        att.meetDestroy = false;
        att.SetNetureDamage(damage*2);

        float randomAngle = Random.Range(0f, 360f);
        att.transform.rotation = Quaternion.Euler(0f, 0f, randomAngle);

        att.GetComponent<TrailRenderer>().startColor = Color.blue;
        att.GetComponent<TrailRenderer>().endColor = Color.white;
        att.SetAnimation("ExplodeAnimator");
    }
    public void SpawnKnight(Vector3 pos)
    {
        for (int i = summonedNamoList.Count - 1; i >= 0; i--)
        {
            if(summonedNamoList[i] == null || !summonedNamoList[i].gameObject.activeSelf)
            {
                summonedNamoList.RemoveAt(i);
            }
        }
        if(summonedNamoList.Count >= 4)
        {
            return;
        }

        int id = 1019;
        if(level >= 12)
        {
            id = 1040;
        }
        NamoDeckCreate namoDeckCreate = StageBinder.namoDeckCreate;
        NemoInfoDatabase nemoInfoDatabase = DatabaseCenter.Get<NemoInfoDatabase>();
        NemoInfoDatabase.NemoStatData stat = nemoInfoDatabase.GetNemoDefaultStat(id);
        stat.attackSpeed = 1;
        stat.attFactor = 1;
        stat.hpFactor = 1;
        stat.speed = 1f;
        stat.damage = StageBinder.namoDeckCreate.GetUnitAllDamage() / 100 * 10;
        stat.hp = StageBinder.namoDeckCreate.GetUnitAllHp() / 100 * 10;
        stat.size = 1f;
        Namo namo = namoDeckCreate.Spawn("Nemo/" + id, pos, stat, NemoStageStatGetter.GetNull(), false, false, true);
        namo.CoolSkillReducePercent(2,40);
        summonedNamoList.Add(namo);
    }
    public override void Effect(int level)
    {
        if (level == 1)
        {
            // Apply effect for level 1
            finalDamageMultiplierMax = 200;

            coroutine = StageBinder.namoDeckCreate.StartCoroutine(KingdomArrowCoroutine());
        }
        else if (level == 2)
        {
            // Apply effect for level 2
        }
        else if (level == 3)
        {
            NemoStageStatGetter.AddStat(StatType.Damage, 200);
            NemoStageStatGetter.AddStat(StatType.Hp, 200);
            
            // Apply effect for level 3
        }
        else if (level == 4)
        {
            // Apply effect for level 4
        }
        else if (level == 5)
        {
            // Apply effect for level 5
        }
        else if (level == 6)
        {
            // Apply effect for level 6
        }
        else if (level == 7)
        {
            namoDeckCreateManager.OnNamoDeckAllCreate.Subscribe(_ =>
            {
                foreach (var namo in StageBinder.namoDeckCreate.CreatedNamoList)
                {
                    namo.StatAdd(new modifierStat()            
                    {
                        statType = NamoStat.StatType.AttackSpeed,
                        type = NamoStat.ModifierType.Additive,
                        value = 0.3f,
                        layer = StatLayer.FinalMultiply,
                    });
                }
            }).AddTo(StageBinder.namoDeckCreate);
            
        }
        else if (level == 8)
        {
            namoDeckCreateManager.OnNamoDeckAllCreate.Subscribe(_ =>
            {
                finalDamageMultiplier = 0;
            }).AddTo(StageBinder.namoDeckCreate);
        }
        else if (level == 9)
        {
            // Apply effect for level 9
        }
        else if (level == 10)
        {
            // Apply effect for level 10
        }
        else if (level == 11)
        {
            // Apply effect for level 11
            namoDeckCreateManager.OnNamoDeckAllCreate.Subscribe(_ =>
            {
                foreach (var namo in StageBinder.namoDeckCreate.CreatedNamoList)
                {
                    namo.AddSkillDamageStat(50,0);
                    namo.AddSkillDamageStat(50,1);
                    namo.AddSkillDamageStat(50,2);
                }
            }).AddTo(StageBinder.namoDeckCreate);
            
        }
        else if (level == 12)
        {
            finalDamageMultiplierMax = 400;
            // Apply effect for level 12
        }
        else if (level == 13)
        {
            // Apply effect for level 13
        }
        else if (level == 14)
        {
            // Apply effect for level 14
        }
        else if (level == 15)
        {
            namoDeckCreateManager.OnNamoDeckAllCreate.Subscribe(_ =>
            {
                foreach (var namo in StageBinder.namoDeckCreate.CreatedNamoList)
                {
                    namo.StatAdd(new modifierStat()            
                    {
                        statType = NamoStat.StatType.Damage,
                        type = NamoStat.ModifierType.Additive,
                        value = 1f,
                        layer = StatLayer.FinalMultiply,
                    });
                    namo.StatAdd(new modifierStat()            
                    {
                        statType = NamoStat.StatType.Hp,
                        type = NamoStat.ModifierType.Additive,
                        value = 1f,
                        layer = StatLayer.FinalMultiply,
                    });
                }
            }).AddTo(StageBinder.namoDeckCreate);
            
        }
    }
}