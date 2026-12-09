using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;

public class SeasonPassElementAligner : MonoBehaviour
{
    [SerializeField] private SeasonPassUI seasonPassUI;
    [SerializeField] private RectTransform scrollContent;
    [SerializeField] private RectTransform sliderParent;
    [SerializeField] private HorizontalLayoutGroup freeRewardLayoutGroup;
    [SerializeField] private HorizontalLayoutGroup payRewardLayoutGroup;
    [SerializeField] private SeasonPassPtPointer[] seasonPassPtPointers;
    [SerializeField] private float xDistance = 100f;
    [SerializeField] private float rewardGridWith = 230f;
    
    public void Awake()
    {
        seasonPassUI.OnChangePass.Subscribe((_) => { SetAlign(); });
    }
    
    public void SetAlign()
    {
        float ptDistance = rewardGridWith + xDistance;

        // freeRewardLayoutGroup.spacing = xDistance;
        // payRewardLayoutGroup.spacing = xDistance;

        // freeRewardLayoutGroup.padding.left = (int)rewardGridWith;
        // payRewardLayoutGroup.padding.left = (int)rewardGridWith;
        
        SeasonPassInfoDatabase.SeasonPassElemental[] seasonPassElementals = seasonPassUI.SeasonPassElementals;
        
        scrollContent.sizeDelta = new Vector2(ptDistance * (seasonPassElementals.Length + 1), scrollContent.sizeDelta.y);
        sliderParent.sizeDelta = new Vector2(ptDistance * seasonPassElementals.Length, sliderParent.sizeDelta.y);
        
        for(int i = 0; i < seasonPassElementals.Length; ++i)
        {
            SeasonPassRewardIcon seasonPassRewardIcon = seasonPassUI.RewardIcons[i];
            SeasonPassInfoDatabase.SeasonPassElemental seasonPassElemental = seasonPassElementals[i];
            seasonPassPtPointers[i].RectTransform.anchoredPosition = new Vector3((i + 1) * ptDistance, 0f, 0f);
        
            seasonPassPtPointers[i].SetPt(seasonPassElemental.point);
            seasonPassPtPointers[i].gameObject.SetActive(true);
        }
    }
}
