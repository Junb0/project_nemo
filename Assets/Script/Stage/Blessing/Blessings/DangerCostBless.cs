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
        // 스팀판: 골드 대신 전투 훈장 +30%(docs/steam/PLAN.md 2-9)
        if (SteamMode.Enabled) { SteamMedals.RunBattleBonus += 0.3f; return; }
        StageSpecialStat.goldMultiplier += 0.3f;
        //전투로 얻는 골드 1.3배 증가
    }
}
