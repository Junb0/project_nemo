using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UniRx;

public class TraitNeture : TraitList
{
    NamoDeckCreate namoDeckCreateManager;
    NamoCreateManager namoCreateManager2;
    System.IDisposable disposable;
    public TraitNeture(TraitListInput input)
    {
        namoDeckCreateManager = StageBinder.namoDeckCreate;
        maxLevel = input.maxLevel;
    }
    public void SpawnCat()
    {
                NemoInfoDatabase nemoInfoDatabase = DatabaseCenter.Get<NemoInfoDatabase>();
                NemoInfoDatabase.NemoStatData stat = nemoInfoDatabase.GetNemoDefaultStat(1001);
                stat.attackSpeed = 1;
                stat.range = 0.48f;
                stat.attFactor = 1;
                stat.hpFactor = 1;
                stat.speed = 1f;
                stat.damage = StageBinder.namoDeckCreate.GetUnitAllDamage() / 100 * 7;
                stat.hp = StageBinder.namoDeckCreate.GetUnitAllHp() / 100 * 10;
                stat.size = 1f;
                Namo namo = namoDeckCreateManager.Spawn("Nemo/Other/Cat", Vector2.zero, stat, NemoStageStatGetter.GetNull(), false, false, false);
    }
    public void SpawnBanDalGom()
    {
                NemoInfoDatabase nemoInfoDatabase = DatabaseCenter.Get<NemoInfoDatabase>();
                NemoInfoDatabase.NemoStatData stat = nemoInfoDatabase.GetNemoDefaultStat(1001);
                stat.attackSpeed = 1;
                stat.range = 0.48f;
                stat.attFactor = 1;
                stat.hpFactor = 1;
                stat.speed = 1f;
                stat.damage = StageBinder.namoDeckCreate.GetUnitAllDamage() / 100 * 13;
                stat.hp = StageBinder.namoDeckCreate.GetUnitAllHp() / 100 * 18;
                stat.size = 1f;
                Namo namo = namoDeckCreateManager.Spawn("Nemo/1004", Vector2.zero, stat, NemoStageStatGetter.GetNull(), false, false, false);
    }
    public void SpawnRedPanda()
    {
                NemoInfoDatabase nemoInfoDatabase = DatabaseCenter.Get<NemoInfoDatabase>();
                NemoInfoDatabase.NemoStatData stat = nemoInfoDatabase.GetNemoDefaultStat(1001);
                stat.attackSpeed = 1;
                stat.range = 0.48f;
                stat.attFactor = 1;
                stat.hpFactor = 1;
                stat.speed = 1f;
                stat.damage = StageBinder.namoDeckCreate.GetUnitAllDamage() / 100 * 15;
                stat.hp = StageBinder.namoDeckCreate.GetUnitAllHp() / 100 * 24;
                stat.size = 1f;
                Namo namo = namoDeckCreateManager.Spawn("Nemo/Other/RedPanda", Vector2.zero, stat, NemoStageStatGetter.GetNull(), false, false, false);
    }
    public override void Effect(int level)
    {
        if (level == 1)
        {

            disposable = namoDeckCreateManager.OnNamoDeckAllCreate.Subscribe(_ =>
            {
                SpawnCat();

            });
            // Apply effect for level 1
        }
        else if (level == 2)
        {
            disposable.Dispose();
            disposable = namoDeckCreateManager.OnNamoDeckAllCreate.Subscribe(_ =>
            {
                SpawnCat();
                SpawnBanDalGom();
            });
            // Apply effect for level 2
        }
        else if (level == 3)
        {
            disposable.Dispose();
            disposable = namoDeckCreateManager.OnNamoDeckAllCreate.Subscribe(_ =>
            {
                SpawnCat();
                SpawnBanDalGom();
                SpawnRedPanda();
            });
            // Apply effect for level 3
        }
    }   
}
