using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using TMPro;
using UniRx;

public class StageTimerBossUI : MonoBehaviour
{
    [SerializeField]
    StageTimerUI timerUI;
    [SerializeField]
    BossHP bossHP;

    static private StageTimerBossUI instance;


    
    public Subject<Unit> OnEndTimer = new Subject<Unit>();

    public bool isBoss = false;
    public bool isTimer = false;

    public void OnOffMe(bool isOn)
    {
        for(int i = 0; i < transform.childCount; i++)
        {
            transform.GetChild(i).gameObject.SetActive(isOn);
        }
    }

    public static StageTimerBossUI GetInstance()
    {
        return instance;
    }
    public void SetTimer(float timeLimit, bool isScore)
    {
        timerUI.Init(timeLimit, isScore);
        isTimer = true;
        OnOffUpdate();
    }
    public void StopTimer()
    {
        timerUI.Stop();
        isTimer = false;
        OnOffUpdate();
    }
    public void SetBoss(Namo namo)
    {
        bossHP.On(namo);
        isBoss = true;
        OnOffUpdate();
    }
    public void SetScore(string score)
    {
        timerUI.SetScore(score);
    }
    private void Awake()
    {
        instance = this;
        bossHP.stageTimerBossUI = this;
        timerUI.stageTimerBossUI = this;

        OnOffMe(false);
    }
    public void OnOffBoss(bool isOff)
    {
        isBoss = isOff;
        OnOffUpdate();
    }
    public void OnOffTimer(bool isOff)
    {
        isTimer = isOff;
        OnOffUpdate();
    }
    public void FinTimer()
    {
        OnOffTimer(false);
        OnEndTimer.OnNext(Unit.Default);
    }
    public void OnOffUpdate()
    {
        if (isBoss == false && isTimer == false)
        {
            OnOffMe(false);
        }
        else
        {
            OnOffMe(true);
        }
    }
}