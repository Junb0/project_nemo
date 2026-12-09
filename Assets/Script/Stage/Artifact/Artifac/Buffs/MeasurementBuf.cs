using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class MeasurementBuf : BufBase
{
    List<System.IDisposable> disposables = new List<System.IDisposable>();
    public MeasurementBuf(Namo namo, float time) : base(namo, time)
    {
    }
    float timer;
    bool on;
    float max = 1.5f;
    float count = 0;
    private int buffId = -1;
    public override void Init()
    {
        on = false;
        timer = 0;
        count = 0;
    }
    public override void UpdateBuf()
    {
        base.UpdateBuf();
        timer += Time.deltaTime;
        if (timer >= 0.5f && !on)
        {
            on = true;
            disposables = new List<System.IDisposable>();
            Transform t = namo.transform.parent.parent.Find("Black");
            for(int i=0;i<t.childCount;i++)
            {
                if (t.GetChild(i).gameObject.activeSelf)
                {
                    Namo namo = t.GetChild(i).GetComponent<Namo>();
                    disposables.Add(namo.OnHitDamage.Subscribe(_ =>
                    {
                        if(count < max)
                        {
                            count += 0.0004f;
                            this.namo.StatRemove(buffId, NamoStat.StatType.Damage);
                            buffId = this.namo.StatAdd(new modifierStat()            
                            {
                                statType = NamoStat.StatType.Damage,
                                type = NamoStat.ModifierType.Additive,
                                value = count,
                                layer = StatLayer.FinalMultiply,
                            });
                        }
                    }).AddTo(namo));
                }
            }
            t = namo.transform.parent.parent.Find("White");
            for (int i = 0; i < t.childCount; i++)
            {
                if (t.GetChild(i).gameObject.activeSelf)
                {
                    Namo namo = t.GetChild(i).GetComponent<Namo>();
                    disposables.Add(namo.OnHitDamage.Subscribe(_ =>
                    {
                        if (count < max)
                        {
                            count += 0.0004f;
                            this.namo.StatRemove(buffId, NamoStat.StatType.Damage);
                            buffId = this.namo.StatAdd(new modifierStat()            
                            {
                                statType = NamoStat.StatType.Damage,
                                type = NamoStat.ModifierType.Additive,
                                value = count,
                                layer = StatLayer.FinalMultiply,
                            });
                        }
                    }).AddTo(namo));
                }
            }
        }
    }
    public override bool RemoveBuf()
    {
        if (!base.RemoveBuf()) return false;
        for(int i=0;i<disposables.Count;i++)
        {
            if (disposables[i] != null)
            {
                disposables[i].Dispose();
                disposables[i] = null;
            }
        }
        disposables.Clear();
        return true;
    }
}
