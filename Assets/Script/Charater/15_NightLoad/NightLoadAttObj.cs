using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NightLoadAttObj : AttThrowObject
{
    [HideInInspector]
    public Transform target;
    [HideInInspector]
    public Transform team;

    public float spinSpeed = 400;

    public int Lcount;

    private float startPersent;


    protected override void Move()
    {
        if (target == null || target.gameObject.activeSelf == false)
        {
            FindEnemy();
            return;
        }
        Vector3 myPos = transform.position;
        Vector3 quaternionToTarget;
        quaternionToTarget = Quaternion.Euler(0, 0, 1) * (target.position- myPos);
        Quaternion targetRotation = Quaternion.LookRotation(forward: Vector3.forward, upwards: quaternionToTarget);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, Time.deltaTime*spinSpeed);//����

        transform.Translate(Vector3.up * speed * Time.deltaTime);
    }
    protected override (bool,float) HitDamage(Collider2D collision)
    {   
        (bool hit, float t_damage) = base.HitDamage(collision);
        bool b = hit;
        if (b)
            FindEnemy();
        else return (b, 0);
        
        if (Lcount == 4)
            persent *= 0.2f; 
        Lcount--;
        if(Lcount < -99)
        {
            DestorySelf();
        }
        return (b,t_damage);
    }
    private void FindEnemy()
    {
        Transform t;
        if (myTeam ==Team.Black)
        {
            t = team.parent.GetChild(0);
        }
        else
        {
            t = team.parent.GetChild(1);
        }
        float min = 1000;
        Transform temp_target = target;
        for(int i=0;i<t.childCount;i++)
        {
            if(t.GetChild(i) == temp_target) continue;
            if(t.GetChild(i).gameObject.activeSelf == false) continue;
            float dis = Vector2.Distance(t.GetChild(i).position, transform.position);
            if (min > dis)
            {
                min = dis;
                target = t.GetChild(i);
            }
        }
    }
    protected override void OnEnable() {
        base.OnEnable();
        Lcount = 4;
    }
}
