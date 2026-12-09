using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class GrabExplodeBuf : BufBase
{
    float count = 0;
    bool isGrab = false;
    public GameObject attobj = AddressableLoader.Load<GameObject>("Nemo/AttackObj/ExplodeObj");
    public Sprite attackObjSprite = AddressableLoader.Load<Sprite>("Namo/Sprite/1003/MagicBall");
    public GrabExplodeBuf(Namo namo, float time) : base(namo, time)
    {
    }
    public override void Init()
    {
    }
    public void CreateExplodeObj(Vector2 pos)
    {
        //if (!gameObject.activeSelf) return;
        GameObject G = BattlePullingManager.InstantiatePulling(attobj);
        AttExplodeObject att = G.transform.GetComponent<AttExplodeObject>();

        att.SetDefault(namo, 0, Team.White, attackObjSprite, pos, speed: 0, persent: 500);
        att.meetDestroy = false;

        float randomAngle = Random.Range(0f, 360f);
        att.transform.rotation = Quaternion.Euler(0f, 0f, randomAngle);
        att.SetKnockBackPower(20);

        att.GetComponent<TrailRenderer>().startColor = Color.blue;
        att.GetComponent<TrailRenderer>().endColor = Color.white;
        att.SetAnimation("MaxExplode");
    }
    public override void UpdateBuf()
    {
        base.UpdateBuf();
        if(namo.GetTargetNamo() != null)
        count += Time.deltaTime;
        if(count>=4.6f & !isGrab)
        {
            isGrab = true;
            Transform t = namo.transform.parent.parent.Find("Black");
            for(int i=0;i<t.childCount;i++)
            {
                if (t.GetChild(i).gameObject.activeSelf)
                {
                    Namo namo = t.GetChild(i).GetComponent<Namo>();
                    Vector2 dir = (this.namo.transform.position - namo.transform.position);
                    namo.SetXspeed(dir.x * 10f);
                    namo.SetYspeed(dir.y * 10f);

                }
            }
        }
        if(count >= 5)
        {
            count = 0;
            isGrab = false;
            CreateExplodeObj(namo.transform.position);
        }
    }
}
