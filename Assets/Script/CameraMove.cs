using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraMove : MonoBehaviour
{
    [SerializeField]
    private GameObject target;

    void Update()
    {
        transform.position = target.transform.position + Vector3.back*10;
    }
}
