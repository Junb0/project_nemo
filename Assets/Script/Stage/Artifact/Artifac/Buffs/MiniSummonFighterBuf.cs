using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class MiniSummonFighterBuf : BufBase
{
    private float timer;
    public MiniSummonFighterBuf(Namo namo, float time, BuffData buffData) : base(namo, time)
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
        if (timer >= 2f)
        {
            timer = 0;
            NemoInfoDatabase.NemoStatData data = namo.GetStatData();
            data.damage *= 0.3f * namo.GetStat(NamoStat.StatType.Damage);
            data.hp *= 0.2f * namo.GetStat(NamoStat.StatType.Hp);
            data.range = 0.48f;
            Namo tNamo = StageBinder.namoDeckCreate.Spawn(1001, namo.transform.position+Vector3.right*Random.Range(-0.1f,0.1f)+Vector3.up*Random.Range(-0.1f,0.1f)
            ,data,NemoStageStatGetter.GetNull(),false,false,false,namo.GetMyTeam());
            tNamo.SetSize(0.5f);
            tNamo.SetParent(8f, namo);
            namo.AddSummonNamo(tNamo);
        }

    }
}
