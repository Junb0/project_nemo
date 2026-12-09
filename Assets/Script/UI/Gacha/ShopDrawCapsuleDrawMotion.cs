using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShopDrawCapsuleDrawMotion : MonoBehaviour
{
    private Transform cacheTransform;
    private Vector3 initialPosition;

    float time = 0f;

    float xVelocity = 0f;
    float yVelocity = 0f;
    float rVelocity = 0f;

    private void Awake()
    {
        cacheTransform = GetComponent<Transform>();
        initialPosition = cacheTransform.localPosition;
    }

    private void OnEnable()
    {
        time = 0f;
        xVelocity = Random.Range(-1000f, 1000f);
        yVelocity = Random.Range(2000f, 4000f);
        rVelocity = Random.Range(-720f, 720f);
    }

    public void Update()
    {
        time += Time.deltaTime;

        if (time > 3f)
        {
            gameObject.SetActive(false);
            return;
        }

        float x = initialPosition.x + xVelocity * time;
        float y = initialPosition.y - 4000f * time * time + yVelocity * time;

        cacheTransform.localPosition = new Vector3(x, y, 0f);
        cacheTransform.localRotation = Quaternion.Euler(0f, 0f, time * rVelocity);
        cacheTransform.localScale = Vector3.one * (1f + time);
    }
}
