using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class SoundSetting : MonoBehaviour
{
    [SerializeField] private Slider bgmSlider;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private Toggle muteBgmToggle;
    [SerializeField] private Toggle muteSfxToggle;
    void Start()
    {
        OptionDatabase optionDatabase = DatabaseCenter.Get<OptionDatabase>();

        bgmSlider.onValueChanged.AddListener((value) =>
        {
            optionDatabase.SetBGMVolume(value);
        });
        sfxSlider.onValueChanged.AddListener((value) =>
        {
            optionDatabase.SetSFXVolume(value);
        });
        muteBgmToggle.onValueChanged.AddListener((value) =>
        {
            optionDatabase.SetToggleOption(OptionDatabase.OptionToggleType.BGM, value);
        });
        muteSfxToggle.onValueChanged.AddListener((value) =>
        {
            optionDatabase.SetToggleOption(OptionDatabase.OptionToggleType.SFX, value);
        });
        bgmSlider.value = optionDatabase.GetBGMVolume();
        sfxSlider.value = optionDatabase.GetSFXVolume();
        muteBgmToggle.isOn = optionDatabase.IsOnBGM;
        muteSfxToggle.isOn = optionDatabase.IsOnSFX;
    }

}
