using System;
using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;

public class SFXManager : MonoBehaviour, IDisposable, ISoundManager
{
    private Dictionary<int, SFXObject> _sfxDictionary;
    private CompositeDisposable _eventListener = new CompositeDisposable();
    private AudioSourceInstance _audioSourceInstancePrefab;

    private OptionDatabase _optionDatabase;

    private bool _isMute = false;

    public void Initialize()
    {
        _optionDatabase = DatabaseCenter.Get<OptionDatabase>();
        _sfxDictionary = new Dictionary<int, SFXObject>();
        _audioSourceInstancePrefab = AddressableLoader.Load<GameObject>("SFXObjects/AudioSource").GetComponent<AudioSourceInstance>();
        
        var sfxObjects = AddressableLoader.LoadAllNoneMono<SFXObject>("SFXObjects");

        foreach (var sfxObject in sfxObjects)
        {
            _sfxDictionary[sfxObject.id] = sfxObject;
        }
        ObjectPool.CreatePool(_audioSourceInstancePrefab, 40);

        _eventListener.Add(EventBroadcaster.GetSubject<PlaySFX>()
            .Where(_ => _optionDatabase.IsOnSFX)
            .Subscribe(playEffect =>
            {
                if (ObjectPool.CountPooled(_audioSourceInstancePrefab) <= 0) return;
                if (_sfxDictionary.ContainsKey(playEffect.sfxId) == false) return;
                var instance = ObjectPool.Spawn(_audioSourceInstancePrefab);
                instance.transform.SetParent(playEffect.parent);
                instance.transform.position = playEffect.position;
                instance.Play(_sfxDictionary[playEffect.sfxId], _optionDatabase.GetSFXVolume());
            }));
        _eventListener.Add(_optionDatabase.OnChangeToggleOptionStage
            .Where(type => type == OptionDatabase.OptionToggleType.SFX)
            .Subscribe(_ =>
            {
                SetMuteState(!_optionDatabase.IsOnSFX);
            }));
    }

    public void SetMuteState(bool isMute)
    {
        _isMute = isMute;
    }

    public void Dispose()
    {
        _eventListener?.Dispose();
    }
    public SoundType GetSoundType()
    {
        return SoundType.SFX;
    }
}
