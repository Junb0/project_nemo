using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UniRx;

public class TraitMercenary : TraitList
{
    NamoDeckCreate namoDeckCreateManager;
    System.IDisposable disposable;
    Coroutine coroutine;
    List<Namo> namoList = new List<Namo>();
    public TraitMercenary(TraitListInput input)
    {
        namoDeckCreateManager = StageBinder.namoDeckCreate;
        maxLevel = input.maxLevel;
    }
    public IEnumerator SummonDarkSwordCoroutine()
    {
        int count =0;
        while (true)
        {

                NemoInfoDatabase.NemoStatData stat = NemoStatGetter.GetNemoStatData(1010);

                stat.damage = StageBinder.namoDeckCreate.GetMaxUnitDamage() / 10f * 8f;
                stat.hp = StageBinder.namoDeckCreate.GetUnitAllHp() / 100f * 10f;
                stat.attackSpeed = 1;
                if (this.level >= 2)
                stat.attackSpeed *= 1.5f;
                
                
                Transform t = StageBinder.namoDeckCreate.transform;
                t = t.Find("DamageEffect").Find("NemoList").Find("Black");
                Transform t2 = GetRandomTransform(t);
                if(t2 == null)
                {
                    yield return new WaitForSeconds(1f);
                    continue;
                }
                
                Vector2 pos = t2.position;
                pos -= (Vector2)t2.up * 0.16f;

                Namo namo = namoDeckCreateManager.Spawn("Nemo/1010",pos,stat,NemoStageStatGetter.GetNull(),false,false,false);
                namoList.Add(namo);
                namo.AddState(new ShadowBuf(namo,100));
                namo.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f,0.5f);
                
                count = 10;
                bool die = false;
                if (level >= 3)
                namo.OnAttack.Subscribe(_ =>
                {
                    _.StatAdd(new modifierStat()
                    {
                        statType = NamoStat.StatType.Damage,
                        type = NamoStat.ModifierType.Additive,
                        value = 0.1f,
                        layer = StatLayer.FinalMultiply,
                    });
                    count++;
                });
                namo.OnDie.Take(1).Subscribe(_ =>
                {
                    die = true;
                });
                while (count > 0)
                {
                    count--;
                    yield return new WaitForSeconds(0.3f);
                }
                namoList.Remove(namo);
                if (!die)
                {
                    namo.SetDie();
                }
                yield return new WaitForSeconds(5f);
        }        
    }
    public override void Effect(int level)
    {
        if (level == 1)
        {
            coroutine = namoDeckCreateManager.StartCoroutine(SummonDarkSwordCoroutine());
            // Apply effect for level 1
        }
        else if (level == 2)
        {
            //            namoDeckCreateManager.StopCoroutine(coroutine);

            
            // Apply effect for level 2
        }
        else if (level == 3)
        {
            // Apply effect for level 3
        }
    }
}
