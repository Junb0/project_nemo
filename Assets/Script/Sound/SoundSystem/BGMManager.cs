using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System;
using DG.Tweening;

public class BGMManager : MonoBehaviour, IDisposable, ISoundManager
{
    private Dictionary<int, SFXObject> _bgmDictionary;
    private CompositeDisposable _eventListener = new CompositeDisposable();
    private AudioSource _audioSourcePrefab;

    private AudioSource _audioSourceInstance;
    private AudioSource _audioSourceInstance2;
    private OptionDatabase _optionDatabase;
    
    public void Initialize()
    {
        Debug.Log("INIT BGM");
        _optionDatabase = DatabaseCenter.Get<OptionDatabase>();
        _bgmDictionary = new Dictionary<int, SFXObject>();
        _audioSourcePrefab = AddressableLoader.Load<GameObject>("BGM/AudioSource_BGM").GetComponent<AudioSource>();

        var bgmObjects = AddressableLoader.LoadAllNoneMono<SFXObject>("BGMObjects");
        foreach (var bgmObject in bgmObjects)
        {
            _bgmDictionary[bgmObject.id] = bgmObject;
        }
        ObjectPool.CreatePool(_audioSourcePrefab, 2);
        _audioSourceInstance = ObjectPool.Spawn(_audioSourcePrefab);

        _eventListener.Add(_optionDatabase.OnChangeToggleOptionStage
            .Where(type => type == OptionDatabase.OptionToggleType.BGM)
            .Subscribe(_ =>
            {
                SetMuteState(!_optionDatabase.IsOnBGM);
            }));

        _eventListener.Add(EventBroadcaster.GetSubject<PlayBGM>()
            // .Where(_ => _optionDatabase.IsOnBGM)
            .Subscribe(playEffect =>
            {
                if (_bgmDictionary.ContainsKey(playEffect.bgmId) == false) return;

                if (playEffect.bgmId == 3)
                {
                    _audioSourceInstance2 = ObjectPool.Spawn(_audioSourcePrefab);
                    _audioSourceInstance2.clip = _bgmDictionary[playEffect.bgmId].clip;
                    _audioSourceInstance2.Play();
                    _audioSourceInstance2.volume = 0;
                    _audioSourceInstance2.DOFade(_bgmDictionary[playEffect.bgmId].volume * _optionDatabase.GetBGMVolume(), 1);
                }
                else
                {
                    if(playEffect.bgmId == 2)
                    {
                        if(_audioSourceInstance2 != null)
                        {
                            _audioSourceInstance2.Stop();
                        }
                    }

                    _audioSourceInstance.clip = _bgmDictionary[playEffect.bgmId].clip;
                    _audioSourceInstance.Play();
                    _audioSourceInstance.volume = 0;
                    _audioSourceInstance.DOFade(_bgmDictionary[playEffect.bgmId].volume * _optionDatabase.GetBGMVolume(), 1);
                }
            }));
        _eventListener.Add(_optionDatabase.OnChangeBGMVolumeStage
            .Subscribe(volume =>
            {
                if (_audioSourceInstance != null)
                {
                    _audioSourceInstance.volume = volume;
                }
                if (_audioSourceInstance2 != null)
                {
                    _audioSourceInstance2.volume = volume;
                }
            }));
            
            _audioSourceInstance.mute = !_optionDatabase.IsOnBGM;
        }

    public void SetMuteState(bool isMute)
    {
        if (_audioSourceInstance != null)
        {
            _audioSourceInstance.mute = isMute;
        }

        if (!isMute)
        {
            _audioSourceInstance.Play();
        }
    }

    public void Dispose()
    {
        _eventListener?.Dispose();
    }

    public SoundType GetSoundType()
    {
        return SoundType.BGM;
    }
}
