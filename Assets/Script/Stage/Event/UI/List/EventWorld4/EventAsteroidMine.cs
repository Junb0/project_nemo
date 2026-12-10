using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;
using TMPro;

public class EventAsteroidMine : StageEventObjUI
{
    [SerializeField] private Button MineButton;        // 채굴한다 (현재 후보를 즉시 획득)
    [SerializeField] private Button CheckOtherButton;   // 다른 지점을 확인한다 (그 자리에서 리롤)
    [SerializeField] private ArtifactIconButton artifactIconButton;
    [SerializeField] private ArtifactImageIcon artifactImageIcon;
    [SerializeField] private TMP_Text rerollText;

    private int currentArtifactId;
    private int rerollCount = 10;
    private const int MaxReroll = 10;

    private System.IDisposable autoSubscription;

    public override void SelectUI()
    {
        RollNewArtifact();

        MineButton.onClick.RemoveAllListeners();
        MineButton.onClick.AddListener(() =>
        {
            autoSubscription?.Dispose();
            result.id = 0;
            result.isSuccess = true;
            ShowEventProgressUI();
        });

        CheckOtherButton.onClick.RemoveAllListeners();
        CheckOtherButton.onClick.AddListener(() =>
        {
            if (rerollCount > 0)
            {
                rerollCount--;
                RollNewArtifact();
            }
        });

        autoSubscription = AutoSystem.GetAutoIngameSystem().onAutoReturnSubject.Subscribe(_ =>
        {
            if (_.type != AutoDataType.EVENT_OTHER)
            {
                return;
            }
            // 정책: 유물 등급이면 정지, 아니면 리롤 소진까지 계속
            int grade = DatabaseCenter.Get<ArtifactInfoDB>().ArtifactDic[currentArtifactId].grade;
            if (grade >= 4 || rerollCount <= 0)
            {
                MineButton.onClick.Invoke();
            }
            else
            {
                CheckOtherButton.onClick.Invoke();
                EventBroadcaster.Broadcast<AutoDataEventOther>(new AutoDataEventOther
                {
                    autoDataType = AutoDataType.EVENT_OTHER
                });
            }
        }).AddTo(this);
    }

    // 오토모드에서는 기본 클릭 대신, 후보 확인/리롤을 반복 판단하는 루프를 시작한다.
    public override void TryAuto()
    {
        EventBroadcaster.Broadcast<AutoDataEventOther>(new AutoDataEventOther
        {
            autoDataType = AutoDataType.EVENT_OTHER
        });
    }

    private void RollNewArtifact()
    {
        int r = StageSeedSystem.RandomInt(0, 100);
        int grade;
        if (r < 40) grade = 2;
        else if (r < 80) grade = 3;
        else grade = 4;

        ArtifactInfoDB.Artifact[] arr = DatabaseCenter.Get<ArtifactInfoDB>().GetArtifactsToGrade(grade);
        currentArtifactId = arr[StageSeedSystem.RandomInt(0, arr.Length)].id;

        artifactIconButton.SetId(currentArtifactId, EnchantManager.GetEnchantData());
        artifactImageIcon.SetId(currentArtifactId, EnchantManager.GetEnchantData());
        rerollText.text = SteamText.T("stage.EventAsteroidMine.1", rerollCount, MaxReroll);
    }

    public override Button GetMainButton()
    {
        return MineButton;
    }

    public override void ResultUI()
    {
        List<IResultObj> resultList = new List<IResultObj>();
        resultList.Add(new StageResultArtifact.ArtifactData
        {
            id = currentArtifactId
        });
        eventResultObj.Init(SteamText.T("stage.EventAsteroidMine.2"), SteamText.T("stage.EventAsteroidMine.3"), true, resultList: resultList);
    }

    public void End()
    {
        EndEvent();
    }
}
