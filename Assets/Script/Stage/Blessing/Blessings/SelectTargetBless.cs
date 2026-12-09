using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class SelectTargetBless : StageBlessing // 지정 타겟
{
    public SelectTargetBless(int id) : base(id) { }
    protected override void BlessingEffect()
    {
        Sprite sprite = AddressableLoader.Load<Sprite>("Artifact/Sprite/SelectTarget");

        StageBinder.stageActSystem.OnSpawnAllEnemy.Subscribe(_ =>
        {
            float hp = 0;
            Namo namo = null;
            foreach (var n in StageBinder.stageActSystem.spawnedNamoList)
            {
                if(n.GetHpm() > hp)
                {
                    hp = n.GetHpm();
                    namo = n;
                }
            }
            namo.AddState(new DefBuf(namo, 999999, -10), sprite);
        });

    }
}
