using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;
using TMPro;
using Unity.VisualScripting;

public class EventChaosOrb : StageEventObjUI
{
    [SerializeField] private Button YesButton;
    [SerializeField] private Button NoButton;
    [SerializeField] private StageBlessingOrTrait stageBlessingOrTrait;
    [SerializeField] private ArtifactIconButton artifactIconButtons;
    [SerializeField] private ArtifactImageIcon artifactImageIcons;

    int count = 0;
    enum OrbType
    {
        Artifact,
        Trait,
        Blessing
    }

    OrbType orbType = OrbType.Artifact;
    int id = 0;

    public void RandomOrb()
    {
        orbType = (OrbType)StageSeedSystem.RandomInt(0, 3);
        if (orbType == OrbType.Artifact)
        {
            ArtifactInfoDB.Artifact[] arr = DatabaseCenter.Get<ArtifactInfoDB>().GetArtifactsToGrade(new int[] {0,1,2,3,4});
            id = arr[StageSeedSystem.RandomInt(0, arr.Length)].id;
            artifactIconButtons.gameObject.SetActive(true);
            artifactImageIcons.gameObject.SetActive(true);
            stageBlessingOrTrait.gameObject.SetActive(false);
            artifactIconButtons.SetId(id,EnchantManager.GetEnchantData());
            artifactImageIcons.SetId(id,EnchantManager.GetEnchantData());
        }
        else if (orbType == OrbType.Trait)
        {
            List<int> traitList = StageBinder.stageTraitController.GetTraits();
            if(traitList.Count == 0)
            {
                RandomOrb();
                return;
            }
            id = traitList[StageSeedSystem.RandomInt(0, traitList.Count)];
            artifactIconButtons.gameObject.SetActive(false);
            artifactImageIcons.gameObject.SetActive(false);
            stageBlessingOrTrait.gameObject.SetActive(true);
            stageBlessingOrTrait.Init(id);
        }
        else if (orbType == OrbType.Blessing)
        {
            StageBlessing[] blessingArr = StageBinder.stageBlessingController.GetBlessingsToRarity(new BlessingRarity[] {BlessingRarity.Common, BlessingRarity.Epic, BlessingRarity.Legendary});
            StageBlessing blessing = blessingArr[StageSeedSystem.RandomInt(0, blessingArr.Length)];
            id = blessing.Id;
            artifactIconButtons.gameObject.SetActive(false);
            artifactImageIcons.gameObject.SetActive(false);
            stageBlessingOrTrait.gameObject.SetActive(true);
            stageBlessingOrTrait.Init(id);
        }
    }
    public override void SelectUI()
    {
        RandomOrb();
        NoButton.gameObject.SetActive(true);
        BindSureChoice(YesButton, 0);

        NoButton.onClick.RemoveAllListeners();
        NoButton.onClick.AddListener(() =>
        {
            count += 1;
            RandomOrb();
            if (count >= 2)
            {
                NoButton.gameObject.SetActive(false);
            }
        });
    }
    public override Button GetMainButton()
    {
        return YesButton;
    }
    public override void ResultUI()
    {
        if (result.id == 0)
        {
            if (result.isSuccess)
            {
                List<IResultObj> resultList = new List<IResultObj>();
                if(orbType == OrbType.Artifact)
                {
                    resultList.Add(new StageResultArtifact.ArtifactData
                    {
                        id = id
                    });
                }
                else if(orbType == OrbType.Trait)
                {
                    resultList.Add(new StageResultTrait.TraitData
                    {
                        id = id
                    });
                }
                else if(orbType == OrbType.Blessing)
                {
                    resultList.Add(new StageResultBlessing.BlessingData
                    {
                        id = id
                    });
                }
                eventResultObj.Init(SteamText.T("stage.EventChaosOrb.1"), SteamText.T("stage.EventChaosOrb.2"), true, resultList:resultList);
            }

        }
    }
    /*
    public override void ResultUI()
    {
        if (type == 0)
        {
            resultText.text = "성공";
            descText.text = "달콤한 향기가 네모들을 감쌉니다.(모든 네모 체력↑)";


            for (int pos = 0; pos < StageBinder.namoDeckCreate.DeckNamoList.Count; pos++)
            {
                NemoStageStatGetter.AddStatPoint(pos, StatType.Hp);
            }
            CloseButtonActive();
        }
        else
        {
            if (Random.Range(0, 10) < 5)
            {
                resultText.text = "성공";
                descText.text = "가장 아름다운 꽃을 획득하였습니다.(모든 네모 체력↑↑)";


                for (int pos = 0; pos < StageBinder.namoDeckCreate.DeckNamoList.Count; pos++)
                {
                    NemoStageStatGetter.AddStatPoint(pos, StatType.Hp);
                    NemoStageStatGetter.AddStatPoint(pos, StatType.Hp);
                }
                CloseButtonActive();

            }
            else
            {
                resultText.text = "실패";
                descText.text = "꽃을 꺾으려 하자 끔찍한 비명소리가 들립니다..";
                int pos = Random.Range(0, StageBinder.namoDeckCreate.GetNemoCount());
                int id = StageBinder.namoDeckCreate.DeckNamoList[pos].GetId();
                NemoStageStatGetter.SubStatPoint(pos, StatType.Damage);
                NemoStageStatGetter.SubStatPoint(pos, StatType.Damage);
                NemoStageStatGetter.SubStatPoint(pos, StatType.Damage);
                NemoIcon.gameObject.SetActive(true);
                NemoIcon.SetId(id);
                NemoIcon.SetDesc("랜덤 네모 공격력↓↓↓");
                NemoIcon.FailEffect();
                CloseButtonActive();
            }
        }
    }*/

    public void End()
    {
        EndEvent();
    }
}
