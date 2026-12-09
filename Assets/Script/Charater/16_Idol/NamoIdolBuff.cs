using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class NamoIdolBuff : AttThrowObject
{
    [SerializeField] private Sprite buffSprite;

    public float type = 0;
    protected override void OnEnable()
    {
        life = 5;
        //초기화
        ResetEvent();
    }
    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        //base.OnTriggerEnter2D(collision);
        if (collision.tag != "Namo") return;
        HitBuff(collision,() =>new IdolBuff(this.myNamo,2,type),buffSprite,0);
    }
}
public class IdolBuff : DamageBuff
{
    public IdolBuff(Namo namo, float time, float type) : base(namo, time, type)
    {}
}