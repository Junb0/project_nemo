using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using System;

public class AttackExplodeCrossBow : AttExplodeObject
{
    Action unityaction;
    public void SetEvent(UnityAction<Vector2,float> action)
    {
        unityaction = null;
        unityaction += () => action(transform.position, persent);
    }
    protected override void OnTriggerEnter2D(Collider2D collision) 
    {
        base.OnTriggerEnter2D(collision);
        if (collision.tag != "Namo") return;
        {
            if(collision.GetComponent<Namo>().IsState<Debuf_Oil>())
            {
                collision.GetComponent<Namo>().RemoveState<Debuf_Oil>();
                unityaction();
            }
        }
    }
}
public class Debuf_Oil : DummyBuff, DeBufBase
{
    public Debuf_Oil(Namo namo, float time) : base(namo, time)
    {
    }
}
