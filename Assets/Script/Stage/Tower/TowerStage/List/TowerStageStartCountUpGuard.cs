using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

//카운트올라갈수록 1데미지
public class TowerStageStartCountUpGuard : TowerStage
{
    TowerStageData data;
    public override void Init(TowerStageData data)
    {
        this.data = data;
        data.bossNamo.AddState(new CountDamageGuardBuf(data.bossNamo, 99999f));
    }

}