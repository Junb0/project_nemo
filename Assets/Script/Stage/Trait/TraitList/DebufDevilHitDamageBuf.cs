using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UniRx;

public class DebufDevilHitDamageBuf : DebufHitDamageUpBuf
{
    public DebufDevilHitDamageBuf(Namo namo, float time, float damage) : base(namo, time, damage){}
}
