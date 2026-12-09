using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class IceBreakBless : StageBlessing // 얼음 땡
{
    public IceBreakBless(int id) : base(id) { }
    protected override void BlessingEffect()
    {
        StageBinder.stageActSystem.OnSpawnAllEnemy.Subscribe(_ =>
        {
            foreach (var namo in _)
            {
                if (namo != null && namo.gameObject.activeSelf)
                {
                    namo.AddState(new SleepBuf(namo, 3));
                }
            }
        });
    }
}
