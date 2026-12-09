using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class NamoNineTailGuard : NamoExplodeGuard
{
    [SerializeField] private Sprite buffSprite;
    [SerializeField] private ParticleSystem guardEffect;

    protected override void OnEnable()
    {
        life = 5;
        //초기화
        ResetEvent();
    }
    public override void SetLife(float lifeTime)
    {
        life = lifeTime;
    }
    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        //base.OnTriggerEnter2D(collision);
        if (collision.tag != "Namo") return;
        if(myNamo.GetMyTeam() != collision.GetComponent<Namo>().GetMyTeam()) return;
        HitBuff(collision,() =>new ExplodeGuardBuff(this.myNamo,2,100),buffSprite,0);
    }
}