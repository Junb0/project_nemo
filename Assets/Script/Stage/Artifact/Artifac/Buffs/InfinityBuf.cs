using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class InfinityBuf : BufBase
{
    public System.IDisposable disposable;
    public GameObject attobj = AddressableLoader.Load<GameObject>("Nemo/AttackObj/ExplodeObj");
    public Sprite attackObjSprite = AddressableLoader.Load<Sprite>("Namo/Sprite/1003/MagicBall");

    public InfinityBuf(Namo namo, float time) : base(namo, time)
    {
    }
    public override void Init()
    {
        AttBuf();
    }
    public void AttBuf()
    {
        foreach(var n in StageBinder.namoDeckCreate.DeckNamoList)
        {
            if(n == null || n==namo) continue;
            n.StatAdd(new modifierStat()            
                {
                    statType = NamoStat.StatType.Damage,
                    type = NamoStat.ModifierType.Additive,
                    value = namo.GetAttDamage()*0.3f,
                    layer = StatLayer.Additive,
                });
        }
    }
}
