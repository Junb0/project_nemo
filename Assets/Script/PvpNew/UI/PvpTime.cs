using UnityEngine;
using TMPro;
using Zenject;
public class PvpTime : MonoBehaviour
{
    [Inject] private StageTimeManager stageTimeManager;

    [Inject]
    public void Initialize()
    {
        if(NormalStageSystem.STAGE_TYPE == StageType.RANKPVP)
        {
            stageTimeManager.Stop(TimeStopReason.Pause);
        }
    }
    public void StartTime()
    {
        stageTimeManager.Resume(TimeStopReason.Pause);
    }

}