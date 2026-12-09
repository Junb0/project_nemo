using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BowSpecialAttackObj : AttThrowObject
{

    private Sprite spr1;
    private Sprite spr2;

    public void SetDebufSprite(Sprite spr1, Sprite spr2, Namo namo)
    {
        this.spr1 = spr1;
        this.spr2 = spr2;
    }

    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        if (HitDamage(collision).Item1)
        {
            if (myNamo.Skill1())
                Debuf(collision);
            DestorySelf();
        }
    }

    private void Debuf(Collider2D collision)
    {
        if (myNamo.IsState<BowSecondBuf>())
        {
            SetPersent((int)(this.myNamo.GetSkillFactorSkill1(0)*myNamo.GetSkillDamagePersent(0)));
            plusCritical = 100;
            HitDamage(collision);
            
            myNamo.RemoveState<BowSecondBuf>();
        }
        else if (myNamo.IsState<BowFirstBuf>())
        {
            myNamo.RemoveState<BowFirstBuf>();
            myNamo.AddState(new BowSecondBuf(myNamo, 999999), spr2);
        }
        else 
        {
            myNamo.AddState(new BowFirstBuf(myNamo, 999999), spr1);
        }
    }
}
public class BowFirstBuf : BufBase
{
    public BowFirstBuf(Namo namo, float time) : base(namo, time)
    {
    }
    public override void Init()
    {
    }
}
public class BowSecondBuf : BufBase
{
    public BowSecondBuf(Namo namo, float time) : base(namo, time){}
    public override void Init()
    {
    }
}