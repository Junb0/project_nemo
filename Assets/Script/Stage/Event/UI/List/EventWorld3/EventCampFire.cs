using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;
using TMPro;

public class EventCampFire : StageEventObjUI
{
    [SerializeField] private Button YesButton;


    [Header("Upgrade Scene")]
    [SerializeField] private Button TakeButton;
    [SerializeField] private Button UpgradeButton;
    [SerializeField] private TMP_Text descText;
    [SerializeField] private TMP_Text persentText;
    [SerializeField] private Image tubeImage;
    [SerializeField] private GameObject[] scene;
    [SerializeField] private Sprite[] tubeSprites;

    
    private System.IDisposable autoSubscription;


    private int tubeLevel = 0;

    public override void SelectUI()
    {
        YesButton.onClick.RemoveAllListeners();
        YesButton.onClick.AddListener(() =>
        {
            scene[0].SetActive(false);
            scene[1].SetActive(true);
            SelectUpgradeUI();


            autoSubscription = AutoSystem.GetAutoIngameSystem().onAutoReturnSubject.Subscribe(_ =>
            {
                if(_.type != AutoDataType.EVENT_OTHER)
                {
                    return;
                }
                if(tubeLevel >= 3)
                {
                    TakeButton.onClick.Invoke();
                }
                else
                {
                    UpgradeButton.onClick.Invoke();
                }
            }).AddTo(this);

        });
    }
    public void SelectUpgradeUI()
    {
        int[] tubeTable = { 80, 80, 80 };
        if(tubeLevel >= tubeTable.Length)
        {
            persentText.gameObject.SetActive(false);
        }
        else
        {
            persentText.gameObject.SetActive(true);
            persentText.text = tubeTable[tubeLevel] + "%";
        }
        if (tubeLevel == 0)
        {
            descText.text = SteamText.T("stage.EventCampFire.1");
        }
        else if (tubeLevel == 1)
        {
            descText.text = SteamText.T("stage.EventCampFire.2");
        }
        else if (tubeLevel == 2)
        {
            descText.text = SteamText.T("stage.EventCampFire.3");
        }
        else if (tubeLevel == 3)
        {
            descText.text = SteamText.T("stage.EventCampFire.4");
            UpgradeButton.gameObject.SetActive(false);
        }

        tubeImage.sprite = tubeSprites[tubeLevel];

        TakeButton.onClick.RemoveAllListeners();
        TakeButton.onClick.AddListener(() =>
        {
            result.id = 0;
            result.isSuccess = true;
            scene[0].SetActive(false);
            scene[1].SetActive(false);
            ShowEventProgressUI();
            autoSubscription?.Dispose();
        });

        UpgradeButton.onClick.RemoveAllListeners();
        UpgradeButton.onClick.AddListener(() =>
        {
            if(tubeLevel >= 3 && eventState != EventState.ChoiceDisplaying)
            {
                return;
            }
            bool upgradeSuccess = false;
            if (StageSeedSystem.RandomInt(0, 100) < tubeTable[tubeLevel])
            {
                upgradeSuccess = true;
            }
            if (upgradeSuccess)
            {
                tubeLevel++;
                SelectUpgradeUI();
            }
            else
            {
            scene[0].SetActive(false);
            scene[1].SetActive(false);
                result.id = 0;
                result.isSuccess = false;
                ShowEventProgressUI();
                autoSubscription?.Dispose();
            }
        });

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
        if (result.isSuccess)
        {
            List<IResultObj> resultList = new List<IResultObj>();
            if (tubeLevel == 0)
            {
                resultList.Add(new StageResultNemo.NemoData
                {
                    id = 0,
                    isAll = true,
                    type = StatType.Damage,
                    value = 40f,
                    plus = true
                });
                resultList.Add(new StageResultNemo.NemoData
                {
                    id = 0,
                    isAll = true,
                    type = StatType.Hp,
                    value = 40f,
                    plus = true
                });
            }
            else if (tubeLevel == 1)
            {
                resultList.Add(new StageResultNemo.NemoData
                {
                    id = 0,
                    isAll = true,
                    type = StatType.Damage,
                    value = 80f,
                    plus = true
                });
                resultList.Add(new StageResultNemo.NemoData
                {
                    id = 0,
                    isAll = true,
                    type = StatType.Hp,
                    value = 80f,
                    plus = true
                });
            }
            else if (tubeLevel == 2)
            {
                resultList.Add(new StageResultNemo.NemoData
                {
                    id = 0,
                    isAll = true,
                    type = StatType.Damage,
                    value = 120f,
                    plus = true
                });
                resultList.Add(new StageResultNemo.NemoData
                {
                    id = 0,
                    isAll = true,
                    type = StatType.Hp,
                    value = 120f,
                    plus = true
                });
            }
            else if (tubeLevel == 3)
            {
                resultList.Add(new StageResultNemo.NemoData
                {
                    id = 0,
                    isAll = true,
                    type = StatType.Damage,
                    value = 160f,
                    plus = true
                });
                resultList.Add(new StageResultNemo.NemoData
                {
                    id = 0,
                    isAll = true,
                    type = StatType.Hp,
                    value = 160f,
                    plus = true
                });
            }

            eventResultObj.Init(SteamText.T("stage.EventCampFire.5"), SteamText.T("stage.EventCampFire.6"), true, resultList: resultList);
        }
        else
        {
            eventResultObj.Init(SteamText.T("stage.EventCampFire.5"), SteamText.T("stage.EventCampFire.7"), false);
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