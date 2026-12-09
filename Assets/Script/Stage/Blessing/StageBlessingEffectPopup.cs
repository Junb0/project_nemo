using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;

public class StageBlessingEffectPopup : MonoBehaviour
{
    [SerializeField] private StageResultBlessing stageRewardBlessing;
    public void ShowEffect(int id)
    {
        transform.SetAsLastSibling();
        StageResultBlessing.BlessingData blessingData = new StageResultBlessing.BlessingData
        {
            id = id
        };
        stageRewardBlessing.Init(blessingData);
        
    }

    public void DesteoyMe()
    {
        Destroy(gameObject);
    }
}