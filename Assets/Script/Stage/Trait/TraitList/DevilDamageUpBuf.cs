using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UniRx;

public class DevilDamageUpBuf : DamageBuff
{
    public DevilDamageUpBuf(Namo namo, float time, float damage) : base(namo, time, damage){}
}
