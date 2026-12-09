using UnityEngine;
using UnityEngine.UI;
using Zenject;
using System.Collections.Generic;
using TMPro;
using BackEnd;
using UniRx;
using BackEnd.Quobject.SocketIoClientDotNet.Client;

public class QuizNemoStatBubbleSystem : MonoBehaviour
{
    private Dictionary<Team, List<QuizNemoStatBubble>> quizNemoStatBubbles;
    [SerializeField] private Transform bubbleParent;
    [SerializeField] private QuizSummonSystem quizSummonSystem;
    [SerializeField] private QuizSystem quizSystem;

    [SerializeField] private Toggle bubbleToggle;

    private bool isStopped = false;

    public void Awake()
    {
        isStopped = false;
        quizNemoStatBubbles = new Dictionary<Team, List<QuizNemoStatBubble>>();
        quizNemoStatBubbles[Team.White] = new List<QuizNemoStatBubble>();
        quizNemoStatBubbles[Team.Black] = new List<QuizNemoStatBubble>();
        quizSummonSystem.OnQuizUnitsSummonedWhite.Subscribe(quizUnitDatas =>
        {
            isStopped = false;
            CreateBubbles(quizUnitDatas, Team.White);
        }).AddTo(this);
        quizSummonSystem.OnQuizUnitsSummonedBlack.Subscribe(quizUnitDatas =>
        {
            isStopped = false;
            CreateBubbles(quizUnitDatas, Team.Black);
        }).AddTo(this);
        quizSystem.OnDecideQuizResult.Subscribe(_ =>
        {
            OffBubble();
            isStopped = true;
        }).AddTo(this);
    }
    public void CreateBubbles(QuizUnitData[] quizUnitDatas, Team team)
    {
        for (int i = 0; i < quizUnitDatas.Length; i++)
        {
            if(quizNemoStatBubbles[team].Count <= i)
            {
                GameObject bubble = Instantiate(AddressableLoader.Load<GameObject>("Quiz/QuizNemoStatBubble"), bubbleParent);
                QuizNemoStatBubble quizNemoStatBubble = bubble.GetComponent<QuizNemoStatBubble>();
                quizNemoStatBubbles[team].Add(quizNemoStatBubble);
            }

            quizNemoStatBubbles[team][i].SetNemoStat(quizUnitDatas[i].attack, quizUnitDatas[i].hp);
            quizNemoStatBubbles[team][i].transform.position = quizUnitDatas[i].namo.transform.position + new Vector3(0, 0.5f, 0);
        }
        for(int i= quizUnitDatas.Length; i< quizNemoStatBubbles[team].Count; i++)
        {
            quizNemoStatBubbles[team][i].SetNemoStat(0, 0);
        }
        OffBubble();
        OnBubble();
    }
    public void BubbleUpdate()
    {
        if(bubbleToggle.isOn == false)
        {
            OffBubble();
        }
        else
        {
            OnBubble();
        }
    }
    public void OnBubble()
    {
        if(isStopped)return;
        if(bubbleToggle.isOn == false)return;
        foreach(var kvp in quizNemoStatBubbles)
        {
            foreach(var bubble in kvp.Value)
            {
                if(bubble.IsOn() == false)continue;  
                bubble.gameObject.SetActive(true);
            }
        }
    }
    public void OffBubble()
    {
        if(isStopped)return;
        foreach(var kvp in quizNemoStatBubbles)
        {
            foreach(var bubble in kvp.Value)
            {
                bubble.gameObject.SetActive(false);
            }
        }
    }
}