using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class ThrowArtifactBless : StageBlessing//마법의 쓰레기통
{
    public ThrowArtifactBless(int id) : base(id) { }
    protected override void BlessingEffect()
    {
        NemoStageStatGetter.OnRejectArtifact.Subscribe(_ =>
        {
            NemoStageStatGetter.AddStat(StatType.Damage, 150f);
            NemoStageStatGetter.AddStat(StatType.Hp, 150f);
        });
    }

}
