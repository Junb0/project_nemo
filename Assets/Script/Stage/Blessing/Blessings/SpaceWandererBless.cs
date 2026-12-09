using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class SpaceWandererBless : StageBlessing//우주의 방랑자
{
    public SpaceWandererBless(int id) : base(id) { }
    protected override void BlessingEffect()
    {
        StageBinder.namoDeckCreate.OnNamoDeckAllCreateAfter.Subscribe(_ =>
        {
            SummonSpaceSwordsman();
        });
    }
    private void SummonSpaceSwordsman()
    {
        NemoInfoDatabase nemoInfoDatabase = DatabaseCenter.Get<NemoInfoDatabase>();
        NemoInfoDatabase.NemoStatData stat = nemoInfoDatabase.GetNemoDefaultStat(1037);
        stat.damage = StageBinder.namoDeckCreate.GetUnitAllDamage() / 5;
        stat.hp = StageBinder.namoDeckCreate.GetUnitAllHp() / 5;
        Namo namo = StageBinder.namoDeckCreate.Spawn(1037, Vector2.zero, stat, NemoStageStatGetter.GetNull(), false, false, false);
    }
}
