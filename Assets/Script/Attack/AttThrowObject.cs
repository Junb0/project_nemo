using System;
using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

public class AttThrowObjectBuilder : AttObjectBuilder<AttThrowObjectBuilder>
{
    protected float speed;
    protected float AirRes;
    protected bool meetDestroy;
    protected float life;
    protected Sprite sprite;
    protected Quaternion rotation;
    protected Vector2 size;
    protected Vector2 scale;
    protected Color startTrailColor;
    protected Color endTrailColor;
    protected bool trailOn;
    protected Vector2 offset;

    public AttThrowObjectBuilder() : base()
    {
        speed = 3;
        AirRes = 0;
        meetDestroy = false;
        life = 3;
        sprite = null;
        size = Vector2.one * 0.08f;
        offset = Vector2.zero;
        scale = Vector2.one;
        startTrailColor = Color.white;
        endTrailColor = Color.white;
        trailOn = false;
        rotation = Quaternion.identity;
        attType = AttType.Throw;
    }
    public AttThrowObjectBuilder SetSpeed(float speed)
    {
        this.speed = speed;
        return this;
    }
    public AttThrowObjectBuilder SetAirRes(float airRes)
    {
        this.AirRes = airRes;
        return this;
    }
    public AttThrowObjectBuilder SetMeetDestroy(bool meetDestroy)
    {
        this.meetDestroy = meetDestroy;
        return this;
    }
    public AttThrowObjectBuilder SetLife(float life)
    {
        this.life = life;
        return this;
    }
    public AttThrowObjectBuilder SetSprite(Sprite sprite)
    {
        this.sprite = sprite;
        return this;
    }
    public AttThrowObjectBuilder SetRotation(Quaternion rotation)
    {
        this.rotation = rotation;
        return this;
    }
    public AttThrowObjectBuilder SetSize(Vector2 size)
    {
        this.size = size;
        return this;
    }
    public AttThrowObjectBuilder SetScale(Vector2 scale)
    {
        this.scale = scale;
        return this;
    }
    public AttThrowObjectBuilder SetTrailColor(Color startColor, Color endColor)
    {
        this.startTrailColor = startColor;
        this.endTrailColor = endColor;
        trailOn = true;
        return this;
    }
    public AttThrowObjectBuilder SetOffset(Vector2 offset)
    {
        this.offset = offset;
        return this;
    }
    public AttThrowObjectBuilder SetAttType(AttType attType)
    {
        this.attType = attType;
        return this;
    }
    public override AttObject Build()
    {
        AttThrowObject att = attObject as AttThrowObject;
        if (att == null) return null;
        att.SetDefault(myNamo, knockPower, persent, plusCritical, plusCriticalDamage, myTeam, ignoreGuard, hitEffect, enemyPos, debufSprite, debufObj, netureDamage, soundEffectId,
            speed, AirRes, meetDestroy, life, size, scale, startTrailColor, endTrailColor, trailOn, hpDrain, attType);
        att.SetSprite(sprite);
        att.transform.rotation = rotation;
        att.transform.position = position;
        att.transform.Translate(offset);
        return att;
    }
}
public class AttThrowObject : AttObject
{
    public float speed;
    public float AirRes;
    public bool meetDestroy;
    public event Action onDead = null;
    public event Action<Vector2, float> onDead2 = null;
    public event Action onDeadNonCopy = null;

    public Collider2D collider2D;

    public bool isCopy = false;

    protected float life;
    public Vector2 size;



    public AttThrowObject SelfCopy()
    {
        AttThrowObject copy = BattlePullingManager.InstantiatePulling(this.gameObject).GetComponent<AttThrowObject>();
        copy.Copy(this);
        return copy;
    }
    public virtual void Copy(AttThrowObject att)
    {
        base.Copy(att);
        transform.position = att.transform.position;
        TrailReset();
        transform.rotation = att.transform.rotation;

        SetSprite(att.GetSprite());
        meetDestroy = att.meetDestroy;
        AirRes = att.AirRes;
        onDead = null;
        onDead2 = null;
        onDeadNonCopy = null;
        if (att.onDead != null)
        {
            foreach (var d in att.onDead.GetInvocationList())
            {
                onDead += (Action)d;
            }
        }
        if (att.onDead2 != null)
        {
            foreach (var d in att.onDead2.GetInvocationList())
            {
                onDead2 += (Action<Vector2, float>)d;
            }
        }
        collider2D = GetComponent<Collider2D>();
        if (collider2D is BoxCollider2D)
        {
            BoxCollider2D boxCollider = collider2D as BoxCollider2D;
            boxCollider.size = size;
        }
        else if (collider2D is CircleCollider2D)
        {
            CircleCollider2D circleCollider = collider2D as CircleCollider2D;
            circleCollider.radius = size.x / 2f;
        }

        transform.localScale = att.transform.localScale;
        myNamo = att.myNamo;
        SetSpeed(att.speed);
        SetStartTrail(att.GetComponent<TrailRenderer>().startColor);
        SetEndTrail(att.GetComponent<TrailRenderer>().endColor);
        isCopy = true;
    }
    public virtual void SetDefault(Namo mynamo, float knockPower, float persent, float plusCritical, float plusCriticalDamage, Team team, float ignoreGuard,
    GameObject hitEffect, bool enemyPos, Sprite debufSprite, Func<BufBase> debufObj, float netureDamage, int soundEffectId, float speed, float airRes, bool meetDestroy, float life, Vector2 size,
    Vector2 scale, Color trailStart, Color trailEnd, bool traitOn, float hpDrain, AttType attType)
    {
        base.SetDefault(mynamo, knockPower, persent, plusCritical, plusCriticalDamage, team, ignoreGuard, hitEffect, enemyPos, debufSprite, debufObj, netureDamage, soundEffectId, hpDrain, attType);
        this.speed = speed;
        this.AirRes = airRes;
        this.meetDestroy = meetDestroy;
        this.life = life;


        this.size = size;
        SetSize(size);

        transform.localScale = scale;
        isCopy = false;
        onDeadNonCopy = null;
        onDead = null;
        if (onDead2 != null)
        Debug.Log(onDead2.GetInvocationList().Length + " : AttackObj Count");
        onDead2 = null;
        attType = AttType.Throw;
        TrailReset();
        TrailRenderer trail = GetComponent<TrailRenderer>();
        if (trail != null)
        {
            trail.startColor = trailStart;
            trail.endColor = trailEnd;
            trail.emitting = traitOn;
        }
        else
        {
            Debug.LogWarning("TrailRenderer is not found on " + gameObject.name);
        }
    }
    public void SetDefault(Namo mynamo, float knockPower, Team team, float persent, float critical = 10, float criticalDamage = 50, float ignoreGuard = 0)
    {
        SetDefault(mynamo, knockPower, team, null, Vector2.zero, persent, 0, (int)critical, (int)criticalDamage, 3, ignoreGuard);
    }
    public virtual void SetDefault(Namo mynamo, float knockPower, Team team, Sprite spr, Vector2 pos, float persent = 100, float speed = 0, int critical = 10, int criticalDamage = 50, float life = 3, float ignoreGuard = 0)
    {
        AirRes = 0;
        base.SetDefault(mynamo, knockPower, team, persent, critical, criticalDamage);
        SetSpeed(speed);
        //if(spr != null)
        SetSprite(spr);
        SetLife(life);
        isCopy = false;
        onDeadNonCopy = null;
        onDead = null;
        onDead2 = null;
        attType = AttType.Throw;
        if(pos!=Vector2.zero)
        transform.position = pos;
        TrailReset();
        size = Vector2.one * 0.08f;
        SetSize(size);


        meetDestroy = false;
    }
    public void SetSize(Vector2 size)
    {
        this.size = size;
        collider2D = GetComponent<Collider2D>();
        if (collider2D is BoxCollider2D)
        {
            BoxCollider2D boxCollider = collider2D as BoxCollider2D;
            boxCollider.size = size;
        }
        else if (collider2D is CircleCollider2D)
        {
            CircleCollider2D circleCollider = collider2D as CircleCollider2D;
            circleCollider.radius = size.x / 2f;
        }
    }
    public void SetDefault(Namo mynamo, float knockPower, Team team, Vector2 pos, float persent = 100, float speed = 0, int critical = 10, int criticalDamage = 50, float life = 3, float ignoreGuard = 0, float airRes = 0)
    {
        SetDefault(mynamo, knockPower, team, null, pos, persent, speed, critical, criticalDamage, life, ignoreGuard);
        AirRes = airRes;
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        life = 3;
        AirRes = 0;
        onDeadNonCopy = null;
        onDead = null;
        onDead2 = null;
    }
    protected override void OnDisable()
    {
        base.OnDisable();
        onDead = null;
        onDeadNonCopy = null;
        onDead2 = null;
    }

    public void ResetEvent()
    {
        onDead = null;
        onDeadNonCopy = null;
        onDead2 = null;
    }
    public void AddEventDead(UnityAction<Namo, Vector2> action)
    {
        onDead += () => action(myNamo, transform.position);
    }
    public void AddEventDead(UnityAction<Vector2> action)
    {
        onDead += () => action(transform.position);
    }
    public void AddEventDead(UnityAction action)
    {
        onDead += () => action();
    }
    public void AddEventDeadNonCopy(UnityAction action)
    {
        onDeadNonCopy += () => action();
    }
    public void AddEventDead(UnityAction<float> action)
    {
        onDead += () => action(persent);
    }
    public void AddEventDead(Action<Vector2, float> action)
    {
        onDead2 += action;
    }
    public void SetSprite(Sprite spr)
    {
        SpriteRenderer sr = null;
        TryGetComponent(out sr);
        if (sr != null) sr.sprite = spr;
    }
    public Sprite GetSprite()
    {
        SpriteRenderer sr = null;
        TryGetComponent(out sr);
        if (sr != null) return sr.sprite;
        return null;
    }
    public void TrailReset()
    {
        TrailRenderer trail = GetComponent<TrailRenderer>();
        if (trail != null)
        {
            trail.Clear();
            trail.emitting = false;
            trail.emitting = true;
        }
    }
    public void SetSpeed(float a)
    {
        speed = a;
    }
    public void SetStartTrail(Color color)
    {
        TrailRenderer trail = GetComponent<TrailRenderer>();
        trail.startColor = color;
    }
    public void SetEndTrail(Color color)
    {
        TrailRenderer trail = GetComponent<TrailRenderer>();
        trail.endColor = color;
    }

    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag != "Namo") return;
        if (HitDamage(collision).Item1 && meetDestroy)
        {
            DestorySelf();
        }
    }


    public virtual void DestorySelf()
    {
        if (myNamo != null)
            if (onDead != null)
            {
                onDead?.Invoke();
            }
        if (onDead2 != null)
        {
            onDead2?.Invoke(transform.position, persent);
        }
        if (onDeadNonCopy != null)
        {
            onDeadNonCopy?.Invoke();
        }
        onDead = null;

        gameObject.SetActive(false);
    }
    public void SetLife(float life)
    {
        this.life = life;
    }
    protected virtual void Update()
    {
        life -= Time.deltaTime;
        if (AirRes != 0)
        {
            speed = speed * Mathf.Pow(AirRes, Time.deltaTime);
        }
        if (life < 0) DestorySelf();
        Move();
    }
    protected virtual void Move()
    {
        transform.Translate(Vector3.up * speed * Time.deltaTime);
    }
}
