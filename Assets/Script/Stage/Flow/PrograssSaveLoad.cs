using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Linq;

public class PrograssSaveLoad : MonoBehaviour
{
    public void Start()
    {
        if (NormalStageSystem.STAGE_TYPE == StageType.STAGE_CONTINUE)
        {
            LoadProgress();
        }
        else
        {
            ResetProgress();
        }
        StageBinder.normalStageSystem.OnEndStageSubject.Subscribe(_ =>
        {
            ResetProgress();
        }).AddTo(this);
    }
    public static void ResetProgress()
    {
        StageProgressDB stageProgressDB = DatabaseCenter.Get<StageProgressDB>();
        stageProgressDB.Reset();
    }
    public static void SaveProgress()
    {
        if(!NormalStageSystem.STAGE_RULE.UseLoadGame || SteamStartGift.ShouldShow)//길드 pvp 제외, 스팀 캠페인 판은 SteamResume이 저장한다
        {
            return;
        }
        StageProgressDB stageProgressDB = DatabaseCenter.Get<StageProgressDB>();
        stageProgressDB.stageProgressData.stageWorldId = NormalStageSystem.GetStageWorld();
        stageProgressDB.stageProgressData.stageId = NormalStageSystem.GetStageLevel();
        stageProgressDB.stageProgressData.progress = StageBinder.normalStageSystem.ActIndex;

        UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();
        UserDeckDB.DeckData deckData = userDeckDB.GetDeckData(userDeckDB.GetCurrentStageDeckType());
        stageProgressDB.stageProgressData.nemoIds = new int[deckData.nemoPosition.Count];
        int[] keys = deckData.nemoPosition.Keys.ToArray();
        for (int i = 0; i < deckData.nemoPosition.Count; i++)
        {
            stageProgressDB.stageProgressData.nemoIds[i] = keys[i];
        }

        int unitCount = deckData.nemoPosition.Count;
        ProgressArtifactData[] artifacts = new ProgressArtifactData[unitCount];

        for (int i = 0; i < unitCount; i++)
        {
            artifacts[i] = new ProgressArtifactData
            {
                artifactId = NemoStageStatGetter.GetArtifactList(i).Select(a => a.id).ToArray()
            };
        }
        stageProgressDB.stageProgressData.artifactData = artifacts;

        ProgressStatData[] stats = new ProgressStatData[unitCount];

        for (int i = 0; i < unitCount; i++)
        {
            stats[i] = new ProgressStatData
            {
                hp = (int)NemoStageStatGetter.GetStat( StatType.Hp),
                attack = (int)NemoStageStatGetter.GetStat( StatType.Damage),
                life = (int)(float)(NemoStageStatGetter.GetStat( StatType.FinalHp) * 100),
                power = (int)(float)(NemoStageStatGetter.GetStat( StatType.FinalDamage) * 100)
            };
        }
        stageProgressDB.stageProgressData.statData = stats;

        stageProgressDB.stageProgressData.randomCount = StageSeedSystem.GetCount();
        stageProgressDB.stageProgressData.blessingIds = StageBinder.stageBlessingController.SelectBlendingList.ToArray();
        stageProgressDB.stageProgressData.traitIds = StageBinder.stageTraitController.GetLevels();

        stageProgressDB.stageProgressData.specialStat = StageSpecialStat.GetSpecialStatString();
        stageProgressDB.stageProgressData.initSeed = StageSeedSystem.GetSeed();

        stageProgressDB.stageProgressData.isRevive = StageBinder.normalStageSystem.isRevive;

        stageProgressDB.stageProgressData.isHardMode = NormalStageSystem.stageInfo.isHardMode;

        stageProgressDB.Save();
    }
    public void LoadProgress()
    {
        StageProgressDB stageProgressDB = DatabaseCenter.Get<StageProgressDB>();
        stageProgressDB.Load();

        NormalStageSystem.STAGE_TYPE = StageType.STAGE;
        NormalStageSystem.STAGE_KEY = $"{stageProgressDB.stageProgressData.stageWorldId}-{stageProgressDB.stageProgressData.stageId}";
        StageBinder.normalStageSystem.ActIndex = stageProgressDB.stageProgressData.progress;
        NormalStageSystem.stageInfo.isHardMode = stageProgressDB.stageProgressData.isHardMode;


        StageBinder.stageTraitController.systemCanUp = true;
        foreach (var i in stageProgressDB.stageProgressData.traitIds)
        {
            for (int j = 0; j < i.Value; j++)
            {
                StageBinder.stageTraitController.LevelUp(i.Key);
            }
        }
        StageBinder.stageTraitController.systemCanUp = false;

        foreach (var blessingId in stageProgressDB.stageProgressData.blessingIds)
        {
            //룰렛 축복 제외
            if (blessingId == 129)
            {
                continue;
            }
            StageBinder.stageBlessingController.UseBlessing(blessingId);
        }

        UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();
        UserDeckDB.DeckData deckData = userDeckDB.GetDeckData(userDeckDB.GetCurrentStageDeckType());
        int[] ids = deckData.nemoPosition.Keys.ToArray();
        for(int i=0;i<ids.Length;i++)
        {
            Debug.Log($"Available Nemo ID: {ids[i]}");
        }
        for (int i = 0; i < stageProgressDB.stageProgressData.nemoIds.Length; i++)
        {
            Debug.Log($"Loading Nemo ID: {stageProgressDB.stageProgressData.nemoIds[i]}");
        }
        for (int k = 0; k < stageProgressDB.stageProgressData.nemoIds.Length; k++)
            {
                int nemoid = stageProgressDB.stageProgressData.nemoIds[k];
                int index = 0;
                for (int i = 0; i < ids.Length; i++)
                {
                    if (nemoid == ids[i])
                    {
                        index = i;
                        break;
                    }
                }

                for (int j = 0; j < stageProgressDB.stageProgressData.artifactData[k].artifactId.Length; j++)
                {
                    NemoStageStatGetter.AddArtifactTry(index, stageProgressDB.stageProgressData.artifactData[k].artifactId[j],
                    EnchantType.None, true);
                }

            }
        for(int k=0;k< stageProgressDB.stageProgressData.nemoIds.Length;k++)
        {
            int nemoid = stageProgressDB.stageProgressData.nemoIds[k];
            int index = 0;
            for (int i = 0; i < ids.Length; i++)
            {
                if (nemoid == ids[i])
                {
                    index = i;
                    break;
                }
            }
            NemoStageStatGetter.SetStat( StatType.Hp, stageProgressDB.stageProgressData.statData[k].hp);
            NemoStageStatGetter.SetStat( StatType.Damage, stageProgressDB.stageProgressData.statData[k].attack);
            NemoStageStatGetter.SetStat( StatType.FinalHp, stageProgressDB.stageProgressData.statData[k].life / 100f);
            NemoStageStatGetter.SetStat( StatType.FinalDamage, stageProgressDB.stageProgressData.statData[k].power / 100f);
        }


        StageBinder.stageTraitController.systemCanUp = true;
        if(stageProgressDB.stageProgressData.specialStat!=null)
        StageSpecialStat.SetSpecialStatFromString(stageProgressDB.stageProgressData.specialStat);

        StageBinder.normalStageSystem.isRevive = stageProgressDB.stageProgressData.isRevive;


        StageSeedSystem.SetSeed(stageProgressDB.stageProgressData.initSeed, stageProgressDB.stageProgressData.randomCount);

        StageBinder.normalStageSystem.LoadInit();


    }
}