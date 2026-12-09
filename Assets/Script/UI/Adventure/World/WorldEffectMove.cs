using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WorldEffectMove : MonoBehaviour
{
    void Update()
    {
        transform.Translate(Vector3.up * Time.deltaTime * 1f);
        if(transform.position.y > 0.48f)
        {
            transform.position = new Vector3(transform.position.x, -0.48f, transform.position.z);
        }
    }
}
