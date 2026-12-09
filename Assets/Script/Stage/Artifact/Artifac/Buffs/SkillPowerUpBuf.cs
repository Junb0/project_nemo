using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class SkillPowerUpBuf : BufBase
{
    private float timer = 0;
    private int count = 0;
    System.IDisposable disposable;
    private int index = 0;
    public SkillPowerUpBuf(Namo namo, float time) : base(namo, time)
    {
        timer = 0;
    }
    public override void Init()
    {
        disposable = namo.OnCreateInjectionAttObj.Subscribe(att =>
        {
            count++;
            index = namo.StatAdd(new modifierStat()            
            {
                statType = NamoStat.StatType.Damage,
                type = NamoStat.ModifierType.Additive,
                value = 0.1f * count,
                layer = StatLayer.FinalMultiply,
            });
            namo.StatRemove(index, NamoStat.StatType.Damage);
        }).AddTo(namo);
    }
    public override void UpdateBuf()
    {
        base.UpdateBuf();
        timer += Time.deltaTime;
        if(timer >= 4f)
        {
            CreateAttackChip();
            timer = 0;
        }
    }
    public override bool RemoveBuf()
    {
        if (!base.RemoveBuf()) return false;
        if (disposable != null)
        {
            disposable.Dispose();
            disposable = null;
        }
        return true;
    }

    
    public void CreateAttackChip()
    {
        count = 0;
        for(int i=0;i<3;i++)
        {
            GameObject G = BattlePullingManager.InstantiatePulling(AddressableLoader.Load<GameObject>("Nemo/AttackObj/AttackObj"));
            AttThrowObject att = G.transform.GetComponent<AttThrowObject>();
            att.SetDefault(namo, 0, namo.GetMyTeam(),AddressableLoader.GetSprite("Sprite/Chip"), namo.transform.position,
                speed: 3,persent:230);
            att.meetDestroy = true;
            att.transform.rotation = namo.transform.rotation;
            att.transform.localScale = namo.GetSize() * Vector3.one;
            att.transform.position += Random.Range(-0.2f,0.2f)*Vector3.right + Random.Range(-0.2f,0.2f)*Vector3.up;

            AttObjectChainData data = new AttObjectChainData()
            {
                myNamo = namo,
                attObject = att,
                attType = AttType.Throw,
                isInjection = true,
                isCopy = false
            };
            namo.AttackObjChain(data);
        }
    }

}
