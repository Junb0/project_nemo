using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CrownRing : AttAuraObject
{
    float timer;
    private BoxCollider2D box;
    private Namo namo;
    protected override bool ShouldRegister => false;

    public void Init()
    {
        timer = 0;
        namo = transform.parent.GetComponent<Namo>();

        SetDefault(namo, 0, namo.GetMyTeam(), null, Vector2.zero, persent:50*StageSpecialStat.auraDamage, life:100000);
        box.size = Vector2.one;
        transform.localPosition = Vector2.zero;
    }
    private void Awake()
    {
        box = GetComponent<BoxCollider2D>();
    }
    protected override void Update()
    {
        if(namo == null)
        {
            return;
        }
        timer += Time.deltaTime;
        if(timer > 0.5f)
        {
            timer-=0.5f;
            box.enabled = !box.enabled;
        }
        base.Update();
    }
}