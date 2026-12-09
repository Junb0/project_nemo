using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class FountainPen : BufBase
{
    public FountainPen(Namo namo, float time) : base(namo, time)
    {
    }
    public override void Init()
    {
        namo.AddSkillDamageStat(50,0);
        namo.AddSkillDamageStat(50,1);
        namo.AddSkillDamageStat(50,2);
    }
}
