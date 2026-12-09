using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class PilgrimBless : StageBlessing // 순례자
{
    public PilgrimBless(int id) : base(id) { }
 
    protected override void BlessingEffect()
    {

        StageBinder.namoDeckCreate.OnNamoDeckAllCreate.Subscribe(_ =>
        {
            if(StageBinder.normalStageSystem.ActIndex >= 30)
            {
                for(int i=0;i<StageBinder.namoDeckCreate.DeckNamoList.Count;i++)
                {
                    StageBinder.namoDeckCreate.DeckNamoList[i].StatAdd(new modifierStat()
                    {
                        statType = NamoStat.StatType.Damage,
                        type = NamoStat.ModifierType.Additive,
                        value = 0.3f,
                        layer = StatLayer.FinalMultiply,
                    });
                }   
            }
            else
            {
                for(int i=0;i<StageBinder.namoDeckCreate.DeckNamoList.Count;i++)
                {
                    StageBinder.namoDeckCreate.DeckNamoList[i].StatAdd(new modifierStat()
                    {
                        statType = NamoStat.StatType.Damage,
                        type = NamoStat.ModifierType.Additive,
                        value = -0.3f,
                        layer = StatLayer.FinalMultiply,
                    });
                }   
            }
        });
    }
}
