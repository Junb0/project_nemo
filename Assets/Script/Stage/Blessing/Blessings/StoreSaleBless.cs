using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class StoreSaleBless : StageBlessing//창고할인
{
    public StoreSaleBless(int id) : base(id){}
    protected override void BlessingEffect()
    {
        /*for(int i=0;i<NemoStageStatGetter.nemoStatData.Length;i++)
        {
            NemoStageStatGetter.AddStat(i,StatType.FinalDamage,0.1f);
        }*/
        int r = Random.Range(0,NemoStageStatGetter.GetNemoCount());
        NemoStageStatGetter.SetArtifactMax(r,1,"StoreSale"+Random.Range(0f,1f));
    }
}
