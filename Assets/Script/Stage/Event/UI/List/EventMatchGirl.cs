using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;
using TMPro;

public class EventMatchGirl : StageEventObjUI
{
    [SerializeField] private Button YesButton;
    [SerializeField] private Button NoButton;

    [SerializeField] private BlessingIconButton[] blessingIconButtons;
    [SerializeField] private BlessingImageIcon[] blessingImageIcons;
    [SerializeField] private Button[] blessingButtons;

    [SerializeField] private GameObject[] page1Objects;
    [SerializeField] private GameObject[] page2Objects;


    int type = 0;
    bool isEnd = false;
    public override void SelectUI()
    {
        isEnd = false;
        BindSureChoice(YesButton, 0);

        BindChanceChoice(NoButton, 1, 70);
    }
    public override Button GetMainButton()
    {
        return YesButton;
    }
    public StageBlessing[] ShuffleBlessings(StageBlessing[] blessings)
    {
        for (int i = 0; i < blessings.Length; i++)
        {
            int r = StageSeedSystem.RandomInt(i, blessings.Length);
            StageBlessing temp = blessings[i];
            blessings[i] = blessings[r];
            blessings[r] = temp;
        }
        return blessings;
    }

    public override void ResultUI()
    {

        if (result.id == 0)
        {
            int count = 2;
            for (int i = 0; i < page1Objects.Length; i++)
            {
                page1Objects[i].SetActive(true);
            }
            StageBlessing[] blessCommon = StageBinder.stageBlessingController.GetBlessingsToRarity(BlessingRarity.Common);
            StageBlessing[] blessEpic = StageBinder.stageBlessingController.GetBlessingsToRarity(BlessingRarity.Epic);
            StageBlessing[] blessLegendary = StageBinder.stageBlessingController.GetBlessingsToRarity(BlessingRarity.Legendary);
            blessCommon = ShuffleBlessings(blessCommon);
            blessEpic = ShuffleBlessings(blessEpic);
            blessLegendary = ShuffleBlessings(blessLegendary);

            StageBlessing[] blessing = new StageBlessing[count];
            (int, int, int) countBless = (0, 0, 0);
            for (int i = 0; i < count; i++)
            {
                int r = StageSeedSystem.RandomInt(0, 100);
                if (r < 40)
                {
                    if (blessCommon.Length > countBless.Item1)
                    {
                        blessing[i] = blessCommon[countBless.Item1++];
                    }
                    else
                    {
                        blessing[i] = StageBinder.stageBlessingController.DefaultBlessing(BlessingRarity.Common);
                    }
                }
                else if (r < 70)
                {
                    if (blessEpic.Length > countBless.Item2)
                    {
                        blessing[i] = blessEpic[countBless.Item2++];
                    }
                    else
                    {
                        blessing[i] = StageBinder.stageBlessingController.DefaultBlessing(BlessingRarity.Epic);
                    }
                }
                else
                {
                    if (blessLegendary.Length > countBless.Item3)
                    {
                        blessing[i] = blessLegendary[countBless.Item3++];
                    }
                    else
                    {
                        blessing[i] = StageBinder.stageBlessingController.DefaultBlessing(BlessingRarity.Legendary);
                    }
                }
            }

            for (int i = 0; i < count; i++)
            {
                blessingButtons[i].gameObject.SetActive(true);
                blessingIconButtons[i].gameObject.SetActive(true);
                blessingImageIcons[i].gameObject.SetActive(true);
                int id = blessing[i].Id;
                blessingIconButtons[i].SetId(id);
                blessingImageIcons[i].SetId(id);
                blessingButtons[i].onClick.RemoveAllListeners();
                blessingButtons[i].onClick.AddListener(() =>
                {
                    isEnd = true;
                    List<IResultObj> resultList = new List<IResultObj>();
                    resultList.Add(new StageResultBlessing.BlessingData
                    {
                        id = id
                    });
                    for (int j = 0; j < page1Objects.Length; j++)
                    {
                        page1Objects[j].SetActive(false);
                    }
                    for (int j = 0; j < page2Objects.Length; j++)
                    {
                        page2Objects[j].SetActive(true);
                    }
                    eventResultObj.Init(SteamText.T("stage.EventMatchGirl.1"), SteamText.T("stage.EventMatchGirl.2"), true, resultList: resultList);
                });
            }
            AutoSystem.GetAutoIngameSystem().onAutoReturnSubject.Take(1).Subscribe(_ =>
            {
                if(!isEnd)
                blessingButtons[0].onClick.Invoke();
            }).AddTo(this);

            EventBroadcaster.Broadcast<AutoDataEventOther>(new AutoDataEventOther
            {
                autoDataType = AutoDataType.EVENT_OTHER
            });

            for(int i=count;i<5;i++)
            {
                blessingButtons[i].gameObject.SetActive(false);
                blessingIconButtons[i].gameObject.SetActive(false);
                blessingImageIcons[i].gameObject.SetActive(false);
            }
            eventResultObj.Init(SteamText.T("stage.EventMatchGirl.1"), SteamText.T("stage.EventMatchGirl.3"), true, isAutoNext: false);

            for (int i = 0; i < page2Objects.Length; i++)
            {
                page2Objects[i].SetActive(false);
            }

        }
        else if (result.id == 1)
        {
            if (result.isSuccess)
            {
                int count = 5;
                for (int i = 0; i < page1Objects.Length; i++)
                {
                    page1Objects[i].SetActive(true);
                }
                StageBlessing[] blessCommon = StageBinder.stageBlessingController.GetBlessingsToRarity(BlessingRarity.Common);
            StageBlessing[] blessEpic = StageBinder.stageBlessingController.GetBlessingsToRarity(BlessingRarity.Epic);
            StageBlessing[] blessLegendary = StageBinder.stageBlessingController.GetBlessingsToRarity(BlessingRarity.Legendary);
            blessCommon = ShuffleBlessings(blessCommon);
            blessEpic = ShuffleBlessings(blessEpic);
            blessLegendary = ShuffleBlessings(blessLegendary);

            StageBlessing[] blessing = new StageBlessing[count];
            (int, int, int) countBless = (0, 0, 0);
            for (int i = 0; i < count; i++)
            {
                int r = StageSeedSystem.RandomInt(0, 100);
                if (r < 40)
                {
                    if (blessCommon.Length > countBless.Item1)
                    {
                        blessing[i] = blessCommon[countBless.Item1++];
                    }
                    else
                    {
                        blessing[i] = StageBinder.stageBlessingController.DefaultBlessing(BlessingRarity.Common);
                    }
                }
                else if (r < 70)
                {
                    if (blessEpic.Length > countBless.Item2)
                    {
                        blessing[i] = blessEpic[countBless.Item2++];
                    }
                    else
                    {
                        blessing[i] = StageBinder.stageBlessingController.DefaultBlessing(BlessingRarity.Epic);
                    }
                }
                else
                {
                    if (blessLegendary.Length > countBless.Item3)
                    {
                        blessing[i] = blessLegendary[countBless.Item3++];
                    }
                    else
                    {
                        blessing[i] = StageBinder.stageBlessingController.DefaultBlessing(BlessingRarity.Legendary);
                    }
                }
            }

            for (int i = 0; i < count; i++)
            {
                blessingButtons[i].gameObject.SetActive(true);
                blessingIconButtons[i].gameObject.SetActive(true);
                blessingImageIcons[i].gameObject.SetActive(true);
                int id = blessing[i].Id;
                blessingIconButtons[i].SetId(id);
                blessingImageIcons[i].SetId(id);
                blessingButtons[i].onClick.RemoveAllListeners();
                blessingButtons[i].onClick.AddListener(() =>
                {
                    isEnd = true;
                    List<IResultObj> resultList = new List<IResultObj>();
                    resultList.Add(new StageResultBlessing.BlessingData
                    {
                        id = id
                    });
                    for (int j = 0; j < page1Objects.Length; j++)
                    {
                        page1Objects[j].SetActive(false);
                    }
                    for (int j = 0; j < page2Objects.Length; j++)
                    {
                        page2Objects[j].SetActive(true);
                    }
                    eventResultObj.Init(SteamText.T("stage.EventMatchGirl.1"), SteamText.T("stage.EventMatchGirl.4"), true, resultList: resultList);
                });
            }
            for(int i=count;i<5;i++)
            {
                blessingButtons[i].gameObject.SetActive(false);
                blessingIconButtons[i].gameObject.SetActive(false);
                blessingImageIcons[i].gameObject.SetActive(false);
            }
            eventResultObj.Init(SteamText.T("stage.EventMatchGirl.1"), SteamText.T("stage.EventMatchGirl.3"), true);

            for (int i = 0; i < page2Objects.Length; i++)
            {
                page2Objects[i].SetActive(false);
            }

            }
            else
            {
                eventResultObj.Init(SteamText.T("stage.EventMatchGirl.1"), SteamText.T("stage.EventMatchGirl.5"), false);
            }
        }
    }
    /*
    public override void ResultUI()
    {
        if (type == 0)
        {
            if (Random.Range(0, 10) < 3)
            {
                resultText.text = "성공";
                descText.text = "섬세한 상자를 열어 값진 보물을 획득했습니다.";

                int id = 0;
                if (Random.Range(0, 10) < 3)
                {
                    ArtifactInfoDB.Artifact[] arr = DatabaseCenter.Get<ArtifactInfoDB>().GetArtifactsToGrade(3);
                    id = arr[Random.Range(0, arr.Length)].id;
                }//전설
                else
                {
                    ArtifactInfoDB.Artifact[] arr = DatabaseCenter.Get<ArtifactInfoDB>().GetArtifactsToGrade(2);
                    id = arr[Random.Range(0, arr.Length)].id;
                }
                artifactIconButton.SetId(id);
                artifactImageIcon.SetId(id);

                StageSelectUnitUI stageSelectUnitUI = StageSelectUnitUI.Instance;

                stageSelectUnitUI.SelectUnitArtifact("아티팩트를 착용할 네모를 선택하세요.");
                stageSelectUnitUI.OnClickSubject.Subscribe(_ =>
                {
                    NemoStageStatGetter.AddArtifact(_, id);
                    CloseButtonActive();
                });
            }
            else
            {
                resultText.text = "실패";
                descText.text = "섬세한 상자를 열었으나 아무것도 들어있지 않습니다.";
                artifactIconButton.gameObject.SetActive(false);
                CloseButtonActive();
            }
        }
        else if (type == 1)
        {
            resultText.text = "성공";
            descText.text = "허름한 상자를 열어 보물을 획득했습니다.";

            int id = 0;
            ArtifactInfoDB.Artifact[] arr = DatabaseCenter.Get<ArtifactInfoDB>().GetArtifactsToGrade(0);
            ArtifactInfoDB.Artifact[] arr2 = DatabaseCenter.Get<ArtifactInfoDB>().GetArtifactsToGrade(1);
            //두개 합치기
            ArtifactInfoDB.Artifact[] arr3 = new ArtifactInfoDB.Artifact[arr.Length + arr2.Length];
            for (int i = 0; i < arr.Length; i++)
            {
                arr3[i] = arr[i];
            }
            for (int i = 0; i < arr2.Length; i++)
            {
                arr3[arr.Length + i] = arr2[i];
            }
            //랜덤으로 뽑기
            id = arr3[Random.Range(0, arr3.Length)].id;

            artifactIconButton.SetId(id);
            artifactImageIcon.SetId(id);

            StageSelectUnitUI stageSelectUnitUI = StageSelectUnitUI.Instance;

            stageSelectUnitUI.SelectUnitArtifact("아티팩트를 착용할 네모를 선택하세요.");
            stageSelectUnitUI.OnClickSubject.Subscribe(_ =>
            {
                NemoStageStatGetter.AddArtifact(_, id);
                CloseButtonActive();
            });
        }
    }*/

    public void End()
    {
        EndEvent();
    }
}

/*

List<IResultObj> resultList = new List<IResultObj>();

                int id = 0;
                if (Random.Range(0, 10) < 3)
                {
                    ArtifactInfoDB.Artifact[] arr = DatabaseCenter.Get<ArtifactInfoDB>().GetArtifactsToGrade(3);
                    id = arr[Random.Range(0, arr.Length)].id;
                }//전설
                else
                {
                    ArtifactInfoDB.Artifact[] arr = DatabaseCenter.Get<ArtifactInfoDB>().GetArtifactsToGrade(2);
                    id = arr[Random.Range(0, arr.Length)].id;
                }

                resultList.Add(new StageResultArtifact.ArtifactData
                {
                    id = id
                });

                */