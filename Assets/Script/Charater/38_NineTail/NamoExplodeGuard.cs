using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class NamoExplodeGuard : AttThrowObject
{
    [SerializeField] private Sprite buffSprite;

    public int type = 0;
    protected override void OnEnable()
    {
        life = 5;
        //초기화
        ResetEvent();
    }
    public virtual void SetLife(float lifeTime)
    {
        life = lifeTime;
    }
    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        //base.OnTriggerEnter2D(collision);
        if (collision.tag != "Namo") return;
        if (myNamo.GetMyTeam() != collision.GetComponent<Namo>().GetMyTeam()) return;
        HitBuff(collision, () => new NineTailBuf(this.myNamo, 2), buffSprite, 0);
    }
    
    public class NineTailBuf : BufBase
    {
        
        public NineTailBuf(Namo namo, int time) : base(namo, time)
        {
        }

        public override void Init()
        {
            namo.AddResistGuard(AttType.Explode, 100);
            
            namo.AddDef(10);
        }
        public override bool RemoveBuf()
        {

            if (!base.RemoveBuf()) return false;
            namo.AddResistGuard(AttType.Explode, -100);
            namo.AddDef(-10);
            return true;
        }   
    } 
}