using UnityEngine;
using UnityEngine.UI;
using Zenject;
using System.Collections.Generic;
using TMPro;
using BackEnd;
using UniRx;

public class QuizExpectButton : MonoBehaviour
{
    [SerializeField] private QuizSystem quizSystem;

    private void Awake()
    {
        quizSystem.OnStartQuiz.Subscribe(_ =>
        {
            gameObject.SetActive(true);
        }).AddTo(this);
    }
}