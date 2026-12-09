using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;
using TMPro;
using UnityEngine.Events;
public class StageRewardUI : MonoBehaviour, Iinit
{

    public StageRewardSystem stageRewardSystem;
    [SerializeField] private StageRewardArtifact stageRewardArtifact;
    [SerializeField] private StageRewardTrait stageRewardTrait;
    [SerializeField] private StageRewardBlessing stageRewardBlessing;

    private StageEvent stageEvent;
    public void AwakeInit()
    {
        stageRewardArtifact.stageRewardUI = this;
        stageRewardTrait.stageRewardUI = this;
        stageRewardBlessing.stageRewardUI = this;
        stageRewardSystem.OnStartWaveSubject.Subscribe(_ =>
        {
            Init(_);
        });
        stageRewardSystem.onEndActSubject.Subscribe(_ =>
        {
        });
    }
    public void OnClickCloseButton()
    {
        stageRewardSystem.onEndActSubject.OnNext(0);
    }
    public void Init(StageEvent stageEvent)
    {
        this.stageEvent = stageEvent;
        if(stageEvent is  RewardLowArtifactObj )
        {
            (this.stageEvent as StageRewardEvent).stageReward  = stageRewardArtifact;
        }
        else if (stageEvent is RewardTraitObj)
        {
            (this.stageEvent as StageRewardEvent).stageReward = stageRewardTrait;
        }
        else if (stageEvent is RewardBlessingObj)
        {
            (this.stageEvent as StageRewardEvent).stageReward = stageRewardBlessing;
        }
        else if (stageEvent is RewardHighArtifactObj)
        {
            (this.stageEvent as StageRewardEvent).stageReward = stageRewardArtifact;
        }
        else if (stageEvent is RewardBlessingHighObj)
        {
            (this.stageEvent as StageRewardEvent).stageReward = stageRewardBlessing;
        }
        else if (stageEvent is RewardSuperHighArtifactObj)
        {
            (this.stageEvent as StageRewardEvent).stageReward = stageRewardArtifact;
        }
        else 
        {
            return;
        }
        
        (this.stageEvent as StageRewardEvent).Init();
    }
    public void Reload()
    {
        (this.stageEvent as StageRewardEvent).Reload();
    }
    public void ShowResult()
    {
    }
}
