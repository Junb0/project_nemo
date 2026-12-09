using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UniRx;

public class FairyBuf : BufBase
{
    
    protected float timer;
    protected bool isUpgrade = false;
    public System.IDisposable disposable;
    public FairyBuf(Namo namo, float time, int level) : base(namo, time)
    {
        timer = 0;
        this.level = level;
    }
    public override void Init()
    {
        disposable = namo.OnAttack.Subscribe(_ =>
            {
                if(!isUpgrade) return;
                isUpgrade = false;

                NamoDeckCreate namoDeckCreate = StageBinder.namoDeckCreate;
                float damage =  namo.GetAttDamage() * 3;

                GameObject G = BattlePullingManager.InstantiatePulling(AddressableLoader.Load<GameObject>("Trait/Temp/FairyExplode"));
                AttExplodeObject att = G.GetComponent<AttExplodeObject>();
                att.SetDefault(null,1,Team.White,namo.GetTargetPos(),100,0);
                att.SetNetureDamage(damage);
                att.SetSoundEffect(507);
                G.transform.localScale = Vector3.one*2;
                if(level >= 2)
                {
                    namo.GetHeal((namo.GetHpm() - namo.GetHp())*0.2f);
                }
                if(level >= 3)
                {
                    att.SetAttackDebuf(() => new FairyAttackDownBuf(null, 2, 0.3f), AddressableLoader.Load<Sprite>("Trait/Sprite/Fairy"));
                }
                
                return;
                
            });
    }
    public override void UpdateBuf()
    {
        base.UpdateBuf();
        timer += Time.deltaTime;
        if(timer >= 4f)
        {
            isUpgrade = true;
            timer = 0;
        }
    }
    public override bool RemoveBuf()
    {
        if (!base.RemoveBuf()) return false;
        if(disposable != null)
        {
            disposable.Dispose();
            disposable = null;
        }
        return true;
    }   
}
