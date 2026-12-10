using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;
using TMPro;

public class EventPutureCard : StageEventObjUI
{
    [SerializeField] private Button YesButton;
    [SerializeField] private Button NoButton;
    [SerializeField] private Button middleButton;

    int type = 0;
    public override void SelectUI()
    {
        BindSureChoice(YesButton, 0);

        BindSureChoice(NoButton, 2);
        BindSureChoice(middleButton, 1);
    }
    public override Button GetMainButton()
    {
        return NoButton;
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
                type = StatType.Hp,
                value = 100f,
                plus = true
            });

            eventResultObj.Init(SteamText.T("stage.EventPutureCard.1"), SteamText.T("stage.EventPutureCard.2"), true, resultList: resultList);
        }
        else if (result.id == 1)
        {
            List<IResultObj> resultList = new List<IResultObj>();
            resultList.Add(new StageResultNemo.NemoData
            {
                id = 0,
                isAll = true,
                type = StatType.Damage,
                value = 100,
                plus = true
            });

            eventResultObj.Init(SteamText.T("stage.EventPutureCard.1"), SteamText.T("stage.EventPutureCard.3"), true, resultList: resultList);
        }
        else if (result.id == 2)
        {
            int r = StageSeedSystem.RandomInt(0, 11);
            BlessingRarity rarity = BlessingRarity.Legendary;
            if( r < 3)
                rarity = BlessingRarity.Legendary;
            else if (r < 7)
                rarity = BlessingRarity.Epic;
            else
                rarity = BlessingRarity.Common;
            StageBlessing[] blessing = StageBinder.stageBlessingController.GetBlessingsToRarity(rarity,true);
            List<IResultObj> resultList = new List<IResultObj>();
            resultList.Add(new StageResultBlessing.BlessingData
            {
                id = blessing[StageSeedSystem.RandomInt(0, blessing.Length)].Id,
            });
            eventResultObj.Init(SteamText.T("stage.EventPutureCard.1"), SteamText.T("stage.EventPutureCard.4"), true , resultList: resultList);
        }
    }
    /*
    public override void ResultUI()
    {
        if (type == 0)
        {
            resultText.text = "태양의 카드를 집었습니다.";
            descText.text = "선택한 네모의 체력↑↑↑";

            StageSelectUnitUI stageSelectUnitUI = StageSelectUnitUI.Instance;

            stageSelectUnitUI.SelectUnit("체력을 올릴 네모를 선택하세요.");
            stageSelectUnitUI.OnClickSubject.Subscribe(_ =>
            {
                NemoStageStatGetter.AddStatPoint(_, StatType.Hp);
                NemoStageStatGetter.AddStatPoint(_, StatType.Hp);
                NemoStageStatGetter.AddStatPoint(_, StatType.Hp);
                CloseButtonActive();
            });
        }
        else if (type == 1)
        {
            resultText.text = "달의 카드를 집었습니다.";
            descText.text = "선택한 네모의 공격력력↑↑↑";

            StageSelectUnitUI stageSelectUnitUI = StageSelectUnitUI.Instance;

            stageSelectUnitUI.SelectUnit("공격력을 올릴 네모를 선택하세요.");
            stageSelectUnitUI.OnClickSubject.Subscribe(_ =>
            {
                NemoStageStatGetter.AddStatPoint(_, StatType.Damage);
                NemoStageStatGetter.AddStatPoint(_, StatType.Damage);
                NemoStageStatGetter.AddStatPoint(_, StatType.Damage);
                CloseButtonActive();
            });
        }
        else
        {
            resultText.text = "축복의 카드를 집었습니다.";
            descText.text = "랜덤한 전설 축복을 획득합니다.";

            blessingObj.gameObject.SetActive(true);
            blessingObj.SetBlessing(StageBinder.stageBlessingController.RandomUseBlessing(BlessingRarity.Legendary));
            CloseButtonActive();
        }
    }*/

    public void End()
    {
        EndEvent();
    }
}
