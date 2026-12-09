
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;

public enum AttType
{
    None,
    Melee,
    Throw,
    Explode,
    Poison,
    Fire,
}
public class AttObjectBuilder<TBuilder> where TBuilder : AttObjectBuilder<TBuilder>
{
    protected AttObject attObject;
    protected Namo myNamo;
    protected float knockPower;
    protected float persent;
    protected float plusCritical;
    protected float plusCriticalDamage;
    protected Team myTeam;
    protected float ignoreGuard;
    protected GameObject hitEffect;
    protected bool enemyPos;
    protected Func<BufBase> debufObj;
    protected Sprite debufSprite;
    protected float netureDamage;
    protected int soundEffectId;
    protected Vector2 position;
    protected float hpDrain;
    protected AttType attType;
    public AttObjectBuilder()
    {
        attObject = null;
        myNamo = null;
        knockPower = 0;
        persent = 100;
        plusCritical = 0;
        plusCriticalDamage = 0;
        myTeam = Team.White;
        ignoreGuard = 0;
        hitEffect = null;
        enemyPos = false;
        debufObj = null;
        debufSprite = null;
        netureDamage = 0;
        soundEffectId = -1;
        position = Vector2.zero;
        hpDrain = 0;
        attType = AttType.Melee;
    }
    public TBuilder SetAttObject(AttObject attObject)
    {
        this.attObject = attObject;
        return (TBuilder)this;
    }
    public TBuilder SetMyNamo(Namo namo)
    {
        myNamo = namo;
        return (TBuilder)this;
    }
    public TBuilder SetKnockPower(float power)
    {
        knockPower = power;
        return (TBuilder)this;
    }
    public TBuilder SetPersent(float persent)
    {
        this.persent = persent;
        return (TBuilder)this;
    }
    public TBuilder SetPlusCritical(float plusCritical)
    {
        this.plusCritical = plusCritical;
        return (TBuilder)this;
    }
    public TBuilder SetPlusCriticalDamage(float plusCriticalDamage)
    {
        this.plusCriticalDamage = plusCriticalDamage;
        return (TBuilder)this;
    }
    public TBuilder SetMyTeam(Team team)
    {
        myTeam = team;
        return (TBuilder)this;
    }
    public TBuilder SetIgnoreGuard(float ignoreGuard)
    {
        this.ignoreGuard = ignoreGuard;
        return (TBuilder)this;
    }
    public TBuilder SetHitEffect(GameObject hitEffect, bool enemyPos = false)
    {
        this.hitEffect = hitEffect;
        this.enemyPos = enemyPos;
        return (TBuilder)this;
    }
    public TBuilder SetDebuf(Func<BufBase> debufObj, Sprite debufSprite = null)
    {
        this.debufObj = debufObj;
        this.debufSprite = debufSprite;
        return (TBuilder)this;
    }
    public TBuilder SetNetureDamage(float netureDamage)
    {
        this.netureDamage = netureDamage;
        return (TBuilder)this;
    }
    public TBuilder SetSoundEffect(int soundEffectId)
    {
        this.soundEffectId = soundEffectId;
        return (TBuilder)this;
    }
    public TBuilder SetPosition(Vector2 position)
    {
        this.position = position;
        return (TBuilder)this;
    }
    public TBuilder SetHpDrain(float hpDrain)
    {
        this.hpDrain = hpDrain;
        return (TBuilder)this;
    }

    public virtual AttObject Build()
    {
        if (attObject == null)
        {
            Debug.LogError("AttObject is not set.");
            return null;
        }
        attObject.SetDefault(myNamo, knockPower, persent, plusCritical, plusCriticalDamage, myTeam, ignoreGuard, hitEffect, enemyPos, debufSprite, debufObj, netureDamage, soundEffectId, hpDrain, attType);
        attObject.transform.position = position;
        return attObject;
    }

}
public abstract class AttObject : MonoBehaviour
{
    public AttType attType = AttType.Melee;
    protected virtual bool ShouldRegister => true;
    public static IReadOnlyList<AttObject> Instances => instances;
    protected static readonly List<AttObject> instances = new List<AttObject>();
    protected Namo myNamo;
    protected float knockPower;
    protected float persent;


    protected float damageMultiplier = 1;

    protected float plusCritical;
    protected float plusCriticalDamage;
    protected Team myTeam;
    protected float ignoreGuard;

    protected GameObject hitEffect;
    protected bool enemyPos;

    protected Sprite debufSprite;
    protected Func<BufBase> debufObj;

    protected float hpDrain;

    protected float netureDamage;

    protected int soundEffectId;
    public Subject<Namo> hitNamo = new Subject<Namo>();
    public void Copy(AttObject att)
    {
        SetDefault(att.myNamo, att.knockPower, att.myTeam, att.persent, att.myNamo.GetCritical(), att.myNamo.GetCriticalDamage(), att.myNamo.GetStatData().ignoreGuard);
        myNamo = att.myNamo;
        knockPower = att.knockPower;
        persent = att.persent;
        plusCritical = att.plusCritical;
        plusCriticalDamage = att.plusCriticalDamage;
        myTeam = att.myTeam;
        ignoreGuard = att.ignoreGuard;
        hitEffect = att.hitEffect;
        enemyPos = att.enemyPos;
        debufSprite = att.debufSprite;
        debufObj = att.debufObj;
        soundEffectId = att.soundEffectId;
        netureDamage = att.netureDamage;
        hpDrain = att.hpDrain;
        transform.localScale = att.transform.localScale;
        damageMultiplier = att.damageMultiplier;
    }
    public void SetNetureDamage(float a)
    {
        netureDamage = a;
    }
    public void SetSoundEffect(int id)
    {
        soundEffectId = id;
    }
    public void SetHpDrain(float a)
    {
        hpDrain = a;
    }
    public virtual void SetDefault(Namo mynamo, float knockPower, float persent, float plusCritical, float plusCriticalDamage, Team team, float ignoreGuard,
    GameObject hitEffect, bool enemyPos, Sprite debufSprite, Func<BufBase> debufObj, float netureDamage, int soundEffectId, float hpDrain, AttType attType)
    {
        this.myNamo = mynamo;
        this.knockPower = knockPower;
        this.persent = persent;
        this.ignoreGuard = ignoreGuard;
        myTeam = team;

        this.hitEffect = hitEffect;
        this.enemyPos = enemyPos;
        this.hpDrain = hpDrain;

        this.debufObj = debufObj;
        this.debufSprite = debufSprite;
        this.soundEffectId = soundEffectId;
        this.netureDamage = netureDamage;

        this.plusCritical = plusCritical;
        this.plusCriticalDamage = plusCriticalDamage;
        this.attType = attType;

        damageMultiplier = 1;

        hitNamo = new Subject<Namo>();

        if (mynamo == null)
        {
            transform.localScale = Vector3.one;
        }
        else
        {
            transform.localScale = Vector3.one * mynamo.GetSize();
        }


        TrailRenderer trail;
        if (TryGetComponent(out trail))
        {
            trail.emitting = false;
            trail.Clear();
            trail.emitting = true;
        }
    }
    protected virtual void SetDefault(Namo mynamo, float knockPower, Team team, float persent = 100, float critical = 10, float criticalDamage = 50, float ignoreGuard = 0)
    {
        myNamo = mynamo;
        this.knockPower = knockPower;
        if (knockPower <= 1) this.knockPower = 0;
        this.persent = persent;
        this.ignoreGuard = ignoreGuard;
        myTeam = team;

        hitEffect = null;
        enemyPos = false;

        debufObj = null;
        debufSprite = null;
        soundEffectId = -1;

        netureDamage = 0;

        plusCritical = 0;
        plusCriticalDamage = 0;
        hpDrain = 0;
        damageMultiplier = 1;
        attType = AttType.Melee;

        hitNamo = new Subject<Namo>();
        


        if (mynamo == null)
        {
            transform.localScale = Vector3.one;
        }
        else
        {
            transform.localScale = Vector3.one * mynamo.GetSize();
        }

        TrailRenderer trail;
        if (TryGetComponent(out trail))
        {
            trail.emitting = false;
            trail.Clear();
            trail.emitting = true;
        }
    }

    public float GetdamageMultiplier()
    {
        return damageMultiplier;
    }
    public void AdddamageMultiplier(float a)
    {
        damageMultiplier += a;
    }

    public void SetAttackDebuf(Func<BufBase> buf, Sprite spr = null)
    {
        debufObj = buf;
        debufSprite = spr;
    }
    protected void Debuf(Namo namo)
    {
        if (debufObj != null)
        {
            BufBase b = debufObj.Invoke();
            b.namo = namo;
            namo.AddState(b, debufSprite);
        }
    }

    protected bool HitBuff(Collider2D collision, Func<BufBase> buff, Sprite spr, int team = 0)
    {
        if (collision == null) return false;
        Namo namo;
        if (collision.TryGetComponent<Namo>(out namo))
        {
            if (team == 0) if (namo.GetMyTeam() != myTeam) return false;
            if (team == 1) if (namo.GetMyTeam() == myTeam) return false;
            BufBase b =  buff.Invoke();
            b.namo = namo;
            namo.AddState(b, spr);
        }
        return true;
    }
    public void SetHitEffect(GameObject G, bool setEnemypos = false, int soundEffectId = -1)
    {
        hitEffect = G;
        enemyPos = setEnemypos;
        this.soundEffectId = soundEffectId;
    }

    public void SetMyNamo(Namo namo)
    {
        myNamo = namo;
        myTeam = myNamo.GetMyTeam();
        persent = 100;
        SetDefault(myNamo, 0, myTeam, persent, myNamo.GetCritical(), myNamo.GetCriticalDamage(), myNamo.GetStatData().ignoreGuard);
    }
    public void SetPersent(float a)
    {
        persent = a;
    }
    public float GetPersent()
    {
        return persent;
    }
    public void SetPlusCritical(float a)
    {
        plusCritical = a;
    }
    public void SetPlusCriticalDamage(float a)
    {
        plusCriticalDamage = a;
    }
    public void SetKnockBackPower(float a)
    {
        knockPower = a;
    }
    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        HitDamage(collision);
    }
    protected virtual (bool, float) HitDamage(Collider2D collision)
    {
        if (collision.tag != "Namo") return (false,0);
        if (collision == null) return (false,0);
        Namo namo;
        float t_damage = 0;
        if (collision.TryGetComponent<Namo>(out namo))
        {
            if (namo.IsState<HideBuf>()) return (false, 0);
            if (namo.GetMyTeam() == myTeam) return (false, 0);

            float guardPercent = 1;
            if (namo is Namo)
            {
                Namo n = namo as Namo;
                guardPercent = (1 - n.GetStatData().guard * (1 - ignoreGuard));
            }
            hitNamo.OnNext(namo);
            Debuf(namo);
            KnockBack(namo);
            if (soundEffectId != -1)
            {
                EventBroadcaster.Broadcast(new PlaySFX(soundEffectId, Vector3.zero));
            }
            float damage;
            float critical;
            float criticalDamage;
            if (myNamo != null && netureDamage <= 0)
            {
                damage = myNamo.GetAttDamage();
                critical = myNamo.GetCritical() + plusCritical;
                criticalDamage = myNamo.GetCriticalDamage() + plusCriticalDamage;
            }
            else
            {
                damage = netureDamage;
                critical = plusCritical;
                criticalDamage = plusCriticalDamage;
            }
            damage = damage * GetdamageMultiplier();

            t_damage = namo.GetDamage(damage, critical, criticalDamage, myNamo, persent, attType);

            ShowHitEffect(collision.transform.position);
            SuccsesHit(collision);

            if (hpDrain > 0 && myNamo != null)
            {
                myNamo.GetHeal((int)(t_damage * hpDrain / 100f));
            }

        }
        return (true,t_damage);
    }
    protected virtual void SuccsesHit(Collider2D collision)
    {
        EventBroadcaster.Broadcast(new PlaySFX(501, Vector3.zero));
    }

    protected bool HitHeal(Collider2D collision, float persent = 4, float shieldPercent = 0)
    {
        if (collision == null) return false;
        Namo namo;
        if (collision.TryGetComponent<Namo>(out namo))
        {
            if (namo.GetMyTeam() != myTeam) return false;

            namo.GetHeal((int)(namo.GetHpm() / 100 * persent));
            if(shieldPercent>0)
            {
                namo.AddShield(shieldPercent);
            }
        }
        return true;
    }
    protected void ShowHitEffect(Vector2 v)
    {
        if (hitEffect != null)
        {
            GameObject G = BattlePullingManager.InstantiatePulling(hitEffect);
            if (enemyPos)
                G.transform.position = v + UnityEngine.Random.insideUnitCircle * 0.13f;
            else
                G.transform.position = transform.position;
            G.transform.rotation = Quaternion.Euler(transform.rotation.eulerAngles + Vector3.forward * UnityEngine.Random.Range(-20, 20));
        }
    }
    protected virtual void KnockBack(Namo namo)
    {
        if (Mathf.Abs(knockPower) > 0)
        {
            Vector3 v = transform.up;

            namo.SetXspeed(v.x * knockPower);
            namo.SetYspeed(v.y * knockPower);
        }
    }

    public Team GetMyTeam()
    {
        return myTeam;
    }
    protected virtual void OnEnable()
    {
        if (ShouldRegister && !instances.Contains(this))
            instances.Add(this);
    }

    protected virtual void OnDisable()
    {
        if (ShouldRegister)
            instances.Remove(this);
    }
}
