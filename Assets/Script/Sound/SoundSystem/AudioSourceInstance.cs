using System;
using UniRx;
using UnityEngine;

public class AudioSourceInstance : MonoBehaviour
{
    [SerializeField] private AudioSource _audioSource;

    public void Play(SFXObject sfxObject, float volume = 1f)
    {
        var clip = sfxObject.clip;
        _audioSource.volume = sfxObject.volume * volume;
        _audioSource.maxDistance = sfxObject.maxDistance;
        _audioSource.PlayOneShot(clip);
        
        if (clip == null)
        {
            RecycleSelf();
            return;
        }
        Observable.Timer(TimeSpan.FromSeconds(clip.length + 1f))
            .Subscribe(_ => RecycleSelf())
            .AddTo(this);
    }

    private void RecycleSelf()
    {
        ObjectPool.Recycle(this);
    }
}
