using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class QuteNamo : MonoBehaviour
{
    public int mode = 0;

    public float speed = 0.3f;

    private float life = 0;
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.tag != "Namo") return;
        NamoPush(collision.transform);
    }

    protected virtual void NamoPush(Transform other)
    {
        if (transform.position != other.position)
        {
            transform.position = (Vector2)(transform.position + ((transform.position - other.transform.position).normalized) * Time.deltaTime / 2);
        }
        else
        {
            transform.position = transform.position += Vector3.up * UnityEngine.Random.Range(-0.01f, 0.01f);
        }
    }
    public void Update()
    {

        if(mode == 0)
        {
            GetComponent<Animator>().speed = 0.3f;
            if (Random.Range(0,200) == 0)
            {
                mode = Random.Range(1,3);
                life = 1;
            }
        }
        else if(mode == 1)
        {
            GetComponent<Animator>().speed = 1f;
            Debug.DrawRay(transform.position + transform.right * 0.16f, transform.up, Color.red);
            Debug.DrawRay(transform.position + transform.right * -0.16f, transform.up, Color.red);
            RaycastHit2D hit = Physics2D.Raycast(transform.position +  transform.right * 0.16f,  transform.up, 0.16f + Time.deltaTime * speed, LayerMask.GetMask("Wall"));
            RaycastHit2D hit2 = Physics2D.Raycast(transform.position + transform.right * -0.16f, transform.up, 0.16f + Time.deltaTime * speed, LayerMask.GetMask("Wall"));
            if (hit.collider != null || hit2.collider != null)
            {
                mode = 0;
                life = 1;
            }
            else
            {
                transform.Translate(Vector2.up * Time.deltaTime * speed);
            }
            if (MinusLife())
            {
            if (Random.Range(0,200) == 0)
            {
                mode = Random.Range(0,3);
                life = 1;
            }
            }

        }
        else if(mode == 2)
        {
            GetComponent<Animator>().speed = 0.3f;
            transform.Rotate(Vector3.forward*Time.deltaTime*100f);
            if (MinusLife())
            {            
            if (Random.Range(0,30) == 0)
            {
                mode = Random.Range(0,3);
                life = 1;
            }
            }
        }
        }
    private bool MinusLife()
    {
        if(life > 0)
        {
            life-=Time.deltaTime;
            return false;
        }
        else
        {
            return true;
        }
    }
}