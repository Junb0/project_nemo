using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpaceAttackHand : AttHandObject
{
    [SerializeField]
    private GameObject backUnitObj;
    [SerializeField]
    private NamoSpaceSwordMan namo;
    [SerializeField] private GameObject portalEffect;
    protected override void SuccsesHit(Collider2D collision)
    {
        base.SuccsesHit(collision);
        if(namo.isWarp)
        {
        GameObject G = BattlePullingManager.InstantiatePulling(portalEffect);
        G.transform.position = collision.transform.position;

        GameObject g = BattlePullingManager.InstantiatePulling(backUnitObj);
        g.GetComponent<BackUnitObj>().Init(collision.transform.position, namo.GetSkillFactorSkill2(1), collision.gameObject,effect:portalEffect);
        collision.transform.position = collision.transform.position + new Vector3(0, 10000,0);
        }
        else if(namo.isRandomTeleport)
        {

        GameObject G = BattlePullingManager.InstantiatePulling(portalEffect);
        G.transform.position = collision.transform.position;

        collision.transform.position = collision.transform.position + Vector3.right * Random.Range(-1f, 1f) + Vector3.up * Random.Range(-1f, 1f);
        G = BattlePullingManager.InstantiatePulling(portalEffect);
        G.transform.position = collision.transform.position;
        }
    }
}//언젠간 바꿔야 할듯..
