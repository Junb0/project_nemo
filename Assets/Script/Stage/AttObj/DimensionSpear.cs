using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DimensionSpear : MonoBehaviour
{
    float timer;
    [SerializeField] GameObject obj;
    [SerializeField] private Sprite spr;
    bool check;

    public float damage;
    int level = 1;
    
    private void OnEnable() {
        timer = 0;
        check = false;
    }
    private void Update() {
        timer += Time.deltaTime;
        if(timer > 2f && !check)
        {
            check = true;
            SummonSpear();
        }
        if(timer>=3)
        {
            timer = 0;
            gameObject.SetActive(false);
        }
    }
    public void Init(int level)
    {
        this.level = level;
    }
    private void SummonSpear()
    {
        GameObject G = BattlePullingManager.InstantiatePulling(obj);
        AttThrowObject att = G.GetComponent<AttThrowObject>();
        att.SetDefault(null, 1, Team.White, spr, transform.position, 100, 3, life: 6);
        att.GetComponent<BoxCollider2D>().size = new Vector2(0.117f, 0.48f);
        att.SetNetureDamage(damage);
        att.meetDestroy = false;
        Transform t = StageBinder.namoDeckCreate.transform;
        t = t.Find("DamageEffect").Find("NemoList").Find("Black");
        //t안의 자식중 제일 가까운 객체를 쳐다보도록 한다.
        Vector2 pos = Vector2.zero;
        float dis = 123456789;
        for (int i = 0; i < t.childCount; i++)
        {
            if (t.GetChild(i).gameObject.activeSelf)
            {
                if (dis > Vector2.Distance(t.GetChild(i).position, att.transform.position))
                {
                    dis = Vector2.Distance(t.GetChild(i).position, att.transform.position);
                    pos = t.GetChild(i).position;
                }
            }
        }
        att.transform.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(pos.y - att.transform.position.y, pos.x - att.transform.position.x) * Mathf.Rad2Deg);
        att.transform.Rotate(0, 0, -90);
        att.transform.localScale = Vector3.one * 3;
        if (level == 3)
        {
            att.SetAttackDebuf(() => new DebufTimeScaleBuff(null, 0.6f, 0), AddressableLoader.GetSprite("Icon/Sprite/TimeStop"));
        }
        att.SetStartTrail(new Color(0.4f, 0.9f, 1));
        att.SetEndTrail(new Color(0.4f, 0.9f, 1));
        att.SetSoundEffect(515);
        EventBroadcaster.Broadcast(new PlaySFX(516, transform.position));
    }
    
}
