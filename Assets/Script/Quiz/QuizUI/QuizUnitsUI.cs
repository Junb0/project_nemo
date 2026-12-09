using UnityEngine;
using UnityEngine.UI;
using Zenject;
using System.Collections.Generic;
using TMPro;
using BackEnd;
using UniRx;


public struct QuizUnitData
{
    public Namo namo;
    public int id;
    public float hp;
    public float attack;
}
public class QuizUnitsUI : MonoBehaviour
{
    [SerializeField]QuizUnitStatUI[] unitStatUIs;
    [SerializeField] private QuizSummonSystem quizSummonSystem;

    public bool IsWhite = true;
    public void Awake()
    {
        if (IsWhite)
        {
            quizSummonSystem.OnQuizUnitsSummonedWhite.Subscribe(quizUnitDatas =>
            {
                Init(quizUnitDatas);
            }).AddTo(this);
            return;
        }
        else 
        {
            quizSummonSystem.OnQuizUnitsSummonedBlack.Subscribe(quizUnitDatas =>
            {
                Init(quizUnitDatas);
            }).AddTo(this);
            return;
        }
    }

    public void Init( QuizUnitData[] quizUnitDatas)
    {
        for (int i = 0; i < unitStatUIs.Length; i++)
        {
            if (i < quizUnitDatas.Length)
            {
                unitStatUIs[i].SetStat(quizUnitDatas[i].id, quizUnitDatas[i].hp, quizUnitDatas[i].attack);
                unitStatUIs[i].gameObject.SetActive(true);
            }
            else
            {
                unitStatUIs[i].gameObject.SetActive(false);
            }
        }
    }
}