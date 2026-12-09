using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class DesertGuardBuf : BufBase
{
    float timer;
    public DesertGuardBuf(Namo namo, float time) : base(namo, time)
    {
        timer = 0;
    }
    public override void Init()
    {
    }
    public override void UpdateBuf()
    {
        base.UpdateBuf();
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            GameObject G = BattlePullingManager.InstantiatePulling(AddressableLoader.Load<GameObject>("Artifact/Temp/DesertDef"), namo.transform);
            G.transform.localPosition = Vector3.zero;
            G.GetComponent<NamoPsychicDef>().life = 2;
            timer = 8f;
        }
    }
}
