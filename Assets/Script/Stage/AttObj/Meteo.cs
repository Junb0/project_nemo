using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Meteo : MonoBehaviour
{
    [SerializeField] private GameObject meteo;
    [SerializeField] private GameObject superMeteo;
    [SerializeField] private Sprite spr;

    private float timer;
    private bool isEnd;
    private int level = 0;
    public float damage;
    public void OnEnable()
    {
        timer = 0;
        isEnd = false;
        GetComponent<ParticleSystem>().Play(); 
    }
    public void Init(int level)
    {
        this.level = level;

    }

    public void Update()
    {
        if(!isEnd)
        transform.position += new Vector3(-3, -3, 0)*Time.deltaTime;
        timer += Time.deltaTime;
        if (timer >= 1 && !isEnd)
        {
            GameObject G;
            if(level <= 3)
            G = BattlePullingManager.InstantiatePulling(meteo);
            else
            G = BattlePullingManager.InstantiatePulling(superMeteo);
            AttExplodeObject att = G.GetComponent<AttExplodeObject>();
            att.SetDefault(null, 0, Team.White, spr, transform.position,100);
            if(level<=2)
            {
                att.SetNetureDamage(damage*StageSpecialStat.starDamage);
            }
            else if(level == 3)
            {
                att.SetNetureDamage(damage*3/5*StageSpecialStat.starDamage);
            }
            else if(level == 4)
            {
                att.SetNetureDamage(damage*(6+StageSpecialStat.starCount)*StageSpecialStat.starDamage*0.1f*1.5f);
            }
            att.SetAnimation("HitSomeTime");
            EventBroadcaster.Broadcast(new PlaySFX(518, transform.position));
            isEnd = true;
        }
        if(timer>=6)
        {
            Destroy(gameObject);
        }
    }
}
