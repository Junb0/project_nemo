using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;
using TMPro;
using System.Linq;
using DG.Tweening;

public class EventFineTreasure : StageEventObjUI
{
    [SerializeField] private Button YesButton;


    [Header("Reload Scene")]
    [SerializeField] private StageBlessingOrTrait[] stageObj;
    [SerializeField] private Button reloadNextButton;
    [SerializeField] private GameObject[] scene;


    private int[] objIds = new int[6];
    private bool[] getIds = new bool[6];
    private int getCount = 2;

    public override void SelectUI()
    {
        for (int i = 0; i < 6; i++)
        {
            objIds[i] = 0;
        }
        YesButton.onClick.RemoveAllListeners();
        YesButton.onClick.AddListener(() =>
        {
            scene[0].SetActive(false);
            scene[1].SetActive(true);
            SelectBlessingOrTraitUI();
        });
    }
    public void SelectBlessingOrTraitUI()
    {
        StageBlessing[][] arr = new StageBlessing[3][];
        for (int i = 0; i < 3; i++)
        {
            arr[i] = StageBinder.stageBlessingController.GetBlessingsToRarity(BlessingRarity.Common+i);
        }
        List<int> trait = StageBinder.stageTraitController.GetTraits();

        int countRoop = 0;
        for (int i = 0; i < 6; i++)
        {
            int tier = 1;
            int r = StageSeedSystem.RandomInt(0, 100);
            {
                if (r < 30)
                    tier = 3; //전설축복
                else if (r < 55)
                    tier = 2; //희귀축복
                else if (r < 75)
                    tier = 1; //일반축복
                else
                    tier = 0; //속성
            }
            int temp = 0;
            if (tier > 0)
            {
                if (arr[tier - 1].Length == 0)
                {
                    temp = 133 + tier - 1;
                }
                else
                    temp = arr[tier - 1][StageSeedSystem.RandomInt(0, arr[tier - 1].Length)].Id;
            }
            else
            {
                if (trait.Count == 0)
                {
                    temp = 133;
                    continue;
                }
                else
                    temp = trait[StageSeedSystem.RandomInt(0, trait.Count)];
            }
            if (objIds.Contains(temp) && objIds[i] != 133 && objIds[i] != 134 && objIds[i] != 135)
            {
                Debug.Log($"중복된 아이템이 나왔습니다. 아이템 ID: {objIds[i]}");
                Debug.Log($"현재 objIds: {string.Join(", ", objIds)}");
                if (countRoop < 1000)
                {
                    i--;
                    countRoop++;
                    continue;
                }
            }
            objIds[i] = temp;
            stageObj[i].Init(objIds[i]);
        }
        reloadNextButton.onClick.RemoveAllListeners();
        reloadNextButton.onClick.AddListener(() =>
        {
            if (getCount > 0)
            {
                List<int> temp = new List<int>();
                for (int i = 0; i < 6; i++)
                {
                    if (!getIds[i])
                    {
                        temp.Add(i);
                    }
                }
                if (temp.Count > 0)
                {
                    int index = StageSeedSystem.RandomInt(0, temp.Count);
                    getIds[temp[index]] = true;
                    getCount--;
                    stageObj[temp[index]].gameObject.transform.DOScale(Vector3.one * 1.3f, 0.5f).SetEase(Ease.OutBack);
                }
            }
            else
            {
            scene[0].SetActive(false);
            scene[1].SetActive(false);
            result.id = 0;
            result.isSuccess = true;
            ShowEventProgressUI();
            }
        }
        );
    }
    public override Button GetMainButton()
    {
        return YesButton;
    }
    public override void ResultUI()
    {

        List<IResultObj> resultList = new List<IResultObj>();
        for(int i = 0; i < 6; i++)
        {
            if (getIds[i])
            {
                if (objIds[i] > 50)
                {
                    resultList.Add(new StageResultBlessing.BlessingData
                    {
                        id = objIds[i]
                    });
                }
                else
                {
                    resultList.Add(new StageResultTrait.TraitData
                    {
                        id = objIds[i],
                        level = 1,
                        random = false
                    });
                }
            }
        }
            
        eventResultObj.Init(SteamText.T("stage.EventFineTreasure.1"), SteamText.T("stage.EventFineTreasure.2"), true, resultList: resultList);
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