using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class RevealTrueBless : StageBlessing//진가 파악
{
    public RevealTrueBless(int id) : base(id) { }
    protected override void BlessingEffect()
    {
        for(int i=0;i<2;i++)
        {
        int r = Random.Range(0,NemoStageStatGetter.GetNemoCount());
        NemoStageStatGetter.SetArtifactMax(r,1,"StoreSale"+Random.Range(0f,1f));
        }
    }
}
