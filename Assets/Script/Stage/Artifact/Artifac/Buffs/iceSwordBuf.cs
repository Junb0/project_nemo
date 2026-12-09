using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class iceSwordBuf : BufBase
{
    Sprite explodeSprite = AddressableLoader.Load<Sprite>("Artifact/IceExplode");
    GameObject explodeObj = AddressableLoader.Load<GameObject>("Nemo/AttackObj/ExplodeObj");

    float timer = 0;
    public iceSwordBuf(Namo namo, float time) : base(namo, time)
    {
        timer = 0;
    }
    public override void Init()
    {
        namo.StatAdd(new modifierStat()            
        {
            statType = NamoStat.StatType.Damage,
            type = NamoStat.ModifierType.Additive,
            value = 0.5f,
            layer = StatLayer.FinalMultiply,
        });
        namo.StatAdd(new modifierStat()            
        {
            statType = NamoStat.StatType.Hp,
            type = NamoStat.ModifierType.Additive,
            value = 0.5f,
            layer = StatLayer.FinalMultiply,
        });

        namo.OnAttack.Subscribe(_ =>
        {

            GameObject G = BattlePullingManager.InstantiatePulling(explodeObj);
            AttExplodeObject att = G.transform.GetComponent<AttExplodeObject>();

            att.SetDefault(namo, 0, namo.GetMyTeam(),  explodeSprite, namo.transform.position + namo.transform.up * 0.7f, speed: 0, persent: 140);
            att.meetDestroy = false;
            att.transform.rotation = namo.transform.rotation;

            att.GetComponent<TrailRenderer>().startColor = Color.blue;
            att.GetComponent<TrailRenderer>().endColor = Color.white;
            att.SetAnimation("BigExplode");
        }).AddTo(namo);

    }
    public override void UpdateBuf()
    {
        base.UpdateBuf();
        timer += Time.deltaTime;
        if (timer >= 1f)
        {
            timer -= 1f;
            Transform p = namo.transform.parent;
            for(int i=0;i<p.childCount;i++)
            {
                if(p.GetChild(i).gameObject.activeSelf && p.GetChild(i) != namo.transform)
                {
                    Namo n = p.GetChild(i).GetComponent<Namo>();
                    if (n == null || n == namo) continue;
                    n.GetDamage(n.GetHpm() * 0.01f,0,0,namo,100);
                }
            }
        }
    }
}
