using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UniRx;

public class TraitKingdom : TraitList
{
    Coroutine coroutine;
    GameObject attobj;
    Sprite attackObjSprite;
    float damage;
    public TraitKingdom(TraitListInput input)
    {
        level = 0;
        maxLevel = input.maxLevel;
        attackObjSprite = AddressableLoader.Load<Sprite>("Namo/Sprite/1003/MagicBall");
        attobj = AddressableLoader.Load<GameObject>("Nemo/AttackObj/ExplodeObj");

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
            damage = namoDeckCreate.GetUnitAllDamage() * 0.03f * damageMultiplier;
            int countN = 0;
            int countR = 0;
            int countL = 0;
            for(int i =0;i< NemoStageStatGetter.GetNemoCount();i++)
            {
                foreach(var j in NemoStageStatGetter.GetArtifactList(i))
                {
                    Debug.Log("j : " + j);
                    int grade = artiDB.ArtifactDic[j.id].grade;
                    if(grade <= 1)
                    {
                        countN++;
                    }
                    else if(grade == 2)
                    {
                        countR++;
                    }
                    else if(grade == 3)
                    {
                        countL++;
                    }
                }
            }
            int count = 0;
            count = countN + countR + countL;
            //일반 화살
            for(int k=0;k<20+count*3;k++)
            {
                if(level == 1)
                {
                    CreateArrow(damage, "Trait/Temp/KingdomArrow");
                }
                else if(level==2)
                {
                    AttThrowObject att = CreateArrow(damage*1.66f, "Trait/Temp/KingdomArrowRed"); 
                    att.meetDestroy = false;
                }
                else if(level == 3)
                {
                    if(k > 20 + countN)
                    {
                        AttThrowObject att = CreateArrow(damage*5f, "Trait/Temp/KingdomArrowBlue");
                        att.meetDestroy = false;
                    }
                    else
                    {
                        AttThrowObject att = CreateArrow(damage*1.66f, "Trait/Temp/KingdomArrowRed");
                        att.meetDestroy = false;
                    }
                }
                yield return new WaitForSeconds(0.05f);
            }
            yield return new WaitForSeconds(8f -((countN + countR + countL)*3 + 20) * 0.05f);
        }
    }
    public AttThrowObject CreateArrow(float damage,string name)
    {
        GameObject G = BattlePullingManager.InstantiatePulling(AddressableLoader.Load<GameObject>(name));
        G.transform.position = Vector2.down*2;
        AttThrowObject att = G.GetComponent<AttThrowObject>();

        Sprite sprite = att.GetComponent<SpriteRenderer>().sprite;


        Transform t = StageBinder.namoDeckCreate.transform;
        t = t.Find("DamageEffect").Find("NemoList").Find("Black");

        EventBroadcaster.Broadcast(new PlaySFX(502, t.position));

        //t안의 자식중 랜덤한 객체를 쳐다보도록 구현하시오(활성화 되있는 오브젝트 안에서만)

        Vector2 pos = Vector2.zero;
        if(GetRandomTransform(t) != null)pos = GetRandomTransform(t).position;

        att.SetDefault(null,1,Team.White,Vector2.down*2 + Random.Range(-0.5f,0.5f)*Vector2.down + Random.Range(-0.5f,0.5f)*Vector2.right,100,3,life:6);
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

    public override void Effect(int level)
    {
        if (level == 1)
        {
            // Apply effect for level 1
            coroutine = StageBinder.namoDeckCreate.StartCoroutine(KingdomArrowCoroutine());
        }
        else if (level == 2)
        {
            // Apply effect for level 2
        }
        else if (level == 3)
        {
            // Apply effect for level 3
        }
    }
}
