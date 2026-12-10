using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;
using TMPro;
using System;

public class EventOilManGift : StageEventObjUI
{
    [SerializeField] private Button YesButton;

    [SerializeField] private ArtifactIconButton[] artifactIconButtons;
    [SerializeField] private ArtifactImageIcon[] artifactImageIcons;
    [SerializeField] private Button[] artifactButtons;

    [Header("Reload Scene")]
    [SerializeField] private TMP_Text reloadText;
    [SerializeField] private Button reloadNextButton;
    [SerializeField] private GameObject[] scene;


    private int[] artifactIds = new int[3];
    private int reloadCount = 5;

    private IDisposable autoSubscription;



    int type = 0;
    public override void SelectUI()
    {
        for (int i = 0; i < 3; i++)
        {
            artifactIconButtons[i].gameObject.SetActive(false);
            artifactImageIcons[i].gameObject.SetActive(false);
            artifactButtons[i].gameObject.SetActive(false);
            artifactIds[i] = 0;
        }
        YesButton.onClick.RemoveAllListeners();
        YesButton.onClick.AddListener(() =>
        {
            scene[0].SetActive(false);
            scene[1].SetActive(true);
            SelectArtifactUI();
        });
    }
    public void SelectArtifactUI()
    {
        for (int i = 0; i < artifactIconButtons.Length; i++)
        {
            artifactIconButtons[i].gameObject.SetActive(true);
            artifactButtons[i].gameObject.SetActive(true);
        }
        ArtifactInfoDB.Artifact[][] arr = new ArtifactInfoDB.Artifact[5][];
        for (int i = 0; i < 5; i++)
        {
            arr[i] = DatabaseCenter.Get<ArtifactInfoDB>().GetArtifactsToGrade(i);
        }
        reloadText.text = SteamText.T("stage.EventOilManGift.1", reloadCount);
        for (int i = 0; i < 3; i++)
        {
            int tier = 1;
            int r = StageSeedSystem.RandomInt(0, 100);
            {
                if (r < 20)
                    tier = 4; //유물
                else if (r < 60)
                    tier = 3; //전설
                else
                    tier = 2; //희귀
            }
            int id = arr[tier][StageSeedSystem.RandomInt(0, arr[tier].Length)].id;
            artifactIds[i] = id;
            artifactIconButtons[i].SetId(id, EnchantManager.GetEnchantData());
            artifactImageIcons[i].SetId(id, EnchantManager.GetEnchantData());
            artifactButtons[i].onClick.RemoveAllListeners();
            int index = i;
            artifactButtons[i].onClick.AddListener(() =>
            {
                if (reloadCount > 0)
                {
                    reloadCount--;
                    reloadText.text = SteamText.T("stage.EventOilManGift.1", reloadCount);
                    int tier = 1;
                    int r = StageSeedSystem.RandomInt(0, 100);
                    {
                        if (r < 10)
                            tier = 4; //유물
                        else if (r < 30)
                            tier = 3; //전설
                        else if (r < 60)
                            tier = 2; //희귀
                        else
                            tier = 0; //일반
                    }
                    int id = arr[tier][StageSeedSystem.RandomInt(0, arr[tier].Length)].id;
                    artifactIds[index] = id;
                    artifactIconButtons[index].SetId(id, EnchantManager.GetEnchantData());
                    artifactImageIcons[index].SetId(id, EnchantManager.GetEnchantData());
                }
            });
        }
        reloadNextButton.onClick.RemoveAllListeners();
        reloadNextButton.onClick.AddListener(() =>
        {
            if(autoSubscription != null)
            {
                autoSubscription.Dispose();
                autoSubscription = null;
            }
            scene[0].SetActive(false);
            scene[1].SetActive(false);
            result.id = 0;
            result.isSuccess = true;
            ShowEventProgressUI();
        }
        );

        autoSubscription = AutoSystem.GetAutoIngameSystem().onAutoReturnSubject.Subscribe(_ =>
        {
            if(_.type != AutoDataType.EVENT_OTHER)
            {
                return;
            }
            ArtifactInfoDB artifactInfoDB = DatabaseCenter.Get<ArtifactInfoDB>();
            int idx = -1;
            for(int i = 0; i < 3; i++)
            {
                if(artifactInfoDB.ArtifactDic[artifactIds[i]].grade >= 3)
                {
                    continue;
                }
                idx = i;
            }
            if(idx != -1 && reloadCount > 0)
            {
                artifactButtons[idx].onClick.Invoke();
                EventBroadcaster.Broadcast<AutoDataEventOther>(new AutoDataEventOther
                {
                    autoDataType = AutoDataType.EVENT_OTHER
                });
            }
            else
            {
                reloadNextButton.onClick.Invoke();
            }
        }).AddTo(this);

        EventBroadcaster.Broadcast<AutoDataEventOther>(new AutoDataEventOther
        {
            autoDataType = AutoDataType.EVENT_OTHER
        });
    }
    public override Button GetMainButton()
    {
        return YesButton;
    }
    public override void ResultUI()
    {

        List<IResultObj> resultList = new List<IResultObj>();
        resultList.Add(new StageResultArtifact.ArtifactData
        {
            id = artifactIds[0]
        });
        resultList.Add(new StageResultArtifact.ArtifactData
        {
            id = artifactIds[1]
        });
        resultList.Add(new StageResultArtifact.ArtifactData
        {
            id = artifactIds[2]
        });
            
        eventResultObj.Init(SteamText.T("stage.EventOilManGift.2"), SteamText.T("stage.EventOilManGift.3"), true, resultList: resultList);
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