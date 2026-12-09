using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using UniRx;
using TMPro;

public class StageResultNemoElement : MonoBehaviour
{
    [SerializeField] private NemoIcon nemoIcon;
    [SerializeField] private Image expProgressImage;
    [SerializeField] private TextMeshProUGUI levelText;
    private int nemoId = 0;
    public void SetNemo(int nemoId)
    {
        this.nemoId = nemoId;
        nemoIcon.SetId(nemoId);
    }

    public void DoLevelSimulation(int startLevel, float startExp, int addExp)
    {
        if(nemoId == 0)
        {
            return;
        }

        float expPerDeltaTime = addExp / 60f;

        NemoInfoDatabase nemoInfoDatabase = DatabaseCenter.Get<NemoInfoDatabase>();

        int addTimer = 0;        
        int reqExp = nemoInfoDatabase.GetRequireExp(startLevel);

        levelText.text = startLevel.ToString();
        
        Observable.EveryUpdate().Where(_ => addTimer < addExp).Subscribe(_ =>
        {
            addTimer += 1;
            startExp += expPerDeltaTime;
            if(startExp >= reqExp)
            {
                startExp -= reqExp;
                startLevel += 1;
                reqExp = nemoInfoDatabase.GetRequireExp(startLevel);
            }    
            levelText.text = startLevel.ToString();

            expProgressImage.fillAmount = (float)startExp / (float)reqExp;
        }).AddTo(this);
    }
}
