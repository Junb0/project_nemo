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
            eventResultObj.Init("무중력 훈련장", "묵직한 힘을 얻었습니다.(전체 데미지 +20%)", true);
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
            eventResultObj.Init("무중력 훈련장", "날렵한 신체를 얻었습니다.(전체 공격속도 +15%)", true);
        }
    }

    public void End()
    {
        EndEvent();
    }
}
