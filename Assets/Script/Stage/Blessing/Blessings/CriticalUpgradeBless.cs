using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class CriticalUpgradeBless : StageBlessing
{
    int power;
    public CriticalUpgradeBless(int id, int power) : base (id) {}

    protected override void BlessingEffect()
    {
        NemoStageStatGetter.AddStat( StatType.CriticalDamage, power);
        
    }
}
