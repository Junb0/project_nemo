using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;

public class OptionDatabase : WritableDatabase
{
    [System.Serializable]
    public class OptionData
    {
        public bool isSFXOn = true;
        public bool isBGMOn = true;

        public float sfxVolume = 1.0f;
        public float bgmVolume = 1.0f;
    }

    public enum OptionToggleType
    {
        SFX,
        BGM,
    }

    private OptionData _optionData;

    private const string SAVE_SFX_KEY = "Option/SFX";
    private const string SAVE_BGM_KEY = "Option/BGM";
    private const string SAVE_SFX_VOLUME_KEY = "Option/SFXVolume";
    private const string SAVE_BGM_VOLUME_KEY = "Option/BGMVolume";

    public readonly Subject<OptionToggleType> OnChangeToggleOptionStage = new Subject<OptionToggleType>();
    public readonly Subject<float> OnChangeSFXVolumeStage = new Subject<float>();
    public readonly Subject<float> OnChangeBGMVolumeStage = new Subject<float>();

    public bool IsOnSFX { get { return _optionData.isSFXOn; } }
    public bool IsOnBGM { get { return _optionData.isBGMOn; } }

    public bool GetToggleOption(OptionToggleType type)
    {
        switch (type)
        {
            case OptionToggleType.SFX:
                return IsOnSFX;
            case OptionToggleType.BGM:
                return IsOnBGM;
            default:
                return false;
        }
    }
    public void SetToggleOption(OptionToggleType type, bool isOn)
    {
        switch (type)
        {
            case OptionToggleType.SFX:
                SetSFX(isOn);
                break;
            case OptionToggleType.BGM:
                SetBGM(isOn);
                break;
            default:
            break;
        }
    }

    public void SetSFX(bool isOn)
    {
        _optionData.isSFXOn = isOn;
        OnChangeToggleOptionStage.OnNext(OptionToggleType.SFX);
        Save();
    }

    public void SetBGM(bool isOn)
    {
        _optionData.isBGMOn = isOn;
        OnChangeToggleOptionStage.OnNext(OptionToggleType.BGM);
        Save();
    }
    public void SetSFXVolume(float volume)
    {
        _optionData.sfxVolume = volume;
        OnChangeSFXVolumeStage.OnNext(volume);
        Save();
    }
    public void SetBGMVolume(float volume)
    {
        _optionData.bgmVolume = volume;
        OnChangeBGMVolumeStage.OnNext(volume);
        Save();
    }
    public float GetSFXVolume()
    {
        return _optionData.sfxVolume;
    }
    public float GetBGMVolume()
    {
        return _optionData.bgmVolume;
    }

    public override void Save()
    {
        PlayerPrefs.SetInt(SAVE_SFX_KEY, _optionData.isSFXOn ? 1 : 0);
        PlayerPrefs.SetInt(SAVE_BGM_KEY, _optionData.isBGMOn ? 1 : 0);
        PlayerPrefs.SetFloat(SAVE_SFX_VOLUME_KEY, _optionData.sfxVolume);
        PlayerPrefs.SetFloat(SAVE_BGM_VOLUME_KEY, _optionData.bgmVolume);
    }

    public override void Load()
    {
        _optionData = new OptionData();
        _optionData.isSFXOn = PlayerPrefs.GetInt(SAVE_SFX_KEY, 1) == 1 ? true : false;
        _optionData.isBGMOn = PlayerPrefs.GetInt(SAVE_BGM_KEY, 1) == 1 ? true : false;
        _optionData.sfxVolume = PlayerPrefs.GetFloat(SAVE_SFX_VOLUME_KEY, 1.0f);
        _optionData.bgmVolume = PlayerPrefs.GetFloat(SAVE_BGM_VOLUME_KEY, 1.0f);
    }
}
