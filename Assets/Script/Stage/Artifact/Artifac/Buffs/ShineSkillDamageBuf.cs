using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class ShineSkillDamageBuf : BufBase
{
    public ShineSkillDamageBuf(Namo namo, float time) : base(namo, time)
    {
    }
    public override void Init()
    {
        namo.AddSkillDamageStat(100, 0);
        namo.AddSkillDamageStat(100, 1);
        namo.AddSkillDamageStat(100, 2);
    }   
}
