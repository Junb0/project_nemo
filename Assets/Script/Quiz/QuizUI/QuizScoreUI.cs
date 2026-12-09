using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using Zenject;
using BackEnd;
using System;
using TMPro;

public class QuizScoreUI : MonoBehaviour
{
    [SerializeField] private QuizSystem quizSystem;
    [SerializeField] private TMP_Text scoreText;
    public void Awake()
    {
        quizSystem.OnQuizScoreChange.Subscribe(score =>
        {
            scoreText.text = score.ToString();
        });
    }
}