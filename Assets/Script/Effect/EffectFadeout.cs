using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EffectFadeout : MonoBehaviour
{
    [SerializeField]
    SpriteRenderer sprite;
    [SerializeField]
    TrailRenderer sprite2;
    public float speed;
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        if (sprite != null)
        {
            sprite.color = sprite.color - Color.black * Time.deltaTime * speed;
        }
        if (sprite2 != null)
        {
            sprite2.startColor = sprite2.startColor - Color.black * Time.deltaTime * speed;
            sprite2.endColor = sprite2.endColor - Color.black * Time.deltaTime * speed;
        }
    }
}
