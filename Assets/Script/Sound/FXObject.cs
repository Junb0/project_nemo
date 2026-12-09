using System;
using System.Collections.Generic;
using UniRx;
using UnityEngine;

public class FXObject : MonoBehaviour
{
    public int id;
    public int initialPoolSize = 1;
    [SFXId] public List<int> sfxIds ;
    
    [SerializeField] protected float recycleTime = 1f;
    
    public virtual void Play()
    {
        if (recycleTime >= 0)
        {
            Observable.Timer(TimeSpan.FromSeconds(recycleTime))
                .Subscribe(_ => ObjectPool.Recycle(this))
                .AddTo(this);   
        }
    }

    public void Stop()
    {
        ObjectPool.Recycle(this);
    }
}
