using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpgradeRing : AttAuraObject
{
    float timer;
    private BoxCollider2D box;
    private Namo namo;
    private int level;
    protected override bool ShouldRegister => false;


    public void Init(int level, float damageMultiplier)
    {
        this.level = level;
        timer = 0;
        namo = transform.parent.GetComponent<Namo>();
        
        Team team = namo.GetMyTeam();
        if(team == Team.Black)
        {
            team = Team.White;
        }
        else
        {
            team = Team.Black;
        }
        SetDefault(namo, 0, team, null, Vector2.zero, persent:0, life:100000);
        SetNetureDamage(0);

        GetComponent<BoxCollider2D>().size = new Vector2(1f, 1f);
        //SetSoundEffect(519);
        transform.localPosition = Vector2.zero;
    }

    
    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        //base.OnTriggerEnter2D(collision);
        if (collision.tag != "Namo") return;
        if(collision.GetComponent<Namo>().GetMyTeam() == namo.GetMyTeam())
        HitBuff(collision,()=>new UpgradeRingBuf(namo, 2f, (int)(level * 30 * damageMultiplier)), AddressableLoader.GetSprite("Trait/Sprite/UpgradeRing"), team : 1);
    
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
public class UpgradeRingBuf : BufBase
{
    IDamageChain damageChain;
    int speedIndex = 0;
    int damageIndex = 0;
    public UpgradeRingBuf(Namo namo, float time, int level) : base(namo, time)
    {
        this.level = level;
    }
    public override void Init()
    {
        speedIndex = namo.StatAdd(new modifierStat()
        {
            statType = NamoStat.StatType.AttackSpeed,
            type = NamoStat.ModifierType.Additive,
            value = 0.01f * level,
            layer = StatLayer.FinalMultiply,
        });
        damageIndex = namo.StatAdd(new modifierStat()
        {
            statType = NamoStat.StatType.Damage,
            type = NamoStat.ModifierType.Additive,
            value = 0.01f * level,
            layer = StatLayer.FinalMultiply,
        });
    }
    public override bool RemoveBuf()
    {
        if (!base.RemoveBuf()) return false;
        namo.StatRemove(speedIndex, NamoStat.StatType.AttackSpeed);
        namo.StatRemove(damageIndex, NamoStat.StatType.Damage);
        return true;
    }
}