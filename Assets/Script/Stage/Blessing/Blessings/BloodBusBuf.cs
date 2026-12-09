using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class BloodBusBuf : BufBase
{
    public BloodBusBuf(Namo namo, float time) : base(namo, time)
    {
    }
    public override void Init()
    {
    }
    public override void UpdateBuf()
    {
        base.UpdateBuf();
        if (namo.GetHp() < namo.GetHpm() * 0.3f)
        {
            namo.StartCoroutine(BuffCoroutine());
            RemoveBuf();
        }
    }
    IEnumerator BuffCoroutine()
    {
        for (int i = 0; i < 5; i++)
        {
            if (namo != null && namo.gameObject.activeSelf)
                namo.GetHeal(namo.GetHpm() * 0.06f);
            yield return new WaitForSeconds(1f);
        }
    }
}
