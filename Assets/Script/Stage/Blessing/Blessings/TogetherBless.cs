using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class TogetherBless : StageBlessing//모여라
{
    public TogetherBless(int id) : base(id) { }
    protected override void BlessingEffect()
    {
        StageBinder.namoDeckCreate.OnNamoDeckAllCreate.Subscribe(_ =>
        {
            for (int i = 0; i < StageBinder.namoDeckCreate.DeckNamoList.Count; i++)
            {
                Namo namo = StageBinder.namoDeckCreate.DeckNamoList[i];
                NemoInfoDatabase.NemoStatData statData = namo.statData;
                statData.hp = statData.hp / 10 * 1.5f;
                statData.damage = statData.damage / 10 * 1.5f;
                NemoInfoDatabase.NemoStatData plusStatData = namo.plusStatData;
                StageBinder.namoDeckCreate.Spawn(namo.GetId(), namo.transform.position, statData, plusStatData, namo.Skill1(), namo.Skill2(), namo.Skill3());
                StageBinder.namoDeckCreate.Spawn(namo.GetId(), namo.transform.position, statData, plusStatData, namo.Skill1(), namo.Skill2(), namo.Skill3());
            }
        });

    }
}
