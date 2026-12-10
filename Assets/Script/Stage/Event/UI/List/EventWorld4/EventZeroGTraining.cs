using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;
using TMPro;

public class EventZeroGTraining : StageEventObjUI
{
    [SerializeField] private Button HighGravityButton; // 고중력 훈련
    [SerializeField] private Button LowGravityButton;   // 저중력 훈련

    public override void SelectUI()
    {
        BindSureChoice(HighGravityButton, 0);

        BindSureChoice(LowGravityButton, 1);
    }

    public override Button GetMainButton()
    {
        return HighGravityButton;
    }

    public override void ResultUI()
    {
        if (result.id == 0)
        {
            for (int i = 0; i < NemoStageStatGetter.GetNemoCount(); i++)
            {
                NemoStageStatGetter.AddUnitStatModifier(i, new modifierStat()
                {
                    statType = NamoStat.StatType.Damage,
                    type = NamoStat.ModifierType.Additive,
                    value = 0.2f,
                    layer = StatLayer.FinalMultiply,
                });
            }
            eventResultObj.Init(SteamText.T("stage.EventZeroGTraining.1"), SteamText.T("stage.EventZeroGTraining.2"), true);
        }
        else if (result.id == 1)
        {
            for (int i = 0; i < NemoStageStatGetter.GetNemoCount(); i++)
            {
                NemoStageStatGetter.AddUnitStatModifier(i, new modifierStat()
                {
                    statType = NamoStat.StatType.AttackSpeed,
                    type = NamoStat.ModifierType.Additive,
                    value = 0.15f,
                    layer = StatLayer.FinalMultiply,
                });
            }
            eventResultObj.Init(SteamText.T("stage.EventZeroGTraining.1"), SteamText.T("stage.EventZeroGTraining.3"), true);
        }
    }

    public void End()
    {
        EndEvent();
    }
}
