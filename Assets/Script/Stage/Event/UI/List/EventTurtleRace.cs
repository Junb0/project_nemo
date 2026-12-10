using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;
using TMPro;
using DG.Tweening;

public class EventTurtleRace : StageEventObjUI
{
    [SerializeField] private Button YesButton;
    [SerializeField] private Button NoButton;
    [SerializeField] private Button MiddleButton;
    [SerializeField] private GameObject[] firstObjects;
    [SerializeField] private GameObject[] secondObjects;

    [SerializeField] private GameObject[] turtles;
    [SerializeField] private GameObject myTurtleArrow;
    [SerializeField] private GameObject FinishUI;

    public override void SelectUI()
    {
        Page1();
        YesButton.onClick.RemoveAllListeners();
        YesButton.onClick.AddListener(() =>
        {
            result.id = 0;
            result.isSuccess = StageSeedSystem.RandomInt(0, 10) < 8;
            Page2();
        });

        MiddleButton.onClick.RemoveAllListeners();
        MiddleButton.onClick.AddListener(() =>
        {
            result.id = 1;
            result.isSuccess = StageSeedSystem.RandomInt(0, 10) < 8;
            Page2();
        });
        NoButton.onClick.RemoveAllListeners();
        NoButton.onClick.AddListener(() =>
        {
            result.id = 2;
            result.isSuccess = StageSeedSystem.RandomInt(0, 10) < 8;
            Page2();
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
    public void Page2()//이것도 일반화 시키기
    {
        eventState = EventState.Processing;
        foreach (var obj in firstObjects)
        {
            obj.SetActive(false);
        }
        foreach (var obj in secondObjects)
        {
            obj.SetActive(true);
        }
        turtles[0].transform.localPosition = new Vector3(-469.42f, 117.56f, 0);
        turtles[1].transform.localPosition = new Vector3(-469.42f, 0f, 0);
        turtles[2].transform.localPosition = new Vector3(-469.42f, -117.56f, 0);
        StartCoroutine(TurtleMove());
    }
    public IEnumerator TurtleMove()
    {

        myTurtleArrow.transform.parent = turtles[result.id].transform;
        myTurtleArrow.transform.localPosition = new Vector3(0, 120f, 0);

        List<int> moves = new List<int>();
        List<int> dis = new List<int>() { 0,0,0};

        for (int i = 0; i < 1000; i++)
        {
            int move1 = StageSeedSystem.RandomInt(-80, 100);
            int move2 = StageSeedSystem.RandomInt(-80, 100);
            int move3 = StageSeedSystem.RandomInt(-80, 100);

            if (moves.Count >= 3)
            {
                move1 = Mathf.Max(moves[moves.Count - 3] + move1, 0);
                move2 = Mathf.Max(moves[moves.Count - 2] + move2, 0);
                move3 = Mathf.Max(moves[moves.Count - 1] + move3, 0);
            }
            else
            {
                move1 = Mathf.Max(move1, 0);
                move2 = Mathf.Max(move2, 0);
                move3 = Mathf.Max(move3, 0);
            }

            moves.Add(move1);
            moves.Add(move2);
            moves.Add(move3);

            dis[0] += move1;
            dis[1] += move2;
            dis[2] += move3;

            if (dis[0] >= 1000 || dis[1] >= 1000 || dis[2] >= 1000)
                break;
        }
        
        float startX = turtles[0].transform.position.x;
        float finishX = FinishUI.transform.position.x;
        float distance = finishX - startX;
        float oneBlock = distance / 1000f;
        for (int i = 0; i < moves.Count / 3; i++)
        {
            turtles[0].transform.DOMoveX(turtles[0].transform.position.x + moves[i * 3] * oneBlock, 1f).SetEase(Ease.Linear);
            turtles[1].transform.DOMoveX(turtles[1].transform.position.x + moves[i * 3 + 1] * oneBlock, 1f).SetEase(Ease.Linear);
            turtles[2].transform.DOMoveX(turtles[2].transform.position.x + moves[i * 3 + 2] * oneBlock, 1f).SetEase(Ease.Linear);
            yield return new WaitForSeconds(1f);
        }
        int winTurtle = 0;
        int winTurtleDis = 0;
        for (int i = 0; i < 3; i++)
        {
            if (dis[i] > winTurtleDis)
            {
                winTurtle = i;
                winTurtleDis = dis[i];
            }
        }

        if (winTurtle == result.id)
        {
            result.isSuccess = true;
        }
        else
        {
            result.isSuccess = false;
        }

        for (int i = 0; i < 3; i++)
            {
                if (winTurtle != i)
                {
                    turtles[i].transform.DOMoveY(1000f, 1f).SetEase(Ease.Linear);
                    turtles[i].transform.DORotate(new Vector3(0, 0, 1080), 1f, RotateMode.LocalAxisAdd).SetEase(Ease.Linear);
                }
            }

        yield return new WaitForSeconds(2f);

        ShowEventProgressUI();
    }
    public override void ResultUI()
    {
        if (result.id == 0)
        {
            if (result.isSuccess)
            {
                List<IResultObj> resultList = new List<IResultObj>();
                for (int i = 0; i < 2; i++)
                {
                    ArtifactInfoDB artifactInfo = DatabaseCenter.Get<ArtifactInfoDB>();
                    ArtifactInfoDB.Artifact[] artifacts;
                    int r = StageSeedSystem.RandomInt(0, 100);
                    if (r < 80)
                        artifacts = artifactInfo.GetArtifactsToGrade(3);
                    else
                        artifacts = artifactInfo.GetArtifactsToGrade(4);
                    resultList.Add(new StageResultArtifact.ArtifactData
                    {
                        id = artifacts[StageSeedSystem.RandomInt(0, artifacts.Length)].id,
                    });
                }
                eventResultObj.Init(SteamText.T("stage.EventTurtleRace.1"), SteamText.T("stage.EventTurtleRace.2"), true, resultList: resultList);
            }
            else
            {
                eventResultObj.Init(SteamText.T("stage.EventTurtleRace.1"), SteamText.T("stage.EventTurtleRace.3"), false);
            }
        }
        else if (result.id == 1)
        {
            if (result.isSuccess)
            {
                List<IResultObj> resultList = new List<IResultObj>();
                for (int i = 0; i < 2; i++)
                {
                    BlessingRarity blessingRarity = BlessingRarity.Legendary;

                    StageBlessing[] blessing = StageBinder.stageBlessingController.GetBlessingsToRarity(blessingRarity, true);
                    resultList.Add(new StageResultBlessing.BlessingData
                    {
                        id = blessing[StageSeedSystem.RandomInt(0, blessing.Length)].Id,
                    });
                }
                eventResultObj.Init(SteamText.T("stage.EventTurtleRace.1"), SteamText.T("stage.EventTurtleRace.4"), true, resultList: resultList);
            }
            else
            {
                eventResultObj.Init(SteamText.T("stage.EventTurtleRace.1"), SteamText.T("stage.EventTurtleRace.5"), false);
            }
        }
        else if (result.id == 2)
        {
            if (result.isSuccess)
            {
                List<IResultObj> resultList = new List<IResultObj>();
                resultList.Add(new StageResultTrait.TraitData
                {
                    id = 0,
                    random = true,
                    level = 3
                });
                eventResultObj.Init(SteamText.T("stage.EventTurtleRace.1"), SteamText.T("stage.EventTurtleRace.6"), true, resultList: resultList);
            }
            else
            {
                eventResultObj.Init(SteamText.T("stage.EventTurtleRace.1"), SteamText.T("stage.EventTurtleRace.7"), false);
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
