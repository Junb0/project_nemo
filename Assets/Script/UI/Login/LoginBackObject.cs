using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoginBackObject : MonoBehaviour
{
    [SerializeField] private Transform centerTransform;

    private float t = 1f;
    private float speed = 0.2f;

    private float range;

    public void Awake()
    {
        range = Vector3.Distance(transform.position, centerTransform.position);

        t = Random.Range(-1f, 1f);
    }

    public void Update()
    {
        t += Time.deltaTime * speed;

        if (t > 1f)
            t = -1f;

        Vector3 a = new Vector3();

        a.x = centerTransform.position.x + Mathf.Cos(t * Mathf.PI) * range;
        a.y = centerTransform.position.y + Mathf.Sin(t * Mathf.PI) * range;
        a.z = transform.position.z;
        transform.position = a;

        transform.up = transform.position - centerTransform.position;
    }
}
