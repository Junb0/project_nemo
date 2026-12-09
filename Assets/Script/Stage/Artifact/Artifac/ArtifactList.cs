using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public struct BuffData
{
    public int pos;
}
public class ArtifactList : MonoBehaviour
{
    public static void ArtifactOneFactory(Namo namo, int id, BuffData buffData)
    {
        switch (id)
        {
            case 522:
                AltruismBuf(namo, buffData);
                break;
            case 541:
                List<ArtifactIngameData> artifactList = NemoStageStatGetter.GetArtifactList(buffData.pos);
                int count = 0;
                ArtifactInfoDB artifactInfoDatabase = DatabaseCenter.Get<ArtifactInfoDB>();
                for (int i = 0; i < artifactList.Count; i++)
                {
                    if (artifactInfoDatabase.GetArtifact(artifactList[i].id).keywords.Any(k => k.keyword == 1101))
                    {
                        count++;
                    }
                }
                NemoOtherStat.AddStat(buffData.pos, NamoStat.StatType.k_Poison, count);
                NemoStageStatGetter.OnAddArtifact[buffData.pos].Subscribe(artifactData =>
                {
                    if(artifactInfoDatabase.GetArtifact(artifactData.id).keywords.Any(k => k.keyword == 1101))
                    {
                        NemoOtherStat.AddStat(buffData.pos, NamoStat.StatType.k_Poison, 1);
                    }
                });

                break;
            case 546:
                NemoStageStatGetter.SetArtifactMax(buffData.pos, (int)NemoOtherStat.GetStat(buffData.pos, NamoStat.StatType.k_Grow)/3,"Artifact 546");
                NemoOtherStat.OnChangeOtherStat[buffData.pos].Subscribe(keywordList =>
                {
                    NemoStageStatGetter.SetArtifactMax(buffData.pos, (int)NemoOtherStat.GetStat(buffData.pos, NamoStat.StatType.k_Grow)/3,"Artifact 546");
                });

                break;
            case 548:
                NemoStageStatGetter.SetArtifactMax(buffData.pos, 2,"Artifact 548");
                break;
            case 549:
                NemoStageStatGetter.SetArtifactMax(buffData.pos, 2,"Artifact 549");
                break;
            case 559:
                break;
            case 560:
                StageSpecialStat.auraDamage += 0.15f;
                break;
            case 572:
                NemoStageStatGetter.SetArtifactMax(buffData.pos, 1,"Artifact 572");
                break;
            case 576:
                NemoOtherStat.AddStatMultiply(buffData.pos, NamoStat.StatType.k_Poison, 2);
                break;
            case 581:
                DesertTreasureBuf(namo);
                break;
            case 587:
                Rainbow(namo);
                break;
            case 594:
                SecrificeLifeBuf(namo);
                break;
            case 597:
                HarmonySet(namo);
                break;
            case 613:
            {
                float appliedFireFromPoison = 0f;
                System.Action syncFireFromPoison = null;
                syncFireFromPoison = () =>
                {
                    float poisonLevel = NemoOtherStat.GetStat(buffData.pos, NamoStat.StatType.k_Poison);
                    float delta = poisonLevel - appliedFireFromPoison;
                    if (delta != 0)
                    {
                        appliedFireFromPoison = poisonLevel;
                        NemoOtherStat.AddStat(buffData.pos, NamoStat.StatType.k_Fire, delta);
                    }
                };
                syncFireFromPoison();
                NemoOtherStat.OnChangeOtherStat[buffData.pos].Subscribe(_ => syncFireFromPoison()).AddTo(StageBinder.namoDeckCreate);
                namo.poisonDamageDisabled = true;
                break;
            }
            case 614:
            {
                List<ArtifactIngameData> ownArtifacts614 = NemoStageStatGetter.GetArtifactList(buffData.pos);
                NemoOtherStat.AddStat(buffData.pos, NamoStat.StatType.k_Fire, ownArtifacts614.Count);
                NemoStageStatGetter.OnAddArtifact[buffData.pos].Subscribe(artifactData =>
                {
                    NemoOtherStat.AddStat(buffData.pos, NamoStat.StatType.k_Fire, 1);
                }).AddTo(StageBinder.namoDeckCreate);
                break;
            }
            case 615:
            {
                ArtifactInfoDB artifactInfoDB615 = DatabaseCenter.Get<ArtifactInfoDB>();
                int fireArtifactCount = 0;
                for (int p = 0; p < NemoOtherStat.NemoDeckCount; p++)
                {
                    foreach (var a in NemoStageStatGetter.GetArtifactList(p))
                    {
                        if (artifactInfoDB615.GetArtifact(a.id).keywords.Any(k => k.keyword == 1102))
                        {
                            fireArtifactCount++;
                        }
                    }
                }
                NemoOtherStat.AddStat(buffData.pos, NamoStat.StatType.k_Fire, fireArtifactCount * 2);
                for (int p = 0; p < NemoOtherStat.NemoDeckCount; p++)
                {
                    NemoStageStatGetter.OnAddArtifact[p].Subscribe(artifactData =>
                    {
                        if (artifactInfoDB615.GetArtifact(artifactData.id).keywords.Any(k => k.keyword == 1102))
                        {
                            NemoOtherStat.AddStat(buffData.pos, NamoStat.StatType.k_Fire, 2);
                        }
                    }).AddTo(StageBinder.namoDeckCreate);
                }
                break;
            }
            case 616:
            {
                float appliedShieldFromFire = 0f;
                System.Action syncShieldFromFire = null;
                syncShieldFromFire = () =>
                {
                    float shieldFromFire = NemoOtherStat.GetStat(buffData.pos, NamoStat.StatType.k_Fire) * 0.5f;
                    float delta = shieldFromFire - appliedShieldFromFire;
                    if (delta != 0)
                    {
                        appliedShieldFromFire = shieldFromFire;
                        NemoOtherStat.AddStat(buffData.pos, NamoStat.StatType.k_Shield, delta);
                        namo.AddShield(delta * 20f);
                    }
                };
                syncShieldFromFire();
                NemoOtherStat.OnChangeOtherStat[buffData.pos].Subscribe(_ => syncShieldFromFire()).AddTo(StageBinder.namoDeckCreate);
                break;
            }
            case 620:
                NemoOtherStat.AddStatMultiply(buffData.pos, NamoStat.StatType.k_Fire, 2);
                break;
            default:
                break;
        }
    }
    /// <summary>버프 클래스의 유물 id. 표는 ArtifactBuffRegistry에 있다.</summary>
    public static int GetArtifactId(System.Type buff)
    {
        return ArtifactBuffRegistry.GetId(buff);
    }
    public static BufBase EnchantFactory(Namo namo, EnchantType enchantType,  BuffData buffData)
    {
        BufBase buf = null;
        switch (enchantType)
        {
            case EnchantType.Sharp:
                buf = new SharpEnchantBuf(namo, 999999f);
                break;
            case EnchantType.Steel:
                buf = new SteelEnchantBuf(namo, 999999f);
                break;
            case EnchantType.Sacredness:
                buf = new SacrednessEnchantBuf(namo, 999999f, 50f);
                break;
            case EnchantType.Lightweight:
                buf = new LightWeightEnchantBuf(namo, 999999f);
                break;
        }
        return buf;
    }
    /// <summary>유물 id로 지속 버프를 만든다. 표는 ArtifactBuffRegistry에 있다.</summary>
    public static BufBase ArtifactFactory(Namo namo, int id, BuffData buffData)
    {
        return ArtifactBuffRegistry.Create(namo, id, buffData);
    }
    public static void HarmonySet(Namo namo)
    {
        int index = 0;
        for (int i = 0; i < StageBinder.namoDeckCreate.DeckNamoList.Count; i++)
        {
            if (StageBinder.namoDeckCreate.DeckNamoList[i] == namo)
            {
                index = i;
                break;
            }
        }
        if(NemoStageStatGetter.nemoStatData.finalDamage > NemoStageStatGetter.nemoStatData.finalHp)
        {
           NemoStageStatGetter.SetStat(StatType.FinalHp, NemoStageStatGetter.nemoStatData.finalDamage);
        }
        else
        {
                NemoStageStatGetter.SetStat(StatType.FinalDamage, NemoStageStatGetter.nemoStatData.finalHp);
        }
    }
    public static void Rich(Namo namo)
    {
        int index = 0;
        for (int i = 0; i < StageBinder.namoDeckCreate.DeckNamoList.Count; i++)
        {
            if (StageBinder.namoDeckCreate.DeckNamoList[i] == namo)
            {
                index = i;
                break;
            }
        }
        int damage = (int)((NemoStageStatGetter.nemoStatData.damage + 100) / NemoStageStatGetter.statPlusGaze);

        for (int i = 0; i < damage; i++)
        {
            NemoStageStatGetter.AddStatPoint(StatType.Damage);
        }
        int hp = (int)((NemoStageStatGetter.nemoStatData.hp + 100) / NemoStageStatGetter.statPlusGaze);

        for (int i = 0; i < hp; i++)
        {
            NemoStageStatGetter.AddStatPoint(StatType.Hp);
        }
    }
    public class CrownRingBuf : BufBase,IAuraBuf
{
    public CrownRingBuf(Namo namo, float time, BuffData buffData) : base(namo, time)
        {
            priority = 6;
        }
    public override void Init()
    {
        GameObject G = BattlePullingManager.InstantiatePulling(AddressableLoader.Load<GameObject>("Artifact/Temp/Crown"), namo.transform);
        CrownRing crownRing = G.GetComponent<CrownRing>();
        crownRing.Init();
        namo.AddAura(crownRing);
    }
}
    public static void DesertTreasureBuf(Namo namo)
    {
        int index = 0;
        for (int i = 0; i < StageBinder.namoDeckCreate.DeckNamoList.Count; i++)
        {
            if (StageBinder.namoDeckCreate.DeckNamoList[i] == namo)
            {
                index = i;
                break;
            }
        }
        //아티팩트 581을 두개 이상 지닐시,
        List<ArtifactIngameData> artifacts = NemoStageStatGetter.GetArtifactList(index);
        int count = 0;
        for (int i = 0; i < artifacts.Count; i++)
        {
            if (artifacts[i].id == 581) count++;
        }
        if (count >= 2)
        {
            return;
        }

        count = 1;
        for (int i = 0; i < StageBinder.namoDeckCreate.DeckNamoList.Count; i++)
        {
            count++;
            NemoStageStatGetter.AddStat( StatType.FinalDamage, 0.6f);
        
        }
        NemoStageStatGetter.AddStat( StatType.FinalDamage, 0.6f * count);
    }
    public static void Rainbow(Namo namo)
    {
        int index = 0;
        for (int i = 0; i < StageBinder.namoDeckCreate.DeckNamoList.Count; i++)
        {
            if (StageBinder.namoDeckCreate.DeckNamoList[i] == namo)
            {
                index = i;
                break;
            }
        }
        Dictionary<int, int> dict = StageBinder.stageTraitController.GetLevels();
        int levelCount = 0;
        foreach (var kvp in dict)
        {
            int level = kvp.Value;
            levelCount += level;
        }
        //NemoStageStatGetter.AddStat(index, StatType.FinalHp, levelCount * 0.2f);
        //StageBinder.stageTraitController.OnTraitLevelUp.Subscribe(_ =>
        //{
         //   NemoStageStatGetter.AddStat(index, StatType.FinalHp, 0.2f);
        //});
    }
    public static void SecrificeLifeBuf(Namo namo)
    {
        int index = 0;
        for (int i = 0; i < StageBinder.namoDeckCreate.DeckNamoList.Count; i++)
        {
            if (StageBinder.namoDeckCreate.DeckNamoList[i] == namo)
            {
                index = i;
                break;
            }
        }
        float hpm = NemoStageStatGetter.GetStat(StatType.FinalHp);
        Debug.Log($"Sacrifice Life Buff: {namo.name}, Final HP: {hpm}");
        if (hpm > 0)
        {
           // NemoStageStatGetter.AddStat(index, StatType.FinalDamage, hpm - 0);
           // NemoStageStatGetter.SetStat(index, StatType.FinalHp, 0);
        }
        NemoStageStatGetter.OnChangeStat[StatType.FinalHp].Subscribe(_ =>
        {
            float newHpm = NemoStageStatGetter.GetStat(StatType.FinalHp);
            if (newHpm > 0)
            {
               // NemoStageStatGetter.AddStat(index, StatType.FinalDamage, newHpm - 0);
               // NemoStageStatGetter.SetStat(index, StatType.FinalHp, 0);
            }
        });
    }

    public static void AltruismBuf(Namo namo, BuffData buffData)
    {
        
        List<ArtifactIngameData> list = NemoStageStatGetter.GetArtifactList(buffData.pos);
        ArtifactInfoDB artifactInfoDB = DatabaseCenter.Get<ArtifactInfoDB>();
        foreach (var artifactData in list)
        {
            foreach (var stat in artifactInfoDB.ArtifactDic[artifactData.id].stat.statDic)
            {
                if (stat.Key == StatType.Damage || stat.Key == StatType.Hp)
                {
                    NemoStageStatGetter.AddStat( stat.Key, stat.Value);
                    
                }
            }
        }
        NemoStageStatGetter.OnAddArtifact[buffData.pos].Subscribe(artifactData =>
        {
            foreach (var stat in artifactInfoDB.ArtifactDic[artifactData.id].stat.statDic)
            {
                if (stat.Key == StatType.Damage || stat.Key == StatType.Hp)
                {
                        NemoStageStatGetter.AddStat(stat.Key, stat.Value);
                }
            }
        }).AddTo(StageBinder.namoDeckCreate);
    }
}

