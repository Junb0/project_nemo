using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class IceTornadoBuf : BufBase
{

    Sprite sprite = AddressableLoader.Load<Sprite>("Artifact/IceBless");
    public IceTornadoBuf(Namo namo, float time) : base(namo, time)
    {
        timer = 4;
    }
    float timer;
    public override void Init()
    {
    }
    public override void UpdateBuf()
    {
        base.UpdateBuf();
        timer += Time.deltaTime;
        if (timer >= 8f)
        {
            if (namo.GetTargetNamo() == null) return;
            timer = 0;

            GameObject G = BattlePullingManager.InstantiatePulling(AddressableLoader.Load<GameObject>("Artifact/IceTornado"));
            AttExplodeObject attObj = G.GetComponent<AttExplodeObject>();
            attObj.SetDefault(namo, 0, namo.GetMyTeam(), persent: 20);
            attObj.SetNetureDamage(namo.GetHpm() * 0.025f);
            attObj.SetAttackDebuf(()=> new DebufAnimationSpeedBuf(namo, 2f, -0.5f),sprite);
            attObj.SetAnimation("BlackHole");
            attObj.transform.position = namo.transform.position;
        }
    }
}
