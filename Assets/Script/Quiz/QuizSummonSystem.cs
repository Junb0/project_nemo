using UnityEngine;
using UniRx;
using Zenject;
using System.Collections;
using System.Collections.Generic;

public class QuizSummonSystem : MonoBehaviour
{
    [SerializeField] private NamoDeckCreate namoDeckCreate;
    [Inject] public StageEnemySpawner stageEnemySpawner;
    [Inject] public StageTimeManager stageTimeManager;
    [SerializeField] private QuizSystem quizSystem;

    public Subject<QuizUnitData[]> OnQuizUnitsSummonedWhite = new Subject<QuizUnitData[]>();
    public Subject<QuizUnitData[]> OnQuizUnitsSummonedBlack = new Subject<QuizUnitData[]>();
    public Subject<Unit> OnSummonComplete = new Subject<Unit>();


    public int startCost = 0;

    public void Awake()
    {
        startCost = 20;
        quizSystem.OnStartQuiz.Subscribe(_ =>
        {
            Reset();
            SummonNemo(Team.White, startCost);
            SummonNemo(Team.Black, startCost);
            startCost += 5;
            OnSummonComplete.OnNext(Unit.Default);
            stageTimeManager.Stop(TimeStopReason.Quiz);
            //StartCoroutine(StartQuizDelay());
            
        }).AddTo(this);
    }



    private void Reset()
    {
        namoDeckCreate.ClearNamo();
        var list = AttObject.Instances;
        for (int i = list.Count - 1; i >= 0; i--)
        {
            list[i].gameObject.SetActive(false);
        }
    }
    private void SummonNemo(Team team, int cost)
    {
        bool isWhite = team == Team.White ? true : false;
        NemoInfoDatabase nemoInfoDatabase = DatabaseCenter.Get<NemoInfoDatabase>();

        NemoInfoDatabase.NemoInfoData[] nemoInfoDatas = nemoInfoDatabase.GetNemoInfoDatas();

        int count = Random.Range(3, 7);
        SortedSet<int> positions = new SortedSet<int>();
        
        QuizUnitData[] quizUnitDatas = new QuizUnitData[count];

        for(int i=0;i<count;i++)
        {
            int randomIndex = Random.Range(0, nemoInfoDatas.Length);
            int id = nemoInfoDatas[randomIndex].id;
            quizUnitDatas[i] = new QuizUnitData()
            {
                namo = null,
                id = id,
                hp = 1,
                attack = 1
            };
        }

        for(int i=0;i<cost;i++)
        {
            if (Random.Range(0,2) == 0)
            {
                quizUnitDatas[Random.Range(0, count)].hp += 0.1f;
            }
            else
            {
                quizUnitDatas[Random.Range(0, count)].attack += 0.1f;
            }
        }
        
        
        for (int i = 0; i < count; i++)
        {   
            int pos = Random.Range(0, 50);
            for(int j=0;j<50;j++) 
            {
                if (!positions.Contains(pos))
                {
                    positions.Add(pos);
                    break;
                }
                pos = Random.Range(0, 50);
            }
            int id = quizUnitDatas[i].id;
            NemoInfoDatabase.NemoStatData statData = nemoInfoDatabase.GetNemoDefaultStat(id);
            statData.hp = 500 * statData.hpFactor * quizUnitDatas[i].hp;
            statData.damage = 40 * statData.attFactor * quizUnitDatas[i].attack;
            quizUnitDatas[i].namo = namoDeckCreate.Spawn(id, GetPos(pos,isWhite),statData,NemoStageStatGetter.GetNull(), true,true,true, team);
        }

        if(isWhite)
        {
            OnQuizUnitsSummonedWhite.OnNext(quizUnitDatas);
        }
        else
        {
            OnQuizUnitsSummonedBlack.OnNext(quizUnitDatas);
        }
    }
    public static Vector3 GetPos(int n, bool isWhite)
    {
        n-=1;
        float pos = isWhite ? -0.5f : 3;
        return new Vector2((n%10)*0.3f -1.5f, -(n/10)*0.3f+pos);
    }
}