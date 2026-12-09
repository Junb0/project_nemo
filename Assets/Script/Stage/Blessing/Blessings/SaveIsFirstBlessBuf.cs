using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class SaveIsFirstBlessBuf : BufBase
{
    private int buffId = -1;
    public SaveIsFirstBlessBuf(Namo namo, float time) : base(namo, time)
    {
    }
    public override void Init()
    {
        buffId = namo.StatAdd(new modifierStat()            
        {
            statType = NamoStat.StatType.Guard,
            type = NamoStat.ModifierType.Additive,
            value = 0.5f,
            layer = StatLayer.FinalMultiply,
        });
    }
    public override void UpdateBuf()
    {
        base.UpdateBuf();
        if (namo.GetHp() <= namo.GetHpm() * 0.8f)
        {
            buffId = namo.StatRemove(buffId, NamoStat.StatType.Guard);   
            RemoveBuf();
        }
    }
}
