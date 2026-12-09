using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UniRx;

public class TraitMagic : TraitList
{
    NamoDeckCreate namoCreateManager;
    public TraitMagic(TraitListInput input)
    {
        maxLevel = input.maxLevel;
        namoCreateManager = StageBinder.namoDeckCreate;
    }
/*    public IEnumerator MagicStarCoroutine()
    {
        while (true)
        {
            Transform t = StageBinder.namoDeckCreate.transform;
            t = t.Find("DamageEffect").Find("NemoList").Find("Black");
            Transform t4 = GetRandomTransform(t);
            if(t4 == null)
            {
                yield return new WaitForSeconds(1f);
                continue;
            }
            for(int k=0;k<8;k++)
            {
                SummonMeteo();
            }
            yield return new WaitForSeconds(6f);
        }
    }
    public void SummonMeteo()
    {
        if (!StageSpecialStat.isStar) return;
        float damage = namoCreateManager.GetUnitAllDamage() / 5 * damageMultiplier;
        GameObject G = BattlePullingManager.InstantiatePulling(AddressableLoader.Load<GameObject>("Trait/Temp/Meteo"));
        if (level <= 2)
            G.transform.position = Random.Range(1f, 5f) * Vector2.right + Vector2.up * Random.Range(1f, 5f);
        else
        {
            Transform t = StageBinder.namoDeckCreate.transform;
            Transform black = t.Find("DamageEffect").Find("NemoList").Find("Black");

            Transform t2 = GetRandomTransform(black);
            if (t2 != null)
                G.transform.position = (Vector2)t2.position + Random.Range(2.9f, 3.1f) * Vector2.right + Vector2.up * Random.Range(2.9f, 3.1f);
        }
        Meteo meteo = G.GetComponent<Meteo>();
        meteo.Init(this.level);
        meteo.damage = damage;
        EventBroadcaster.Broadcast(new PlaySFX(517, G.transform.position));
    }*/
    public override void Effect(int level)
    {
        if (level == 1)
        {
            StageSpecialStat.adsCount-=5;
            // Apply effect for level 1
        }
        else if (level == 2)
        {
            StageSpecialStat.adsCount-=5;
            // Apply effect for level 2
        }
        else if (level == 3)
        {
            for(int i=0; i<NemoStageStatGetter.GetNemoCount(); i++)
            {
                NemoStageStatGetter.SetArtifactMax(i,1,"TraitMagic");
            }
            // Apply effect for level 3
        }
    }
}
