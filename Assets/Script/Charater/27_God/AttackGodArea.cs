using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class AttackGodArea : AttThrowObject
{
    public int mode = 0;//0= 기본, 1 = 공업, 2 = 공다운
    public float healPower = 0;

    public Sprite buffSprite1;
    public Sprite buffSprite2;
    protected override bool ShouldRegister => false;
    protected override void OnEnable()
    {
        base.OnEnable();
    }
    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        //base.OnTriggerEnter2D(collision);
        if (collision.tag != "Namo") return;
        HitHeal(collision, healPower);
        if(mode == 1)
        {
            if(collision.GetComponent<Namo>().GetMyTeam() == myNamo.GetMyTeam())
            if(collision.GetComponent<Namo>().IsState<God1Buff>())collision.GetComponent<Namo>().RemoveState<God1Buff>();
            HitBuff(collision,()=>new God1Buff(myNamo,3,myNamo.GetSkillFactorSkill2(1)/100f),buffSprite1,0);
        }
        else if(mode == 2)
        {
            if(collision.GetComponent<Namo>().GetMyTeam() != myNamo.GetMyTeam())
            if(collision.GetComponent<Namo>().IsState<GodDebuf>())collision.GetComponent<Namo>().RemoveState<GodDebuf>();
            HitBuff(collision,()=>new GodDebuf(myNamo,3,-myNamo.GetSkillFactorSkill3(1)/100f),buffSprite1,1);
        }
    }
    public void SetInit(Namo n,Sprite spr, Sprite spr2)
    {
        myNamo = n;
        life = 999999;
        meetDestroy = false;
        buffSprite1 = spr;
        gameObject.SetActive(true);
        myTeam = n.GetMyTeam();
        Off();
        buffSprite2 = spr2;
        healPower = myNamo.GetSkillFactorSkill1(0);
        ResetEvent();
    }
    public void SetAttackUpMode()
    {
        mode = 1;
        GetComponent<SpriteRenderer>().color = Color.yellow;
        myNamo.AddTimer(5,Off);
    }
    public void SetAttackDownMode()
    {
        mode = 2;
        GetComponent<SpriteRenderer>().color = Color.black/2;
        myNamo.AddTimer(5,Off);
    }
    public void Off()
    {
        mode = 0;
        GetComponent<SpriteRenderer>().color = Color.white - new Color(0,0,0,0.6f);
    }
}
public class God1Buff : DamageBuff
{
    public God1Buff(Namo namo, float time, float damage) : base(namo, time, damage)
    {}
}

public class GodDebuf : DamageBuff, DeBufBase
{
    public GodDebuf(Namo namo, float time, float damage) : base(namo, time, damage)
    {}
}
