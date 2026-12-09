using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UniRx;

public class ResurrectionBuf3 : ResurrectionBuf
{
    public ResurrectionBuf3(Namo namo, float time, float percent) : base(namo, time, percent){}
    public override void Init()
    {
        disposable = namo.OnDieCheck.Subscribe(_ =>
        {
            if(namo.GetHp() > 0) return;
            if(namo.IsState<GuardEngelBuf>()) return;
            namo.GetHeal(namo.GetHpm() * percent / 100f);
            namo.AddState(new EngelAnimationSpeedUpBuf(namo, 5, 0.3f));
            namo.AddState(new EngelDamageUpBuf(namo, 5, 0.5f),AddressableLoader.Load<Sprite>("Trait/Sprite/EngelPower"));
            namo.AddState(new HpDrainBuf(namo, 5, 100),AddressableLoader.Load<Sprite>("Icon/Sprite/Heal"));
            RemoveBuf();
        });
    }
}
