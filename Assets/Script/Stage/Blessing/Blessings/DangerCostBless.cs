using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class DangerCostBless : StageBlessing//위험 수당 책정정
{
    public DangerCostBless(int id) : base(id){}
    protected override void BlessingEffect()
    {
        StageSpecialStat.goldMultiplier += 0.3f;
        //전투로 얻는 골드 1.3배 증가
    }
}
