using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IAura
{
    public void AddPower(float power);
    public void AddSize(float size);
}
public class SpaceRing : AttAuraObject
{
    public float power;
    float timer;
    private BoxCollider2D box;
    private Namo namo;
    protected override bool ShouldRegister => false;

    public void Init(int level, float damageMultiplier)
    {
        power = 1;
        timer = 0;
        namo = transform.parent.GetComponent<Namo>();
        if(level == 1)
        {
            SetDefault(namo, 0, namo.GetMyTeam(), null, Vector2.zero, persent: 100, life:100000);
            netureDamage = (namo.GetAttDamage()*0.2f + namo.GetHpm() *0.005f) *damageMultiplier*StageSpecialStat.auraDamage;
            transform.localScale = new Vector3(1f, 1f, 1f);
        }
        else if(level == 2)
        {
            SetDefault(namo, 0, namo.GetMyTeam(), null, Vector2.zero, persent:100, life:100000);
            
            netureDamage = (namo.GetAttDamage()*0.3f + namo.GetHpm() *0.01f) *damageMultiplier*StageSpecialStat.auraDamage;
            transform.localScale = new Vector3(1.4f, 1.4f, 1.4f);
        }
        else if(level == 3)
        {
            SetDefault(namo, 0, namo.GetMyTeam(), null, Vector2.zero, persent:100, life:100000);
            netureDamage = (namo.GetAttDamage()*0.4f + namo.GetHpm() *0.015f) *damageMultiplier*StageSpecialStat.auraDamage;
            transform.localScale = new Vector3(1.4f, 1.4f, 1.4f);
            SetAttackDebuf(() => new SpaceAniSpeedDownBuf(namo, 1f, -0.3f), AddressableLoader.GetSprite("Trait/Sprite/SpaceAttSpdDown"));
        }
        GetComponent<BoxCollider2D>().size = new Vector2(1f, 1f);
        SetSoundEffect(519);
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
public class SpaceAniSpeedDownBuf : AnimationSpeedBuf, DeBufBase
{
    public SpaceAniSpeedDownBuf(Namo namo, float time, float speed) : base(namo, time, speed){}
}