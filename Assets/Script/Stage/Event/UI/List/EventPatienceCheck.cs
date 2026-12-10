using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;
using TMPro;

public class EventPatienceCheck : StageEventObjUI
{
    [SerializeField] private Button YesButton;
    [SerializeField] private Button NoButton;
    [SerializeField] private ArtifactIconButton[] artifactIconButton;
    [SerializeField] private ArtifactImageIcon[] artifactImageIcon;

    private int[] artifactId;
    public override void SelectUI()
    {
        ArtifactInfoDB artifactInfoDB = DatabaseCenter.Get<ArtifactInfoDB>();
        ArtifactInfoDB.Artifact[] artifactList = artifactInfoDB.GetArtifactsToGrade(new int[] { StageSpecialStat.eventPatienceCount });
        artifactId = new int[2];
        artifactId[0] = artifactList[StageSeedSystem.RandomInt(0, artifactList.Length)].id;
        artifactId[1] = artifactList[StageSeedSystem.RandomInt(0, artifactList.Length)].id;
        for(int i=0;i<artifactIconButton.Length;i++)
        {
            artifactIconButton[i].SetId(artifactId[i], EnchantManager.GetEnchantData());
            artifactImageIcon[i].SetId(artifactId[i], EnchantManager.GetEnchantData());
        }
        BindSureChoice(YesButton, 0);
        if (StageSpecialStat.eventPatienceCount == 4)
        {
            NoButton.gameObject.SetActive(false);
        }
        else
        {
            NoButton.gameObject.SetActive(true);
        }
        NoButton.onClick.RemoveAllListeners();
        NoButton.onClick.AddListener(() =>
        {
            StageSpecialStat.eventPatienceCount++;
            EndEvent();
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
                resultList.Add(new StageResultArtifact.ArtifactData
                {
                    id = artifactId[0]
                });
                resultList.Add(new StageResultArtifact.ArtifactData
                {
                    id = artifactId[1]
                });
                StageSpecialStat.eventPatienceCount = 2;
                eventResultObj.Init(SteamText.T("stage.EventPatienceCheck.1"), SteamText.T("stage.EventPatienceCheck.2"), true, resultList: resultList);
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
