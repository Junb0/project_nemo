using System;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using UnityEngine.AddressableAssets;

public class FXManager : IDisposable
{
    private Dictionary<int, FXObject> _prefabsDictionary;
    private IDisposable _eventListener;
    private bool _isMute = false;

    public void Init()
    {
        _prefabsDictionary = new Dictionary<int, FXObject>();
        // var vfxObjects = Resources.LoadAll<FXObject>("FXPrefabs");
        var vfxObjects = AddressableLoader.LoadAll<FXObject>("Fx");
        foreach (var vfxObject in vfxObjects)
        {
            _prefabsDictionary[vfxObject.id] = vfxObject;
            ObjectPool.CreatePool(vfxObject, vfxObject.initialPoolSize);
        }

        _eventListener = EventBroadcaster.GetSubject<PlayFX>()
            .Subscribe(playEffect =>
            {
                if (_prefabsDictionary.ContainsKey(playEffect.effectId) == false) return;
                
                var instance 
                    = ObjectPool.Spawn(_prefabsDictionary[playEffect.effectId], playEffect.parent,
                        playEffect.position, _prefabsDictionary[playEffect.effectId].transform.localRotation);
                // instance.transform.SetParent(playEffect.parent);
                // instance.transform.position = playEffect.position;
                instance.Play();

                if (playEffect.includeSFX && instance.sfxIds.Count >= 0)
                {
                    EventBroadcaster.Broadcast(new PlaySFX(instance.sfxIds, playEffect.position, playEffect.parent));
                }
            });
    }
    
    public void Dispose()
    {
        _eventListener.Dispose();
    }
}
