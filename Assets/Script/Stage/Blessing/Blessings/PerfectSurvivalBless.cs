using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class PerfectSurvivalBless : StageBlessing // 완벽한 생존자
{
    public PerfectSurvivalBless(int id) : base(id) { }
    protected override void BlessingEffect()
    {
        StageBinder.namoDeckCreate.OnNamoDeckAllCreate.Subscribe(_ =>
        {
            for (int i = 0; i < StageBinder.namoDeckCreate.DeckNamoList.Count; i++)
            {
                StageBinder.namoDeckCreate.DeckNamoList[i].AddState(new SurvivalDamageBuf(StageBinder.namoDeckCreate.DeckNamoList[i], 999999, 0.25f));
                int index = i;
                StageBinder.namoDeckCreate.DeckNamoList[index].OnDie.Subscribe(__ =>
                {
                    for(int i=0;i< StageBinder.namoDeckCreate.DeckNamoList.Count;i++)
                    {
                        StageBinder.namoDeckCreate.DeckNamoList[i].RemoveState<SurvivalDamageBuf>();
                    }
                });
            }
        });
    }
}
