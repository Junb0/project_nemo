using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;

public class LobbyStageActiveObject : MonoBehaviour
{
    [SerializeField] private int activeWorld;
    [SerializeField] private int activeStage;

    public void Start()
    {
        StageDB stageDB = DatabaseCenter.Get<StageDB>();
        Check();
        stageDB.OnLastClearStageChanged.Subscribe(_ =>
        {
            Check();
        }).AddTo(this);
    }

    public void Check()
    {
        StageDB stageDB = DatabaseCenter.Get<StageDB>();
        var nowStage = stageDB.GetLastClearStageData();

        if (nowStage.world > activeWorld)
        {
            gameObject.SetActive(true);
        }
        else if (nowStage.world == activeWorld && nowStage.stage >= activeStage)
        {
            gameObject.SetActive(true);
        }
        else
        {
            gameObject.SetActive(false);
        }
    }
}
