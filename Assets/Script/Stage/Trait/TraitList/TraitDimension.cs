using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UniRx;

public class TraitDimension : TraitList
{
    NamoDeckCreate namoCreateManager;
    public TraitDimension(TraitListInput input)
    {
        maxLevel = input.maxLevel;
        namoCreateManager = StageBinder.namoDeckCreate;
    }
    public IEnumerator DimensionArrowCoroutine()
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
            NamoDeckCreate namoDeckCreate = StageBinder.namoDeckCreate;
            float damage = namoDeckCreate.GetUnitAllDamage() / 2 * damageMultiplier;

            Summon(damage);
            if(this.level == 3)
            {
                yield return new WaitForSeconds(0.5f);
                Summon(damage);
            }

            float time = 6f;
            if(this.level == 2)time = 4f;
            if(this.level == 3)time = 3.5f;
            yield return new WaitForSeconds(time);

        }
    }
    public void Summon(float damage)
    {
        GameObject G = BattlePullingManager.InstantiatePulling(AddressableLoader.Load<GameObject>("Trait/Temp/DimensionSpearPortal"));
        G.transform.position = Vector2.down * 1;
        DimensionSpear dimensionSpear = G.GetComponent<DimensionSpear>();
        dimensionSpear.damage = damage;
        dimensionSpear.Init(this.level);
        EventBroadcaster.Broadcast(new PlaySFX(514, G.transform.position));
    }
    public override void Effect(int level)
    {
        if (level == 1)
        {
            namoCreateManager.StartCoroutine(DimensionArrowCoroutine());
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
