using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;
using TMPro;

public class EventUpgradeTube : StageEventObjUI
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


    private int tubeLevel = 0;

    public override void SelectUI()
    {
        YesButton.onClick.RemoveAllListeners();
        YesButton.onClick.AddListener(() =>
        {
            scene[0].SetActive(false);
            scene[1].SetActive(true);
            SelectUpgradeUI();
        });
    }
    public void SelectUpgradeUI()
    {
        int[] tubeTable = { 90, 85, 80, 75 };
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
            descText.text = "모든 네모\n<sprite=1>근력 +15%\n<sprite=3>생명력 +15%";
        }
        else if (tubeLevel == 1)
        {
            descText.text = "모든 네모\n<sprite=0>공격력 +20%<sprite=2>체력 +20%\n<sprite=1>근력 +20%<sprite=3>생명력 +20%";
        }
        else if (tubeLevel == 2)
        {
            descText.text = "모든 네모\n<sprite=0>공격력 +20%<sprite=2>체력 +20%\n<sprite=1>근력 +50%<sprite=3>생명력 +30%";
        }
        else if (tubeLevel == 3)
        {
            descText.text = "모든 네모\n<sprite=0>공격력 +40%<sprite=2>체력 +40%\n<sprite=1>근력 +80%<sprite=3>생명력 +40%";
        }
        else if (tubeLevel == 4)
        {
            descText.text = "모든 네모\n<sprite=0>공격력 +40%<sprite=2>체력 +40%\n<sprite=1>근력 +120%<sprite=3>생명력 +50%";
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
        });

        UpgradeButton.onClick.RemoveAllListeners();
        UpgradeButton.onClick.AddListener(() =>
        {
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
                
            }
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
                    type = StatType.FinalDamage,
                    value = 0.15f,
                    plus = true
                });
                resultList.Add(new StageResultNemo.NemoData
                {
                    id = 0,
                    isAll = true,
                    type = StatType.FinalHp,
                    value = 0.15f,
                    plus = true
                });
            }
            else if (tubeLevel == 1)
            {
                resultList.Add(new StageResultNemo.NemoData
                {
                    id = 0,
                    isAll = true,
                    type = StatType.FinalDamage,
                    value = 0.2f,
                    plus = true
                });
                resultList.Add(new StageResultNemo.NemoData
                {
                    id = 0,
                    isAll = true,
                    type = StatType.FinalHp,
                    value = 0.2f,
                    plus = true
                });
                resultList.Add(new StageResultNemo.NemoData
                {
                    id = 0,
                    isAll = true,
                    type = StatType.Damage,
                    value = 1,
                    plus = true
                });
                resultList.Add(new StageResultNemo.NemoData
                {
                    id = 0,
                    isAll = true,
                    type = StatType.Hp,
                    value = 1,
                    plus = true
                });
            }
            else if (tubeLevel == 2)
            {
                resultList.Add(new StageResultNemo.NemoData
                {
                    id = 0,
                    isAll = true,
                    type = StatType.FinalDamage,
                    value = 0.5f,
                    plus = true
                });
                resultList.Add(new StageResultNemo.NemoData
                {
                    id = 0,
                    isAll = true,
                    type = StatType.FinalHp,
                    value = 0.3f,
                    plus = true
                });
                resultList.Add(new StageResultNemo.NemoData
                {
                    id = 0,
                    isAll = true,
                    type = StatType.Damage,
                    value = 1,
                    plus = true
                });
                resultList.Add(new StageResultNemo.NemoData
                {
                    id = 0,
                    isAll = true,
                    type = StatType.Hp,
                    value = 1,
                    plus = true
                });
            }
            else if (tubeLevel == 3)
            {
                resultList.Add(new StageResultNemo.NemoData
                {
                    id = 0,
                    isAll = true,
                    type = StatType.FinalDamage,
                    value = 0.8f,
                    plus = true
                });
                resultList.Add(new StageResultNemo.NemoData
                {
                    id = 0,
                    isAll = true,
                    type = StatType.FinalHp,
                    value = 0.4f,
                    plus = true
                });
                resultList.Add(new StageResultNemo.NemoData
                {
                    id = 0,
                    isAll = true,
                    type = StatType.Damage,
                    value = 2,
                    plus = true
                });
                resultList.Add(new StageResultNemo.NemoData
                {
                    id = 0,
                    isAll = true,
                    type = StatType.Hp,
                    value = 2,
                    plus = true
                });
            }
            else if (tubeLevel == 4)
            {
                resultList.Add(new StageResultNemo.NemoData
                {
                    id = 0,
                    isAll = true,
                    type = StatType.FinalDamage,
                    value = 1.2f,
                    plus = true
                });
                resultList.Add(new StageResultNemo.NemoData
                {
                    id = 0,
                    isAll = true,
                    type = StatType.FinalHp,
                    value = 0.5f,
                    plus = true
                });
                resultList.Add(new StageResultNemo.NemoData
                {
                    id = 0,
                    isAll = true,
                    type = StatType.Damage,
                    value = 2,
                    plus = true
                });
                resultList.Add(new StageResultNemo.NemoData
                {
                    id = 0,
                    isAll = true,
                    type = StatType.Hp,
                    value = 2,
                    plus = true
                });
            }

            eventResultObj.Init("최강의 튜브를 만들자", "튜브를 성공적으로 만들었습니다!", true, resultList: resultList);
        }
        else
        {
            eventResultObj.Init("최강의 튜브를 만들자", "튜브가 터져버렸습니다...", false);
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