using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class NamoLightningWizardAttackEffect : EffectLightning
{
    private Transform bTransform;
    private Transform eTransform;

    private int count;
    private float life;

    void OnEnable()
    {
        life = 1;
        count = 0;
    }
    public void SetBasePosition(Transform begin, Transform end)
    {
        bTransform = begin;
        eTransform = end;
        SetPosition(begin.position, end.position);

    }
    protected override void Update()
    {
        if(count==0)
        {
        base.Update();
        count = 1;
        }

        arcTimer=0;
        life -= Time.deltaTime*2;

        GetComponent<LineRenderer>().startColor = new Color(1,1,1,life);
        GetComponent<LineRenderer>().endColor = new Color(1,1,1,life);
    }
}
