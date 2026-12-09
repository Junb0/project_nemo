using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class LastOneBless : StageBlessing//최후의 생존자자
{
    public LastOneBless(int id) : base(id){}
    protected override void BlessingEffect()
    {
        bool can = true;
        StageBinder.namoDeckCreate.OnNamoDeckAllCreate.Subscribe(_ =>
        {
            can = true;
        });
        StageBinder.namoDeckCreate.OnNamoDie.Subscribe(_ =>
        {
            if (StageBinder.namoDeckCreate.DieReadyNamoList.Count == 1 && can)
            {
                can = false;
                for (int i = 0; i < StageBinder.namoDeckCreate.GetNemoCount(); i++)
                {
                    if (StageBinder.namoDeckCreate.DeckNamoList[i].gameObject.activeSelf == false || StageBinder.namoDeckCreate.DeckNamoList[i].GetHp() <= 0)
                        continue;
                    StageBinder.namoDeckCreate.DeckNamoList[i].StatAdd(new modifierStat()
                    {
                        statType = NamoStat.StatType.Damage,
                        type = NamoStat.ModifierType.Additive,
                        value = 1f,
                        layer = StatLayer.FinalMultiply,
                    });
                    StageBinder.namoDeckCreate.DeckNamoList[i].GetHeal(StageBinder.namoDeckCreate.DeckNamoList[i].GetHpm());
                    StageBinder.namoDeckCreate.DeckNamoList[i].AddState(new HideBuf(StageBinder.namoDeckCreate.DeckNamoList[i], 3));
                }
            }
        });
    }
}
