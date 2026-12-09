using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class DontLikeArtifactBless : StageBlessing//반아티팩트주의
{
    int temp  =0;
    public DontLikeArtifactBless(int id) : base(id) { }
    protected override void BlessingEffect()
    {
        for(int i=0;i<NemoStageStatGetter.GetNemoCount();i++)
        {
            int index = i;
            NemoStageStatGetter.OnChangeArtifactList[index].Subscribe(list =>
            {
                UpdateStat();
            });
        }
        UpdateStat();
    }
    public void UpdateStat()
    {
        NemoStageStatGetter.AddStat(StatType.Damage, -temp);
        NemoStageStatGetter.AddStat(StatType.Hp, -temp);
        int count = 0;
        for(int i=0;i<NemoStageStatGetter.GetNemoCount();i++)
        {
            count += NemoStageStatGetter.GetArtifactMax(i) - NemoStageStatGetter.GetArtifactList(i).Count;
        }
        temp = 50 * count;
        NemoStageStatGetter.AddStat(StatType.Damage, temp);
        NemoStageStatGetter.AddStat(StatType.Hp, temp);
    }

}
