using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class LegendFighterBless : StageBlessing//전설의 파이터
{
    public LegendFighterBless(int id) : base(id) { }
    protected override void BlessingEffect()
    {
        
        StageBinder.namoDeckCreate.OnNamoDeckAllCreateAfter.Subscribe(_ =>
        {
            SummonLegendFighter();
        });
    }
    private void SummonLegendFighter()
    {
        NemoInfoDatabase nemoInfoDatabase = DatabaseCenter.Get<NemoInfoDatabase>();
        NemoInfoDatabase.NemoStatData stat = nemoInfoDatabase.GetNemoDefaultStat(1040);
        stat.damage = StageBinder.namoDeckCreate.GetUnitAllDamage() / 5;
        stat.hp = StageBinder.namoDeckCreate.GetUnitAllHp() / 5;
        Namo namo = StageBinder.namoDeckCreate.Spawn(1040, Vector2.zero, stat, NemoStageStatGetter.GetNull(), false, false, false);
    }
}
