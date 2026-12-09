using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using System;

public class NamoInFernoAttackBack : AttThrowObject
{
    private Namo namo;

    private Sprite[] spr;

    private Action action;
    private bool backAtt;

    public void SetDebufSprite(Sprite[] spr, UnityAction<Vector2,float> action, bool backAtt , Namo namo)
    {
        this.spr = spr;
        this.namo = namo;
        this.action = null;
        this.action += () => action(transform.position,persent);
        this.backAtt = backAtt;
    }

    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag != "Namo") return;
        if (HitDamage(collision).Item1)
        {
            if (namo.Skill2())
                Debuf(collision);
            if(meetDestroy)
                DestorySelf();
        }
    }

    private void Debuf(Collider2D collision)
    {
        Namo namo = collision.GetComponent<Namo>();

        if(namo.IsState<Inferno4Buf>())
        {
            action?.Invoke();
            namo.RemoveState<Inferno4Buf>();
        }
        else if(namo.IsState<Inferno3Buf>())
        {
            namo.RemoveState<Inferno3Buf>();
            namo.AddState(new Inferno4Buf(namo,999999),spr[3]);
        }
        else if(namo.IsState<Inferno2Buf>())
        {
            namo.RemoveState<Inferno2Buf>();
            namo.AddState(new Inferno3Buf(namo,999999),spr[2]);
        }
        else if(namo.IsState<Inferno1Buf>())
        {
            namo.RemoveState<Inferno1Buf>();
            namo.AddState(new Inferno2Buf(namo,999999),spr[1]);
        }
        else 
        {
            namo.AddState(new Inferno1Buf(namo,999999),spr[0]);
        }
    }

    protected override void Move()
    {
        if(backAtt)
        speed -= 3f * Time.deltaTime;
        transform.Translate(Vector3.up * speed * Time.deltaTime);
    }
}

public class Inferno1Buf : BufBase
{
    public Inferno1Buf(Namo namo, float time) : base(namo, time){}
    public override void Init(){}
}
public class Inferno2Buf : BufBase
{
    public Inferno2Buf(Namo namo, float time) : base(namo, time){}
    public override void Init(){}
}
public class Inferno3Buf : BufBase
{
    public Inferno3Buf(Namo namo, float time) : base(namo, time){}
    public override void Init(){}
}
public class Inferno4Buf : BufBase
{
    public Inferno4Buf(Namo namo, float time) : base(namo, time){}
    public override void Init(){}
}