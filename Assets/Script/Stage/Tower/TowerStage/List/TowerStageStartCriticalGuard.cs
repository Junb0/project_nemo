using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

//크리아니면 1데미지
public class TowerStageStartCriticalGuard : TowerStage
{
    TowerStageData data;
    public override void Init(TowerStageData data)
    {
        this.data = data;
        data.bossNamo.AddState(new CriticalGuardBuf(data.bossNamo, 99999f));
    }

}