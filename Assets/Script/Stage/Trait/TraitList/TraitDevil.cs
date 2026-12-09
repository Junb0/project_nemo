using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UniRx;

public class TraitDevil : TraitList
{
    NamoDeckCreate namoCreateManager;
    StageBattleWaveSystem StageBattleWaveSystem;
    GameObject attobj;
    Sprite attackObjSprite;
    float damage = 0;
    public TraitDevil(TraitListInput input)
    {
        maxLevel = input.maxLevel;
        attobj = AddressableLoader.Load<GameObject>("Nemo/AttackObj/ExplodeObj");
        attackObjSprite = AddressableLoader.Load<Sprite>("Namo/Sprite/1011/FireExplode");
        namoCreateManager = StageBinder.namoDeckCreate;
        StageBattleWaveSystem = StageBinder.stageActSystem;
    }
    /*public void SummonDevil(Namo namo)
    {
        EventBroadcaster.Broadcast(new PlaySFX(513, namo.transform.position));
        int level = this.level;
        GameObject G = BattlePullingManager.InstantiatePulling(AddressableLoader.Load<GameObject>("Nemo/AttackObj/ExplodeDevil"));
        G.transform.localScale = Vector3.one;
        G.transform.position = namo.transform.position;;

        AttExplodeObject att =  G.GetComponent<AttExplodeObject>();
        att.SetDefault(namo, 0, Team.White, AddressableLoader.Load<Sprite>("Nemo/Sprite/DevilBarrier"),namo.transform.position, 100);
        att.SetLife(5);
        if(level >= 2)
        {
            att.SetAttackDebuf(() => new DebufDevilHitDamageBuf(null, 1.5f, 1.3f), AddressableLoader.Load<Sprite>("Trait/Sprite/DevilHitDamageUp"));
        }
        if(level == 3)
        {
            att.AddEventDead(Explode);
        }
        att.SetNetureDamage(namo.GetHpm()*1*damageMultiplier);
        att.SetAnimation("DevilField");
    }*/
    public void Explode(Namo namo,int level)
    {
        Vector2 pos = namo.GetMyTransform().position;
        GameObject G = BattlePullingManager.InstantiatePulling(attobj);
        AttExplodeObject att2 = G.transform.GetComponent<AttExplodeObject>();

        att2.SetDefault(null, 0, Team.White, attackObjSprite, pos, speed: 0, persent: 100);
        att2.meetDestroy = false;
        att2.SetNetureDamage((namo.GetHpm()*0.04f + namo.GetAttDamage()*2)*damageMultiplier);

        float randomAngle = Random.Range(0f, 360f);
        att2.transform.rotation = Quaternion.Euler(0f, 0f, randomAngle);

        att2.GetComponent<TrailRenderer>().startColor = Color.blue;
        att2.GetComponent<TrailRenderer>().endColor = Color.white;
        att2.SetAnimation("MaxExplode");

        if(level >= 2)
        {
            att2.SetAttackDebuf(() => new DebufDevilHitDamageBuf(null, 4f, 1.3f), AddressableLoader.Load<Sprite>("Trait/Sprite/DevilHitDamageUp"));
        }
        if(level>=3)
        {
            ExplodeMyTeam(namo);
        }
    }
    public void ExplodeMyTeam(Namo namo)
    {
        Vector2 pos = namo.GetMyTransform().position;
        GameObject G = BattlePullingManager.InstantiatePulling(attobj);
        AttExplodeObject att2 = G.transform.GetComponent<AttExplodeObject>();

        att2.SetDefault(null, 0, Team.Black, attackObjSprite, pos, speed: 0, persent: 0);
        att2.meetDestroy = false;
        att2.SetNetureDamage(0);

        float randomAngle = Random.Range(0f, 360f);
        att2.transform.rotation = Quaternion.Euler(0f, 0f, randomAngle);

        att2.GetComponent<TrailRenderer>().startColor = Color.blue;
        att2.GetComponent<TrailRenderer>().endColor = Color.white;
        att2.SetAnimation("MaxExplode");

        att2.SetAttackDebuf(() => new DevilDamageUpBuf(null, 4f, 0.5f), AddressableLoader.Load<Sprite>("Skill/1014/2"));
    }
    public override void Effect(int level)
    {
        if (level == 1)
        {
            namoCreateManager.OnNamoDeckAllCreateAfter.Subscribe(_ =>
            {
                foreach(Namo namo in namoCreateManager.CreatedNamoList)
                {
                    if (namo.GetMyTeam() == Team.White)
                    {
                        namo.OnDieOther.Subscribe(_ =>
                        {
                            Explode(namo, level);                  
                        });
                    }
                }
            });
            // Apply effect for level 1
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
