using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class ShieldPowerUpBuf : BufBase
{
    BuffData buffData;
    private int index;
    private float timer;
    public ShieldPowerUpBuf(Namo namo, float time, BuffData buffData) : base(namo, time)
    {
        this.buffData = buffData;
    }
    public override void Init()
    {
        timer = 1;
        index = namo.StatAdd(new modifierStat()
        {
            statType = NamoStat.StatType.Damage,
            type = NamoStat.ModifierType.Additive,
            value = 0.1f * NemoOtherStat.GetStat(buffData.pos, NamoStat.StatType.k_Shield),
            layer = StatLayer.FinalMultiply,
        });
    }
    public override void UpdateBuf()
    {
        base.UpdateBuf();
        timer -= Time.deltaTime;
        if(timer <= 0)
        if(namo.GetShield() <= 0)
        {
            timer = 999999999;
            namo.StatRemove(index, NamoStat.StatType.Damage);
        }
    }
}
