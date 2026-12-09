using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NamoPsychicDef : MonoBehaviour
{
    public Team team;
    public float life;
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
            if(other.GetComponent<AttObject>().GetMyTeam() != team)
            other.transform.Rotate(0,0,180);
        }
    }
}
