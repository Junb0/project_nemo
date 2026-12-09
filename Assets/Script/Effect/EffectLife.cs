using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EffectLife : MonoBehaviour
{
    //시간이 지나면 게임 오브젝트를 비활성화
    public float lifeTime = 1.0f;
    void OnEnable()
    {
        Invoke("Destroy", lifeTime);
    }
    void Destroy()
    {
        gameObject.SetActive(false);
    }
    
}
