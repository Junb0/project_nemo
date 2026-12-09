using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class MiniSummonGhostBuf : BufBase
{
    private float timer;
    public MiniSummonGhostBuf(Namo namo, float time, BuffData buffData) : base(namo, time)
    {
        timer = 0;
    }
    public override void Init()
    {
    }
    public override void UpdateBuf()
    {
        base.UpdateBuf();
        timer += Time.deltaTime;
        if (timer >= 6f)
        {
            timer = 0;
            for(int i=0;i<5;i++)
            {
            NemoInfoDatabase.NemoStatData data = namo.GetStatData();
            data.damage *= 0.1f * namo.GetStat(NamoStat.StatType.Damage);
            data.hp *= 0.1f * namo.GetStat(NamoStat.StatType.Hp);
            data.range = 0.48f;
            Namo tNamo = StageBinder.namoDeckCreate.Spawn("Nemo/Other/Ghost", namo.transform.position+Vector3.right*Random.Range(-0.1f,0.1f)+Vector3.up*Random.Range(-0.1f,0.1f)
            ,data,NemoStageStatGetter.GetNull(),false,false,false,namo.GetMyTeam());
            tNamo.SetSize(0.5f);
            tNamo.SetParent(4f, namo);
            namo.AddSummonNamo(tNamo);
            }
        }

    }
}
