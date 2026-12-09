using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestCode : MonoBehaviour
{
    public float time;
    public float xoffset;
    public float yoffset;
    private Namo Namo;
    public bool HP;
    private void Start()
    {
        Namo = transform.parent.GetComponent<Namo>();
    }
    void Update()
    {
        transform.rotation = Quaternion.identity;
        if(HP)
        {
            transform.position = transform.parent.position + Vector3.up * (0.24f+ yoffset) + Vector3.right * xoffset*Namo.GetMyTransform().localScale.x;
        }
        else
        {
        transform.position = transform.parent.position + Vector3.up * (0.24f+ yoffset) + Vector3.right * xoffset;

        }
    }

}
