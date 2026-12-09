using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class SelfDefenseStudyBless : StageBlessing // 호신술 스터디
{
    public SelfDefenseStudyBless(int id) : base(id) { }
    protected override void BlessingEffect()
    {
        StageBinder.namoDeckCreate.OnNamoDeckAllCreateAfter.Subscribe(_ =>
        {
            float hp = 0;
            int index = -1;
            for (int i = 0; i < StageBinder.namoDeckCreate.DeckNamoList.Count; i++)
            {
                //체력 많은 애 찾기
                if (StageBinder.namoDeckCreate.DeckNamoList[i].GetHpm() > hp)
                {
                    hp = StageBinder.namoDeckCreate.DeckNamoList[i].GetHpm();
                    index = i;
                }
            }
            //index와 다른 유닛에게 체력 지급
            for (int i = 0; i < StageBinder.namoDeckCreate.DeckNamoList.Count; i++)
            {
                if (i != index)
                {
                    StageBinder.namoDeckCreate.DeckNamoList[i].AddHp(hp * 0.15f);
                }
            }
        });
    }
}
