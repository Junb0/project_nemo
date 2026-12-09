using UnityEngine;
using UnityEngine.UI;
using Zenject;
using System.Collections.Generic;
using TMPro;
using BackEnd;
using UniRx;

public class QuizResultUI : MonoBehaviour
{
    [Inject] private SceneLoadingSystem sceneLoadingSystem;
    [SerializeField] private QuizSystem quizSystem;

    [SerializeField] GameObject resultPanel;
    [SerializeField]TMP_Text scoreText;
    [SerializeField]TMP_Text persentText;
    [SerializeField]TMP_Text postRecordText;

    [SerializeField]Button closeButton;
    [SerializeField]Button reviveButton;

    private bool gameStarted = false;
    public void Awake()
    {
        quizSystem.OnStartQuiz.Subscribe(_ =>
        {
            gameStarted = true;
        }).AddTo(this);
        quizSystem.OnQuizComeTrue.Subscribe(result =>
        {
            if(result)
            {
                gameStarted = false;
            }
            else if(gameStarted && !result)
            {
                GameEnd();
            }
        }).AddTo(this);
    }
    private void GameEnd()
    {
        resultPanel.SetActive(true);
        scoreText.text = "<size=90>"+quizSystem.QuizScore.ToString()+"</size>승!";
        persentText.text = "상위 <color=yellow>"+NemoLandQuizSystem.Instance.GetMyRankPersent()+"</color>%!";
        postRecordText.text = NemoLandQuizSystem.Instance.GetMyScore()+"승!";

        if(quizSystem.ReviveUsed)
        {
            reviveButton.interactable = false;
        }
        else
        {
            reviveButton.interactable = true;
        }
    }

    public void RiviveGame()
    {
        if(!quizSystem.ReviveUsed)
        {
            AdjustManager.Instance.ShowAds(() =>
            {
                quizSystem.ReviveQuiz();
                resultPanel.SetActive(false);
            }, "QuizRevive");
        }
    }
    public void BackToLobby()
    {
        Time.timeScale = 1;
        NemoLandQuizSystem.Instance.ClearGame(quizSystem.QuizScore);
        sceneLoadingSystem.StartLoad(3, 2);
    }
}