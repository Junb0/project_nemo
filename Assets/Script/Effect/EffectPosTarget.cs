using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EffectPosTarget : MonoBehaviour
{
    public Transform target;

    public float life = 2;
    private void OnEnable() {
        life = 2;
    }
    private void Update() {
        if(target != null && target.gameObject.activeSelf == true)
        {
            transform.position = target.position;
        }
        else
        {
            ParticleSystem ps;
            TryGetComponent<ParticleSystem>(out ps);
            if(ps != null)
            {
                ps.Stop();
            }
            life -= Time.deltaTime;
            if(life <= 0)
            {
                gameObject.SetActive(false);
            }
        }
    }
}
