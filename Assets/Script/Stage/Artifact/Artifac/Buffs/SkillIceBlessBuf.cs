using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class SkillIceBlessBuf : BufBase
{
    Sprite sprite = AddressableLoader.Load<Sprite>("Artifact/IceBless");
    System.IDisposable[] disposable;
    public SkillIceBlessBuf(Namo namo, float time) : base(namo, time)
    {
    }
    public override void Init()
    {
        disposable = new System.IDisposable[3];
        disposable[0] = namo.OnSkill1Use.Subscribe(_ =>
        {
            namo.AddState(new SkillIceBlessAttackSpeedBuf(namo, 3f, 0.8f),sprite);
        });
        disposable[1] = namo.OnSkill2Use.Subscribe(_ =>
        {
            namo.AddState(new SkillIceBlessAttackSpeedBuf(namo, 3f, 0.8f),sprite);
        });
        disposable[2] = namo.OnSkill3Use.Subscribe(_ =>
        {
            namo.AddState(new SkillIceBlessAttackSpeedBuf(namo, 3f, 0.8f),sprite);
        });
    }
    public override bool RemoveBuf()
    {
        if (!base.RemoveBuf()) return false;
        for (int i = 0; i < disposable.Length; i++)
        {
            if (disposable[i] != null)
            {
                disposable[i].Dispose();
                disposable[i] = null;
            }
        }
        return true;
    }
}
