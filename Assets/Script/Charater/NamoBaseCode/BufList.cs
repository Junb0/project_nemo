using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using System;
using UniRx;
using Unity.VisualScripting;


public interface IAuraBuf
{
    
}
public abstract class BufBase
{
    public Namo namo;
    public float time;
    public int level = 1;
    public int id = -1;
    public int priority = 10; // 낮을수록 먼저 적용됨

    public BufBase(Namo namo, float time)
    {
        this.namo = namo;
        this.time = time;
    }
    public abstract void Init();

    public virtual bool RemoveBuf()
    {
        if(namo == null) return false;
        if(namo.gameObject == null) return false;

        namo.RemoveState(this);
        return true;
    }
    public virtual void UpdateBuf()
    {
        time -= Time.deltaTime;
        if (time <= 0)
        {
            RemoveBuf();
        }
    }
}
public interface DeBufBase
{
}
public class ResurrectionBuf : BufBase
{
    protected float percent;
    protected System.IDisposable disposable;
    public ResurrectionBuf(Namo namo, float time, float percent) : base(namo, time)
    {
        this.percent = percent;
    }
    public override void Init()
    {
        disposable = namo.OnDieCheck.Subscribe(_ =>
        {
            if (namo.GetHp() > 0) return;
            namo.GetHeal(namo.GetHpm() * percent / 100f);
            RemoveBuf();
        });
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
}
public class ExplodeGuardBuff : BufBase
{
    private float percent;
    public ExplodeGuardBuff(Namo namo, float time, float percent) : base(namo, time)
    {
        this.percent = percent;
    }
    public override void Init()
    {
        namo.AddResistGuard(AttType.Explode, percent);
    }
    public override bool RemoveBuf()
    {
        if (!base.RemoveBuf()) return false;
        namo.AddResistGuard(AttType.Explode, -percent);
        return true;
    }
}
public class DamageBuff : BufBase
{
    private int statId = -1;
    public float damage;
    public DamageBuff(Namo namo, float time, float damage) : base(namo, time)
    {
        this.damage = damage;
    }

    public override void Init()
    {
        statId = namo.StatAdd(new modifierStat()            
        {
            statType = NamoStat.StatType.Damage,
            type = NamoStat.ModifierType.Additive,
            value = damage,
            layer = StatLayer.FinalMultiply,
        });
    }
    public override bool RemoveBuf()
    {
        if (!base.RemoveBuf()) return false;
        namo.StatRemove(statId, NamoStat.StatType.Damage);
        return true;
    }
} 
public class DummyBuff : BufBase
{
    public DummyBuff(Namo namo, float time) : base(namo, time){}
    public override void Init()
    {}
}
public class DummyBuff2 : BufBase
{
    public DummyBuff2(Namo namo, float time) : base(namo, time){}
    public override void Init()
    {}
}
public class DummyBuff3 : BufBase
{
    public DummyBuff3(Namo namo, float time) : base(namo, time){}
    public override void Init()
    {}
}
public class DummyBuff4 : BufBase
{
    public DummyBuff4(Namo namo, float time) : base(namo, time){}
    public override void Init()
    {}
}
public class DummyBuff5 : BufBase
{
    public DummyBuff5(Namo namo, float time) : base(namo, time){}
    public override void Init()
    {}
}
public class FinalDamageBuff : BufBase
{
    //얘는 1이 100% 증가하는거임
        private int statId = -1;
    public float damage;
    public FinalDamageBuff(Namo namo, float time, float damage) : base(namo, time)
    {
        this.damage = damage;
    }
    public override void Init()
    {
        statId = namo.StatAdd(new modifierStat()            
        {
            statType = NamoStat.StatType.Damage,
            type = NamoStat.ModifierType.Additive,
            value = damage,
            layer = StatLayer.FinalMultiply,
        });
    }
    public override bool RemoveBuf()
    {
        if (!base.RemoveBuf()) return false;
        namo.StatRemove(statId, NamoStat.StatType.Damage);
        return true;
    }
}
public class TimeScaleBuff : BufBase
{
    public float timeScale;
    private int statId = -1;

    public TimeScaleBuff(Namo namo, float time, float timeScale) : base(namo, time)
    {
        this.timeScale = timeScale;
    }
    public override void Init()
    {
        statId = namo.StatAdd(new modifierStat()            
        {
            statType = NamoStat.StatType.TimeScale,
            type = NamoStat.ModifierType.Override,
            value = timeScale,
            layer = StatLayer.FinalMultiply,
        });
    }
    public override bool RemoveBuf()
    {
        if (!base.RemoveBuf()) return false;
        namo.StatRemove(statId, NamoStat.StatType.TimeScale);
        return true;
    }
}
public class DebufTimeScaleBuff : TimeScaleBuff, DeBufBase
{
    public DebufTimeScaleBuff(Namo namo, float time, float timeScale) : base(namo, time, timeScale){}
}
public class DefBuf : BufBase
{
    public float def;

    public DefBuf(Namo namo, float time, float def) : base(namo, time)
    {
        this.def = def;
    }
    public override void Init()
    {
        namo.AddDef(def);
    }
    public override bool RemoveBuf()
    {
        if (!base.RemoveBuf()) return false;
        namo.AddDef(-def);
        return true;
    }
}
public class AnimationSpeedBuf : BufBase
{
    //얘는 1이 100% 증가하는거임
    public float speed;
        private int statId = -1;

    public AnimationSpeedBuf(Namo namo, float time, float speed) : base(namo, time)
    {
        this.speed = speed;
    }
    public override void Init()
    {
        statId = namo.StatAdd(new modifierStat()            
        {
            statType = NamoStat.StatType.AttackSpeed,
            type = NamoStat.ModifierType.Additive,
            value = speed,
            layer = StatLayer.FinalMultiply,
        });
    }
    public override bool RemoveBuf()
    {
        if (!base.RemoveBuf()) return false;
        namo.StatRemove(statId, NamoStat.StatType.AttackSpeed);
        return true;
    }
}
public class DebufAnimationSpeedBuf : AnimationSpeedBuf, DeBufBase
{
    public DebufAnimationSpeedBuf(Namo namo, float time, float speed) : base(namo, time, speed){}
}
public class SleepBuf : BufBase
{
    List<BufBase> subBufs;

    public SleepBuf(Namo namo, float time) : base(namo, time) { }

    public override void Init()
    {
        subBufs = new List<BufBase>
        {
            new DeMoveBuf(namo, time),
            new DeActionBuf(namo, time),
            new DeSkillBuf(namo, time),
            new DeThinkBuf(namo, time),
        };

        foreach (var buf in subBufs)
            namo.AddState(buf);
    }

    public override bool RemoveBuf()
    {
        if (!base.RemoveBuf()) return false;
        foreach (var buf in subBufs)
        {
            buf.RemoveBuf();
            namo.RemoveState(buf);
        }
        return true;
    }
}
public class LoveBuf : BufBase, DeBufBase
{
    List<BufBase> subBufs;
    Namo AttackNamo;
    public LoveBuf(Namo namo, float time, Namo AttackNamo) : base(namo, time) { 
        this.AttackNamo = AttackNamo;
    }
    public override void Init()
    {
        subBufs = new List<BufBase>
        {
            new DeActionBuf(namo, time),
            new DeSkillBuf(namo, time),
            new DeThinkBuf(namo, time),
        };

        foreach (var buf in subBufs)
            namo.AddState(buf);

        namo.SetTargetNamo(AttackNamo);
        namo.SetTargetDis(100);
        namo.SetTargetPos(AttackNamo.GetMyTransform().position);
    }

    public override bool RemoveBuf()
    {
        if (!base.RemoveBuf()) return false;
        foreach (var buf in subBufs)
        {
            buf.RemoveBuf();
            namo.RemoveState(buf);
        }
        return true;
    }
}
public class SleepDeBuf : SleepBuf, DeBufBase
{
    public SleepDeBuf(Namo namo, float time) : base(namo, time){}
}
public class ScareBuf : BufBase, DeBufBase
{
    public ScareBuf(Namo namo, float time) : base(namo, time){}
    public override void Init(){}
}
public class DeMoveBuf : BufBase
{
    public DeMoveBuf(Namo namo, float time) : base(namo, time){}
    public override void Init()
    {
    }
}
public class DeActionBuf : BufBase
{
    public DeActionBuf(Namo namo, float time) : base(namo, time){}
    public override void Init()
    {
    }
}  
public class DeSkillBuf : BufBase
{
    public DeSkillBuf(Namo namo, float time) : base(namo, time){}
    public override void Init()
    {
    }
}
public class DeThinkBuf : BufBase
{
    public DeThinkBuf(Namo namo, float time) : base(namo, time){}
    public override void Init()
    {
    }
}
public class ShadowBuf : BufBase
{
    public ShadowBuf(Namo namo, float time) : base(namo, time) { }
    public override void Init()
    {
        namo.isShadow = true;
    }
    public override bool RemoveBuf()
    {
        if (!base.RemoveBuf()) return false;
        namo.isShadow = false;
        return true;
    }
}
public class TauntBuf : BufBase
{
    public TauntBuf(Namo namo, float time) : base(namo, time) { }
    public override void Init()
    {
        namo.isTaunt = true;
    }
    public override bool RemoveBuf()
    {
        if (!base.RemoveBuf()) return false;
        namo.isTaunt = false;
        return true;
    }
}
public class HideBuf : BufBase
{
    public HideBuf(Namo namo, float time) : base(namo, time){}
    public override void Init()
    {
    }
}
public class moveSpeedBuf : BufBase
{
    //얘는 1이 100% 증가하는거임
    public float speed;
    private int statId = -1;
    public moveSpeedBuf(Namo namo, float time, float speed) : base(namo, time)
    {
        this.speed = speed;
    }

    public override void Init()
    {
        statId = namo.StatAdd(new modifierStat()            
        {
            statType = NamoStat.StatType.MoveSpeed,
            type = NamoStat.ModifierType.Additive,
            value = speed,
            layer = StatLayer.FinalMultiply,
        });
    }
    public override bool RemoveBuf()
    {
        if (!base.RemoveBuf()) return false;
        namo.StatRemove(statId, NamoStat.StatType.MoveSpeed);
        return true;
    }
}
public class DebufMoveSpeedBuf : moveSpeedBuf, DeBufBase
{
    public DebufMoveSpeedBuf(Namo namo, float time, float speed) : base(namo, time, speed){}
}
public class HitDamageUpBuf : BufBase//받는데미지 증가(사실상 디버프)//숫자만큼 곱함
{
    public float damage;
    private int statId = -1;
    public HitDamageUpBuf(Namo namo, float time, float damage) : base(namo, time)
    {
        this.damage = damage;
    }

    public override void Init()
    {
        statId = namo.StatAdd(new modifierStat()            
        {
            statType = NamoStat.StatType.HitDamageScale,
            type = NamoStat.ModifierType.Additive,
            value = damage,
            layer = StatLayer.FinalMultiply,
        });
    }
    public override bool RemoveBuf()
    {
        if (!base.RemoveBuf()) return false;
        namo.StatRemove(statId, NamoStat.StatType.HitDamageScale);
        return true;
    }
}
public class DebufHitDamageUpBuf : HitDamageUpBuf, DeBufBase
{
    public DebufHitDamageUpBuf(Namo namo, float time, float damage) : base(namo, time, damage){}
}
public class HpDrainBuf : BufBase//백분율
{
    public float drain;
    public HpDrainBuf(Namo namo, float time, float drain) : base(namo, time)
    {
        this.drain = drain;
    }

    public override void Init()
    {
        namo.statData.hpDrain += drain;
    }
    public override bool RemoveBuf()
    {
        if (!base.RemoveBuf()) return false;
        namo.statData.hpDrain -= drain;
        return true;
    }
}
public class SkillBlockBuf : BufBase
{
    public SkillBlockBuf(Namo namo, float time) : base(namo, time) { }
    public override void Init()
    {
        namo.SetSkillBlock(true);
    }
    public override bool RemoveBuf()
    {
        if (!base.RemoveBuf()) return false;
        namo.SetSkillBlock(false);
        return true;
    }
}
public class HealBlockBuf : BufBase, DeBufBase
{
    private float healPercent;
    public HealBlockBuf(Namo namo, float time, float healPercent) : base(namo, time)
    {
        this.healPercent = healPercent;
    }

    public override void Init()
    {
        namo.AddHealPercent(-healPercent);
    }
    public override bool RemoveBuf()
    {
        if (!base.RemoveBuf()) return false;
        namo.AddHealPercent(healPercent);
        return true;
    }
}
public class CriticalGuardBuf : BufBase
{
    public CriticalGuardBuf(Namo namo, float time) : base(namo, time)
    {
    }

    public override void Init()
    {
        namo.AddDamageChain(new DChainCriticalGuard());
    }
    public override bool RemoveBuf()
    {
        if (!base.RemoveBuf()) return false;
        namo.RemoveDamageChain(new DChainCriticalGuard());
        return true;
    }
}
public class DistanceReduceGuardBuf : BufBase
{
    public DistanceReduceGuardBuf(Namo namo, float time) : base(namo, time)
    {
    }

    public override void Init()
    {
        namo.AddDamageChain(new DChainDamageDistanceReduce());
    }
    public override bool RemoveBuf()
    {
        if (!base.RemoveBuf()) return false;
        namo.RemoveDamageChain(new DChainDamageDistanceReduce());
        return true;
    }
}
public class FixedDamageGuardBuf : BufBase
{
    public FixedDamageGuardBuf(Namo namo, float time) : base(namo, time)
    {
    }

    public override void Init()
    {
        namo.AddDamageChain(new DChainFixedDamageGuard());
    }
    public override bool RemoveBuf()
    {
        if (!base.RemoveBuf()) return false;
        namo.RemoveDamageChain(new DChainFixedDamageGuard());
        return true;
    }
}
public class CountDamageGuardBuf : BufBase
{
    public CountDamageGuardBuf(Namo namo, float time) : base(namo, time)
    {
    }

    public override void Init()
    {
        namo.AddDamageChain(new DChainCountDamageGuard());
    }
    public override bool RemoveBuf()
    {
        if (!base.RemoveBuf()) return false;
        namo.RemoveDamageChain(new DChainCountDamageGuard());
        return true;
    }
}