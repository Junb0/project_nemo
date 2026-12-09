using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class SuperSaleBless : StageBlessing//초특가할인
{
    public SuperSaleBless(int id) : base(id){}
    protected override void BlessingEffect()
    {
        StageBinder.stageActSystem.OnSpawnBossSubject.Subscribe(_ =>
        {
            _.GetDamage(_.GetHpm() * 0.15f,0,1,null,100);
        });
    }
}
