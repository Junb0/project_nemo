using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UnboxingProjectile : MonoBehaviour
{

    public void Update()
    {
        transform.position += Vector3.up * Time.deltaTime * 1;
    
        if(transform.position.y > 5)
        {
            ObjectPool.Recycle(this);
        }
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("UnboxingBox"))
        {
            UnboxingBox unboxingBox = other.GetComponent<UnboxingBox>();
            unboxingBox.TakeDamage(1);
            ObjectPool.Recycle(this);
        }
    }
}
