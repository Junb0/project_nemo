using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

//멀면 1데미지
public class TowerStageStartDisGuard : TowerStage
{
    TowerStageData data;
    public override void Init(TowerStageData data)
    {
        this.data = data;
        data.bossNamo.AddState(new DistanceReduceGuardBuf(data.bossNamo, 99999f));
    }

}