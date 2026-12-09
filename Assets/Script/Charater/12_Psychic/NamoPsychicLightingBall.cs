using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NamoPsychicLightingBall : AttThrowObject
{
    [SerializeField]
    private GameObject lighting;
    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag != "Namo") return;
        Namo namo = collision.GetComponent<Namo>();
        if (namo.GetMyTeam() == GetMyTeam()) return;

        int dis = 2;

        int dir = 0;
        //dir = 위0 오른쪽1 아래2 왼쪽3
        float y = namo.transform.position.y - transform.position.y;
        float x = namo.transform.position.x - transform.position.x;
        if (Mathf.Abs(y) > Mathf.Abs(x))
        {
            if(y>0)dir =0;
            else dir =2;
        }
        else
        {
            if(x>0)dir =1;
            else dir =3;
        }
        if(dir == 0)
        {
            namo.transform.position = new Vector3(namo.transform.position.x, transform.position.y + 2);
        }
        else if(dir == 1)
        {
            namo.transform.position = new Vector3(transform.position.x + 2, namo.transform.position.y);
        }
        else if(dir == 2)
        {
            namo.transform.position = new Vector3(namo.transform.position.x, transform.position.y - 2);
        }
        else if(dir == 3)
        {
            namo.transform.position = new Vector3(transform.position.x - 2, namo.transform.position.y);
        }
        
        EventBroadcaster.Broadcast(new PlaySFX(522, transform.position));
    }
}
