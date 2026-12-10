using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;
using TMPro;

public class EventShineTree : StageEventObjUI
{
    [SerializeField] private Button YesButton;
    [SerializeField] private Button NoButton;

    int type = 0;
    public override void SelectUI()
    {
        BindSureChoice(YesButton, 0);

        BindSureChoice(NoButton, 1);
    }
    public override Button GetMainButton()
    {
        return YesButton;
    }
    public override void ResultUI()
    {
        if (result.id == 0)
        {
            List<IResultObj> resultList = new List<IResultObj>();

            resultList.Add(new StageResultNemo.NemoData
            {
                id = 0,
                isAll = true,
                type = StatType.Damage,
                value = 50,
                plus = true
            });

            eventResultObj.Init(SteamText.T("stage.EventShineTree.1"), SteamText.T("stage.EventShineTree.2"), true, resultList: resultList);
        }
        else if (result.id == 1)
        {
            List<IResultObj> resultList = new List<IResultObj>();
            int[] listI = new int[]{20,60,80,100};
            resultList.Add(new StageResultNemo.NemoData
            {
                id = 0,
                isAll = true,
                type = StatType.Damage,
                value = listI[StageSeedSystem.RandomInt(0, listI.Length)],
                plus = true
            });

            eventResultObj.Init(SteamText.T("stage.EventShineTree.1"), SteamText.T("stage.EventShineTree.3"), true, resultList: resultList);
        }
    }
    /*
    public override void ResultUI()
    {
        if (type == 0)
        {
            resultText.text = "잘 익은 열매를 조심스레 땄습니다.";
            descText.text = "모든 네모의 공격력↑";
            for (int i = 0; i < StageBinder.namoDeckCreate.DeckNamoList.Count; i++)
            {
                NemoStageStatGetter.AddStatPoint(i, StatType.Damage);
            }
        }
        else if (type == 2)
        {
            resultText.text = "빛나는 열매를 조심스레 땄습니다.";
            descText.text = "모든 네모의 공격력 x 1.1";
            for (int i = 0; i < StageBinder.namoDeckCreate.DeckNamoList.Count; i++)
            {
                NemoStageStatGetter.AddStat(i, StatType.FinalDamage, 0.1f);
            }
        }
        CloseButtonActive();
    }*/

    public void End()
    {
        EndEvent();
    }
}
