using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StageBackGround : MonoBehaviour
{
    public bool down;
    void Update()
    {
        if(!down)
        {
        }
        else
        {
            transform.position = transform.position + (Vector3.down * Time.deltaTime * 4f);
        }
        if(transform.position.y < -3)
        {
            transform.position = transform.position + (Vector3.up * 3);
        }
    }
}
