using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpinAttack : MonoBehaviour
{
    [SerializeField]
    private float m_Speed;
    void Update()
    {
        transform.Rotate(Vector3.forward * m_Speed * Time.deltaTime);
    }
}
