using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackObjCrossBowAttackUp : AttThrowObject
{
    protected override void OnTriggerEnter2D(Collider2D collision) 
    {
        base.OnTriggerEnter2D(collision);
        if (collision.tag != "Namo") return;
        if(myNamo ==null) return;
        if (myNamo.Skill3() == false) return;
        {
            persent =  (int)(persent * (100+myNamo.GetSkillFactorSkill3(0))/100);
        }
    }
}
