using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class BackUnitObj : MonoBehaviour
{
    public Vector2 pos;
    public float time;

    public GameObject target;

    public GameObject effect;

    public void Init(Vector2 pos, float time, GameObject target, GameObject effect = null)
    {
        this.pos = pos;
        this.time = time;
        this.target = target;
        this.effect = effect;
    }   
    private void Update() {
        time -= Time.deltaTime;
        if(time <= 0)
        {
            if(target != null)
            {
                target.transform.position = pos;
            }
            if(effect != null)
            {
                GameObject g = BattlePullingManager.InstantiatePulling(effect);
                g.transform.position = pos;
            }
            Destroy(gameObject);
        }
    }
}
