using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;
using TMPro;

public class EventDevilTrade : StageEventObjUI
{
    [SerializeField] private Button YesButton;
    [SerializeField] private Button NoButton;

    [SerializeField] private Button BackButton;
    
    [SerializeField] private GameObject[] firstObjects;
    [SerializeField] private GameObject[] secondObjects;
    [SerializeField] private ArtifactIconButton[] artifactIconButton;
    [SerializeField] private ArtifactImageIcon[] artifactImageIcon;

    private int[] artifactId;
    private int nemoPos;
    public override void SelectUI()
    {
        Page1();
        ArtifactInfoDB artifactInfoDB = DatabaseCenter.Get<ArtifactInfoDB>();
        ArtifactInfoDB.Artifact[] artifactList = artifactInfoDB.GetArtifactsToGrade(new int[] { 2, 3 });
        artifactId = new int[2];
        for (int i = 0; i < artifactId.Length; i++)
        {
            artifactId[i] = artifactList[StageSeedSystem.RandomInt(0, artifactList.Length)].id;
        }
        for (int i = 0; i < artifactIconButton.Length; i++)
        {
            artifactIconButton[i].SetId(artifactId[i], EnchantManager.GetEnchantData());
        }
        for (int i = 0; i < artifactImageIcon.Length; i++)
        {
            artifactImageIcon[i].SetId(artifactId[i], EnchantManager.GetEnchantData());
        }

        BindSureChoice(YesButton, 0);

        NoButton.onClick.RemoveAllListeners();
        NoButton.onClick.AddListener(() =>
        {
            EndEvent();
        });
    }
    public override Button GetMainButton()
    {
        return YesButton;
    }
    public void Page1()
    {
        foreach (var obj in firstObjects)
        {
            obj.SetActive(true);
        }
        foreach (var obj in secondObjects)
        {
            obj.SetActive(false);
        }
    }
    public void Page2()
    {
        foreach (var obj in firstObjects)
        {
            obj.SetActive(false);
        }
        foreach (var obj in secondObjects)
        {
            obj.SetActive(true);
        }
        BackButton.onClick.RemoveAllListeners();

        StageSelectUnitUI stageSelectUnitUI = StageSelectUnitUI.Instance;
        stageSelectUnitUI.SelectUnit();
        stageSelectUnitUI.OnClickSubject.Subscribe(_ =>
        {
            nemoPos = _;
            ShowEventProgressUI();
        });
        BackButton.onClick.AddListener(() =>
        {
            stageSelectUnitUI.ClosePanel();
            Page1();
        });
        EventBroadcaster.Broadcast<AutoDataUnit>(
            new AutoDataUnit
            {
                autoDataType = AutoDataType.UNIT,
                unitType = AutoUnitType.ATTKING
            });
    }
    public override void ResultUI()
    {

        if (result.id == 0)
        {
            List<IResultObj> resultList = new List<IResultObj>();
            if(nemoPos == -1) nemoPos = 0;
            resultList.Add(new StageResultNemo.NemoData
            {
                id = StageBinder.namoDeckCreate.DeckNamoList[nemoPos].GetId(),
                isAll = true,
                type = StatType.Hp,
                value = 20f,
                plus = false
            });
            resultList.Add(new StageResultArtifact.ArtifactData
            {
                id = artifactId[0]
            });
            resultList.Add(new StageResultArtifact.ArtifactData
            {
                id = artifactId[1]
            });

            eventResultObj.Init(SteamText.T("stage.EventDevilTrade.1"), SteamText.T("stage.EventDevilTrade.2"), true, resultList:resultList);
        }
    }
    /*public override void ResultUI()
    {
            resultText.text = "거래 완료";
            descText.text = "행상인이 알수없는 미소를 지으며 떠납니다..";
            
            StageSelectUnitUI stageSelectUnitUI = StageSelectUnitUI.Instance;

            stageSelectUnitUI.SelectUnit("대가를 치를 네모를 선택하세요.");
            stageSelectUnitUI.OnClickSubject.Subscribe(_ =>
            {
                NemoStageStatGetter.SubStatPoint(_,StatType.Hp);
                NemoStageStatGetter.SubStatPoint(_,StatType.Hp);
                NemoIcon.gameObject.SetActive(true);
                NemoIcon.SetId(StageBinder.namoDeckCreate.DeckNamoList[_].GetId());
                NemoIcon.SetDesc("네모 최대체력↓↓");
                NemoIcon.FailEffect();

                stageSelectUnitUI.SelectUnitArtifact("아티팩트를 착용할 네모를 선택하세요.");
                stageSelectUnitUI.OnClickSubject.Subscribe(_ =>
                {
                    NemoStageStatGetter.AddArtifact(_, artifactId);
                    CloseButtonActive();
                });
            });
            closeButton.onClick.AddListener(() =>
            {
                EndEvent();
            });
        
        
    }*/

    public void End()
    {
        EndEvent();
    }
}
