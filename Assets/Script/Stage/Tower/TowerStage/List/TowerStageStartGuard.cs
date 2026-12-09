using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

//10초간 무적 및 스킬영구봉인(보스)
public class TowerStageStartGuard : TowerStage
{
    TowerStageData data;
    public override void Init(TowerStageData data)
    {
        this.data = data;
        data.bossNamo.AddState(new SkillBlockBuf(data.bossNamo, 99999f));
        data.bossNamo.AddState(new DefBuf(data.bossNamo, 10f, 99.99f));
    }

}