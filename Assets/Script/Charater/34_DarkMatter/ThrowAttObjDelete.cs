using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThrowAttObjDelete : MonoBehaviour
{    public float life;
    public void Update()
    {
        life -= Time.deltaTime;
        if(life <= 0)
        {
            gameObject.SetActive(false);
        }
    }
    public void OnTriggerEnter2D(Collider2D other) {
        
        if(other.tag =="AttackThrow")
        {   
            other.gameObject.SetActive(false);
        }
    }
}
