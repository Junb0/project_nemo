using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using TMPro;
using UniRx;

public class StageTimerUI : MonoBehaviour
{
    [SerializeField]
    Image timerImage;
    [SerializeField]
    TMP_Text scoreText;
    [SerializeField]
    TMP_Text secText;

    public StageTimerBossUI stageTimerBossUI;
    private void Awake()
    {
        gameObject.SetActive(false);
    }

    float time = 0;
    private float timeLimit = 60f;


    void Update()
    {
        time += Time.deltaTime;
        if (time >= timeLimit)
        {
            time = 0;
            stageTimerBossUI.FinTimer();
            gameObject.SetActive(false);
        }
        secText.text = ((int)(timeLimit - time)).ToString() + SteamText.T("stage.StageTimerUI.1");
        timerImage.fillAmount = (timeLimit - time) / timeLimit;


    }
    public void SetScore(string score)
    {
        if (scoreText.gameObject.activeSelf)
        {
            scoreText.text = score;
        }
    }
    public void Init(float timeLimit, bool isScore)
    {
        stageTimerBossUI.OnOffTimer(true);
        this.timeLimit = timeLimit;
        time = 0;
        
        gameObject.SetActive(true);
        secText.gameObject.SetActive(true);
        timerImage.gameObject.SetActive(true);
        if (isScore)
        {
            scoreText.gameObject.SetActive(true);
        }
        else
        {
            scoreText.gameObject.SetActive(false);
        }
    }
    public void Stop()
    {
        gameObject.SetActive(false);
        secText.gameObject.SetActive(false);
        timerImage.gameObject.SetActive(false);
        scoreText.gameObject.SetActive(false);
        stageTimerBossUI.OnOffTimer(false);
        time = 0;
        timerImage.fillAmount = 1;
    }
}
