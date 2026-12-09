using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class DesertSpeedUpBuf : moveSpeedBuf
{
    public DesertSpeedUpBuf(Namo namo, float time, float speed) : base(namo, time, speed)
    {
    }
}
