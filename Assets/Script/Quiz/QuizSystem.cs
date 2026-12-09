using UnityEngine;
using UniRx;
using Zenject;

public class QuizSystem : MonoBehaviour
{
    

    [SerializeField] private NamoDeckCreate namoDeckCreate;
    [Inject] public StageTimeManager stageTimeManager;

    public enum QUIZ_RESULT
    {
        WIN,
        LOSE
    }
    public Subject<bool> OnQuizComeTrue = new Subject<bool>();
    public Subject<Unit> OnStartQuiz = new Subject<Unit>();
    public Subject<Unit> OnDecideQuizResult = new Subject<Unit>();
    public Subject<int> OnQuizScoreChange = new Subject<int>();


    [HideInInspector] private QUIZ_RESULT quizExpect = QUIZ_RESULT.WIN;

    public struct QuizState
    {
        public bool reviveUsed;
        public int score;
    }

    private QuizState quizState;
    public GameObject[] OffObject;

    public void Start()
    {
        quizState = new QuizState
        {
            reviveUsed = false,
            score = 0
        };
        if (NormalStageSystem.STAGE_TYPE != StageType.QUIZ )
        {
            foreach (var obj in OffObject)
            {
                obj.SetActive(false);
            }
            gameObject.SetActive(false);
            return;
        }

        Invoke("Init", 0.1f);
    }

    private void AddScore()
    {
        quizState.score += 1;
        OnQuizScoreChange.OnNext(quizState.score);
    }
    public int QuizScore => quizState.score;
    public bool ReviveUsed => quizState.reviveUsed;
    private void Init()
    {
        stageTimeManager.Init();

        namoDeckCreate.OnAllNamoDie.Subscribe(_ =>
        {
            if(quizExpect == QUIZ_RESULT.LOSE)
            {
                OnQuizComeTrue.OnNext(true);
                AddScore();
                Invoke("StartQuiz", 1f);
                return;
            }
            else
            {
                OnQuizComeTrue.OnNext(false);
                return;
            }
        }
        ).AddTo(this);
        namoDeckCreate.OnAllBlackNamoDie.Subscribe(_ =>
        {
            if(quizExpect == QUIZ_RESULT.WIN)
            {
                OnQuizComeTrue.OnNext(true);
                AddScore();
                Invoke("StartQuiz", 1f);
                return;
            }
            else
            {
                OnQuizComeTrue.OnNext(false);
                return;
            }
        }).AddTo(this);
        OnStartQuiz.OnNext(Unit.Default);
    }
    private void StartQuiz()
    {
        OnStartQuiz.OnNext(Unit.Default);
    }
    public void ExpectWin()
    {
        quizExpect = QUIZ_RESULT.WIN;
        OnDecideQuizResult.OnNext(Unit.Default);
        stageTimeManager.Resume(TimeStopReason.Quiz);
    }
    public void ReviveQuiz()
    {
        quizState.reviveUsed = true;
        OnQuizComeTrue.OnNext(true);
        Invoke("StartQuiz", 1f);

    }
    public void ExpectLose()
    {
        quizExpect = QUIZ_RESULT.LOSE;
        OnDecideQuizResult.OnNext(Unit.Default);
        stageTimeManager.Resume(TimeStopReason.Quiz);
    }

}
