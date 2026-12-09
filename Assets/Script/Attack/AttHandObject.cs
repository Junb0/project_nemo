using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class AttHandObject : AttObject
{
    protected void OnEnable()
    {
        //SetMyNamo(transform.parent.GetComponent<Namo>());
        //Timer.AddTimer(0.2f, start);  
    }
    protected void OnDisable()
    {
        //Timer.RemoveTimer(start);
    }
    public void HandInit(Namo namo = null)
    {

        Collider2D collider2D = GetComponent<Collider2D>();
        Vector2 tsize = Vector2.zero;
        if (collider2D is BoxCollider2D)
        {
            BoxCollider2D boxCollider2D = collider2D as BoxCollider2D;
            tsize = boxCollider2D.size;
        }
        else if (collider2D is CircleCollider2D)
        {
            CircleCollider2D circleCollider2D = collider2D as CircleCollider2D;
            tsize = new Vector2(circleCollider2D.radius * 2f, circleCollider2D.radius * 2f);
        }

        if (namo != null)
            SetMyNamo(namo);
        else
            SetMyNamo(transform.parent.GetComponent<Namo>());
    }
}
