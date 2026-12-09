using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class DieAttackBuf : BufBase
{
    float timer;
    bool on;
    public DieAttackBuf(Namo namo, float time) : base(namo, time)
    {
    }
    public override void Init()
    {
        timer = 1f;
        on = false;
    }
    public override void UpdateBuf()
    {
        base.UpdateBuf();
        if(timer>0 && !on)
        {
            timer -= Time.deltaTime;
            if (timer <= 0)
            {
                on = true;
                On();
            }
        }
    }
    public void On()
    {

        Transform t = namo.transform.parent.parent.Find("Black");
        for(int i=0;i<t.childCount;i++)
        {
            if (t.GetChild(i).gameObject.activeSelf)
            {
                Namo namo = t.GetChild(i).GetComponent<Namo>();
                DChainDieTargetDamage dChainDieTargetDamage = new DChainDieTargetDamage();
                dChainDieTargetDamage.TargetNamo = this.namo;
                namo.AddDamageChain(dChainDieTargetDamage);
            }
        }
    }

}
