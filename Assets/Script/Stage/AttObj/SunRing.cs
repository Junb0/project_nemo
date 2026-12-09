using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class AttAuraObject : AttThrowObject, IAura
{
    public virtual void AddPower(float power)
    {
        damageMultiplier += power;
    }
    public virtual void AddSize(float size)
    {
        transform.localScale += Vector3.one * size;
    }
    
}
public class SunRing : AttAuraObject
{
    float timer;
    private BoxCollider2D box;
    private Namo namo;
    protected override bool ShouldRegister => false;

    public void Init(int level, float damageMultiplier)
    {
        timer = 0;
        namo = transform.parent.GetComponent<Namo>();
        
        SetDefault(namo, 0, namo.GetMyTeam(), null, Vector2.zero, persent:100*damageMultiplier*StageSpecialStat.auraDamage, life:100000);
        transform.localScale = new Vector3(1f, 1f, 1f);
        SetNetureDamage(namo.GetHpm()/50f);

        GetComponent<BoxCollider2D>().size = new Vector2(1f, 1f);
        SetSoundEffect(521);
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