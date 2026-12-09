using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using TMPro;
using UniRx;

public class DailyTimer : MonoBehaviour
{
    [SerializeField]
    DailySystem dailySystem;
    [SerializeField]
    GuildRade guildSystem;
    [SerializeField]
    DealGraph dealGraph;
    private bool isLose = false;

    System.IDisposable disposable;
    void Start()
    {
        if (NormalStageSystem.STAGE_TYPE != StageType.DUNGEON && NormalStageSystem.STAGE_TYPE != StageType.GUILDRAID)
        {
            gameObject.SetActive(false);
            return;
        }
        if (NormalStageSystem.STAGE_KEY == "GuildRaid")
        {
            if(guildSystem.bossNamo != null)
            StageTimerBossUI.GetInstance().SetBoss(guildSystem.bossNamo);
            StageTimerBossUI.GetInstance().SetTimer(20, true);
        }
        else
        {
            if(dailySystem.bossNamo != null)
            StageTimerBossUI.GetInstance().SetBoss(dailySystem.bossNamo);
            StageTimerBossUI.GetInstance().SetTimer(60, false);

        }
        
        disposable = StageTimerBossUI.GetInstance().OnEndTimer.Take(1).Subscribe(_ =>
        {
            if (NormalStageSystem.STAGE_KEY == "GuildRaid")
                guildSystem.Lose();
            else
                dailySystem.Lose();
        });
    }
    void Update()
    {
        StageTimerBossUI.GetInstance().SetScore(GetScore(dealGraph.GetAllDamage(), 1000).ToString());
    }
    public int RealScore()
    {
        return GetScore(dealGraph.GetAllDamage(),1000);
    }
    public int GetScore(float score, int line)
    {
        if(score > line)
        {
            return 1000+GetScore(score-line, line*5);
        }
        else
        {
            return (int)(score/line*1000);
        }
    }
}
