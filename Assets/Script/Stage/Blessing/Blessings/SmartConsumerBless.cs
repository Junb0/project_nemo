using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class SmartConsumerBless : StageBlessing // 스마트 컨슈머
{
    public SmartConsumerBless(int id) : base(id) { }
    protected override void BlessingEffect()
    {
        StageBinder.namoDeckCreate.OnNamoDeckAllCreate.Subscribe(_ =>
        {
            for (int i = 0; i < StageBinder.namoDeckCreate.DeckNamoList.Count; i++)
            {
                List<ArtifactIngameData> list = NemoStageStatGetter.GetArtifactList(i);
                if (list.Count > 0)
                {
                    bool check = false;
                    for (int j = 0; j < list.Count; j++)
                    {
                        if (DatabaseCenter.Get<ArtifactInfoDB>().GetArtifact(list[j].id).grade <= 2)
                        {
                            check = true;
                            break;
                        }
                    }
                    if (!check)
                    {
                        StageBinder.namoDeckCreate.DeckNamoList[i].StatAdd(new modifierStat()            
                        {
                            statType = NamoStat.StatType.AttackSpeed,
                            type = NamoStat.ModifierType.Additive,
                            value = 0.3f,
                            layer = StatLayer.FinalMultiply,
                        });
                    }
                }
            }
        });

    }
}
