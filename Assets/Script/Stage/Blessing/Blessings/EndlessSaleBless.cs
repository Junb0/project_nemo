using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class EndlessSaleBless : StageBlessing//끝없는 할인
{
    public EndlessSaleBless(int id) : base(id){}
    protected override void BlessingEffect()
    {
        StageBinder.stageActSystem.OnSpawnBossSubject.Subscribe(_ =>
        {
            _.GetDamage(_.GetHpm() * 0.1f,0,1,null,100);
        });
        StageBinder.stageActSystem.OnSpawnMonsterSubject.Subscribe(_ =>
        {
            _.GetDamage(_.GetHpm() * 0.1f,0,1,null,100);
        });
    }
}
