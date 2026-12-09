using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class UpgradeAuraBuf : BufBase,IAuraBuf
{
    public UpgradeAuraBuf(Namo namo, float time) : base(namo, time)
    {
        priority = 6;
    }
    public override void Init()
    {
        GameObject G = BattlePullingManager.InstantiatePulling(AddressableLoader.Load<GameObject>("Artifact/UpgradeRing"),namo.transform);
        UpgradeRing upgradeRing = G.GetComponent<UpgradeRing>();
        upgradeRing.Init(this.level,1);
        namo.AddAura(upgradeRing);
    }

}
