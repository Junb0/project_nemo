using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using TMPro;

public class StageWaveUI : MonoBehaviour
{
    [SerializeField] private StageWaveElement[] stageWaveElements;

    private NormalStageSystem stageSystem;
    private Animator animator;
    private Wave[] waves;
    [SerializeField] private TMP_Text waveText;

    bool isInit = false;
    public void Awake()
    {
        animator = GetComponent<Animator>();
        if(NormalStageSystem.STAGE_RULE.UseWaveUI == false)
        {
            gameObject.SetActive(false);
            return;
        }
    }

    public void Init(NormalStageSystem stageSystem)
    {
        this.stageSystem = stageSystem;
        if(stageSystem == null)
        {
            return;
        }
        this.waves = stageSystem.Waves;
        Reload();
        stageSystem.OnNextWaveSubject.Subscribe(waves =>
        {
            if(!isInit)isInit = true;
            else StartAnimator(waves);
            if(NormalStageSystem.STAGE_TYPE == StageType.INFINITY_STAGE)
            {
                waveText.text = $"<color=#a6f72e>Wave</color>\n{stageSystem.ActIndex+1}";
            }
            else
            waveText.text = $"<color=#a6f72e>Wave</color>\n{stageSystem.ActIndex+1}/{stageSystem.Waves.Length}";
        });
    }
    public void StartAnimator(Wave[] waves)
    {
        animator.Play("WaveNext",0,0);
    }
    public void Reload()
    {
        if(stageSystem == null)
            return;
        int index = stageSystem.ActIndex-1;
        if(index < 0)
            index = 0;
        for(int i = 0; i < stageWaveElements.Length; i++)
        {
            if(index + i >= waves.Length)
            {
                stageWaveElements[i].SetWave(null, 0);
                continue;
            }
            stageWaveElements[i].SetWave(waves[index+i], index+i + 1);
        }
    }
}
