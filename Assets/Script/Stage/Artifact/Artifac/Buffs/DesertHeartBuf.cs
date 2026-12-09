using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class DesertHeartBuf : BufBase
{
    private GameObject missileObj = AddressableLoader.Load<GameObject>("Nemo/AttackObj/MissileObj");
    private GameObject missileEffect = AddressableLoader.Load<GameObject>("Nemo/AttackObj/MissileEffect");
    public DesertHeartBuf(Namo namo, float time) : base(namo, time)
    {
    }
    public override void Init()
    {
        namo.AddHealPercent(-100);
        namo.StatAdd(new modifierStat()            
        {
            statType = NamoStat.StatType.AttackSpeed,
            type = NamoStat.ModifierType.Additive,
            value = 0.5f,
            layer = StatLayer.FinalMultiply,
        });
        namo.OnAttack.Subscribe(_ =>
        {
            for (int i = 0; i < 3; i++)
            {
                GameObject G = BattlePullingManager.InstantiatePulling(missileObj);
                NightLoadAttObj att = G.transform.GetComponent<NightLoadAttObj>();

                att.SetDefault(namo, 0f, namo.GetMyTeam(), null, namo.transform.position, speed: 3, persent: 33);

                att.target = namo.GetTargetNamo().GetMyTransform();
                att.team = namo.GetMyTransform().parent;

                att.meetDestroy = true;
                att.SetLife(3f);
                att.transform.Rotate(0, 0, Random.Range(0, 360f));
                att.GetComponent<TrailRenderer>().startColor = Color.red;
                att.GetComponent<TrailRenderer>().endColor = Color.clear;
                att.SetHitEffect(null, false, 512);

                G = BattlePullingManager.InstantiatePulling(missileEffect);
                G.GetComponent<EffectPosTarget>().target = att.transform;
            }
        }).AddTo(namo);
    }
}
