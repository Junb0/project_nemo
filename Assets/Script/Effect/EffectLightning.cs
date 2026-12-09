using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class EffectLightning : MonoBehaviour
{
    protected LineRenderer lineRenderer;

    [SerializeField]
    protected Vector3 beginPosition;
    [SerializeField]
    protected Vector3 endPosition;

    [SerializeField]
    protected int segmentCount = 32;

    [SerializeField]
    protected float arcFrequency = 2f;
    [SerializeField]
    protected float arcAmplitude = 10f;

    [SerializeField]
    protected float arcSpeed = 2f;
    protected float arcTimer;
    protected float arcSeed;

    [SerializeField]
    protected float randomFrequency = 5f;
    [SerializeField]
    protected float randomAmplitude = 4f;

    [SerializeField]
    protected float randomSpeed = 1f;
    protected float randomTimer;

    protected void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
    }

    protected void Start()
    {
        arcTimer = 0f;
        randomTimer = 0f;
    }
    public void SetPosition(Vector3 begin, Vector3 end)
    {
        beginPosition = begin;
        endPosition = end;
        arcSeed = Random.Range(0f, 100f);
    }

    protected virtual void Update()
    {
        arcTimer += Time.deltaTime * arcSpeed;
        randomTimer += Time.deltaTime * randomSpeed;
        if (arcTimer > 1f)
        {
            arcTimer -= 1f;
            arcSeed = Random.Range(0f, 100f);
        }

        lineRenderer.positionCount = segmentCount + 1;
        for (int i = 0; i < segmentCount + 1; ++i)
        {
            float t = (float)i / (float)segmentCount;
            float displacement = Mathf.Clamp01(Mathf.Sin(Mathf.PI * t) * 4.0f);

            Vector3 position = Vector3.Lerp(beginPosition, endPosition, t);
            Vector3 vertical_normal = Vector3.Cross(endPosition - beginPosition, Vector3.forward).normalized;
            float vertical_magnitude = (Mathf.PerlinNoise(arcSeed + t * arcFrequency, 0.0f) - 0.5f) * arcAmplitude * arcTimer;

            Vector3 offset1 = vertical_normal * vertical_magnitude * displacement;
            Vector3 offset2 = new Vector3(Mathf.PerlinNoise((t - randomTimer) * randomFrequency, 0f), Mathf.PerlinNoise(0f, (t - randomTimer) * randomFrequency));
            offset2 -= Vector3.one * 0.5f;
            offset2 *= randomAmplitude * arcTimer * displacement;

            position += offset1 + offset2;

            lineRenderer.SetPosition(i, position);
        }
    }
}
