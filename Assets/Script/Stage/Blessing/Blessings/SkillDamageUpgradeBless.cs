using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class SkillDamageUpgradeBless : StageBlessing
{
    int power;
    public SkillDamageUpgradeBless(int id, int power) : base (id) {}
    protected override void BlessingEffect()
    {
            NemoStageStatGetter.AddStat( StatType.SkillDamage, power);
        
    }
}
