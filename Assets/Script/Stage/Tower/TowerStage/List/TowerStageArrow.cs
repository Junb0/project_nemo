using System.Collections;
using System.Collections.Generic;
using UnityEngine;


//화살 존나 많이 소환
public class TowerStageArrow : TowerStage
{
    TowerStageData data;
    public override void Init(TowerStageData data)
    {
        this.data = data;
        StageBinder.normalStageSystem.StartCoroutine(SpawnArrow());
    }
    IEnumerator SpawnArrow()
    {
        for (int i = 0; i < 60; i++)
        {
            yield return new WaitForSeconds(0.05f);
            float damage = data.bossNamo.statData.damage * 3f;
            CreateArrow(damage, "Trait/Temp/KingdomArrow");
        }
    }

    public AttThrowObject CreateArrow(float damage, string name)
    {
        GameObject G = BattlePullingManager.InstantiatePulling(AddressableLoader.Load<GameObject>(name));
        G.transform.position = Vector2.down * 4;
        AttThrowObject att = G.GetComponent<AttThrowObject>();

        Sprite sprite = att.GetComponent<SpriteRenderer>().sprite;


        Transform t = StageBinder.namoDeckCreate.transform;
        t = t.Find("DamageEffect").Find("NemoList").Find("Black");

        EventBroadcaster.Broadcast(new PlaySFX(502, t.position));

        //t안의 자식중 랜덤한 객체를 쳐다보도록 구현하시오(활성화 되있는 오브젝트 안에서만)

        Vector2 pos = Vector2.zero;
        if (data.bossNamo.GetTargetPos() != null) pos = data.bossNamo.GetTargetPos();

        att.SetDefault(null, 1, Team.Black, Vector2.up * 4 + Random.Range(-0.5f, 0.5f) * Vector2.down + Random.Range(-0.5f, 0.5f) * Vector2.right, 100, 6, life: 6);
        att.SetNetureDamage(damage);
        att.SetSprite(sprite);
        att.SetSoundEffect(503);
        att.meetDestroy = true;
        att.transform.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(pos.y - att.transform.position.y, pos.x - att.transform.position.x) * Mathf.Rad2Deg);
        att.transform.Rotate(0, 0, -90);
        att.SetStartTrail(Color.red);
        att.SetEndTrail(Color.red);
        return att;
    }
}