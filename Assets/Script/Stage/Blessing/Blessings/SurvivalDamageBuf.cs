using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class SurvivalDamageBuf : FinalDamageBuff
{
    public SurvivalDamageBuf(Namo namo, float duration, float value) : base(namo, duration, value)
    {
    }
}
