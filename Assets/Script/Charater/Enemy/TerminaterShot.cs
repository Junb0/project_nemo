using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TerminaterShot : AttThrowObject
{
    float timer = 0;
    public void Init()
    {
        timer = 1f;
        GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 0.5f);
        GetComponent<BoxCollider2D>().enabled = false;
    }
    protected override void Update()
    {
        base.Update();
        timer -= Time.deltaTime;
        if(timer < 0)
        {
            GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 1);
            GetComponent<BoxCollider2D>().enabled = true;
            
            Transform t = StageBinder.namoDeckCreate.transform.Find("DamageEffect").Find("NemoList").Find("White");
            float dis = 99999999f;
            int index = -1;
            for(int i=0;i<t.childCount;i++)
            {
                if(t.GetChild(i).gameObject.activeSelf == false)continue;
                float d = Vector2.Distance(t.GetChild(i).position, transform.position);
                if(d < dis)
                {
                    dis = d;
                    index = i;
                }
            }
            Vector3 quaternionToTarget = Quaternion.Euler(0, 0, 1) * (t.GetChild(index).position - transform.position);
            Quaternion targetRotation = Quaternion.LookRotation(forward: Vector3.forward, upwards: quaternionToTarget);
            transform.rotation = targetRotation;
        }
        
    }
}
