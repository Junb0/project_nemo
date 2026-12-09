using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class VisionBookBuf : BufBase
{
    public VisionBookBuf(Namo namo, float time) : base(namo, time)
    {
    }
    public override void Init()
    {
        namo.CoolSkillReducePercent(0, 100);
        namo.CoolSkillReducePercent(1, 100);
        namo.CoolSkillReducePercent(2, 100);
    }
}
