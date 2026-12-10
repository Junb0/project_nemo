using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;
using TMPro;
using DG.Tweening;
public class EventCreateHwache : StageEventObjUI
{
    [SerializeField] private Button YesButton;
    [SerializeField] private GameObject[] scene;
    //0 = Select,
    //1 = Spin

    [Header("Spin UI")]
    [SerializeField] private Button SpinYesButton;
    [SerializeField] private GameObject spineObject;
    [Header("Drink UI")]
    [SerializeField] private Button DrinkYesButton;
    [SerializeField] private Button DrinkNoButton;
    [Header("Eat UI")]
    [SerializeField] private Button EatYesButton;
    [SerializeField] private Button EatNoButton;
    [SerializeField] private TMP_Text descText;
    [SerializeField] private TMP_Text yesButtonText;
    [SerializeField] private TMP_Text noButtonText;

    private string[] foodTexts => new string[]
    {
        SteamText.T("stage.EventCreateHwache.1"),
        SteamText.T("stage.EventCreateHwache.2"),
        SteamText.T("stage.EventCreateHwache.3")
    };
    private string[] drinkTexts => new string[]
    {
        SteamText.T("stage.EventCreateHwache.4"),
        SteamText.T("stage.EventCreateHwache.5")
    };
    private string[] eatTexts => new string[]
    {
        SteamText.T("stage.EventCreateHwache.6"),
        SteamText.T("stage.EventCreateHwache.7")
    };
    private int[] foodPower = new int[]
    {
        30,
        50,
        100
    };
    public class Result
    {
        public int food;//0파인애플, 1네모장미, 2정령의이끼
        public int drink;//1초강력콜라, 0미친녹차
        public int eat;//1다같이, 0가위바위보
    }
    public Result resultValue;
    public override void SelectUI()
    {
        for(int i = 1; i < scene.Length; i++)
        {
            scene[i].SetActive(false);
        }
        resultValue = new Result();
        YesButton.onClick.RemoveAllListeners();
        YesButton.onClick.AddListener(() =>
        {
            scene[0].SetActive(false);
            scene[1].SetActive(true);
            SpinUI();
        });
    }
    public override Button GetMainButton()
    {
        return YesButton;
    }
    public void SpinUI()
    {
        SpinYesButton.gameObject.SetActive(false);
        spineObject.transform.localRotation = Quaternion.Euler(0, 0, 0);
        int rand = StageSeedSystem.RandomInt(0, 100);
        if (rand < 15)
        {
            rand = 27;
            resultValue.food = 2;
        }
        else if (rand < 50)
        {
            rand = 120;
            resultValue.food = 1;
        }
        else
        {
            rand = 270;
            resultValue.food = 0;
        }
        spineObject.transform.DOLocalRotate(new Vector3(0, 0, 3600+rand), 4f, RotateMode.FastBeyond360).OnComplete(() =>
        {
            SpinYesButton.gameObject.SetActive(true);
            SpinYesButton.onClick.RemoveAllListeners();
            SpinYesButton.onClick.AddListener(() =>
            {
                scene[1].SetActive(false);
                scene[2].SetActive(true);
                DrinkUI();
            });
        });
    }
    public void DrinkUI()
    {
        DrinkYesButton.onClick.RemoveAllListeners();
        DrinkYesButton.onClick.AddListener(() =>
        {
            resultValue.drink = 1;
            scene[2].SetActive(false);
            scene[3].SetActive(true);
            EatUI();
        });

        DrinkNoButton.onClick.RemoveAllListeners();
        DrinkNoButton.onClick.AddListener(() =>
        {
            resultValue.drink = 0;
            scene[2].SetActive(false);
            scene[3].SetActive(true);
            EatUI();
        });
    }
    public void EatUI()
    {
        descText.text = "<b>"+foodTexts[resultValue.food] + SteamText.T("stage.EventCreateHwache.8") + drinkTexts[resultValue.drink] + SteamText.T("stage.EventCreateHwache.9");
        yesButtonText.text = SteamText.T("stage.EventCreateHwache.10") + ((resultValue.drink == 0) ? SteamText.T("stage.EventCreateHwache.11") : SteamText.T("stage.EventCreateHwache.12")) + " +" + foodPower[resultValue.food]+"%";
        noButtonText.text = SteamText.T("stage.EventCreateHwache.13") + ((resultValue.drink == 0) ? SteamText.T("stage.EventCreateHwache.11") : SteamText.T("stage.EventCreateHwache.12")) + " +" + foodPower[resultValue.food] * 2 + "%";
        EatYesButton.onClick.RemoveAllListeners();
        EatYesButton.onClick.AddListener(() =>
        {
            resultValue.eat = 1;
            scene[3].SetActive(false);
            result.isSuccess = true;
            ShowEventProgressUI();
        });

        EatNoButton.onClick.RemoveAllListeners();
        EatNoButton.onClick.AddListener(() =>
        {
            resultValue.eat = 0;
            scene[3].SetActive(false);
            result.isSuccess = true;
            ShowEventProgressUI();
        });
    }

    public override void ResultUI()
    {
        List<IResultObj> resultList = new List<IResultObj>();
        
        int pos = StageSeedSystem.RandomInt(0, StageBinder.namoDeckCreate.GetNemoCount());
        int id = StageBinder.namoDeckCreate.DeckNamoList[pos].GetId();
        if( resultValue.eat == 0)
        {
            resultList.Add(new StageResultNemo.NemoData
            {
                id = id,
                isAll = false,
                type = (resultValue.drink == 0) ? StatType.FinalHp : StatType.FinalDamage,
                value = foodPower[resultValue.food] * 2 / 100f,
                plus = true,
                pos = pos
            });
        }
        else
        {
        resultList.Add(new StageResultNemo.NemoData
        {
            id = 0,
            isAll = true,
            type = (resultValue.drink == 0) ? StatType.FinalHp : StatType.FinalDamage,
            value = foodPower[resultValue.food] * ((resultValue.eat == 1) ? 1 : 2) / 100f,
            plus = true
        });
        }
        eventResultObj.Init(SteamText.T("stage.EventCreateHwache.14"), SteamText.T("stage.EventCreateHwache.15"), true, resultList: resultList);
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
