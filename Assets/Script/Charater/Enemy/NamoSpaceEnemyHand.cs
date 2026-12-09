using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NamoSpaceEnemyHand : AttHandObject
{
    public NamoSpaceMagician boss; // 보스 Transform
    private SpriteRenderer sr;
    private Material mat;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        mat = sr.material;
    }

    public void Update()
    {

        if (mat != null && boss != null)
        {
            Debug.Log("Update Material Properties");
            mat.SetVector("_Center", boss.transform.position);
            mat.SetFloat("_Radius", boss.radius);
        }
    }
}
