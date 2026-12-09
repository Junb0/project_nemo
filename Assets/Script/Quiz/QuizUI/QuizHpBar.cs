using UnityEngine;
using UnityEngine.UI;
using Zenject;
using System.Collections.Generic;
using TMPro;
using BackEnd;
using UniRx;

public class QuizHpBar : MonoBehaviour
{
    public PvpHpUI MyHpUI;
    public PvpHpUI EnemyHpUI;
    [SerializeField] private QuizSummonSystem quizSummonSystem;
    [Inject] private  NamoCreateManager namoCreateManager;

    public void Awake()
    {
        
        if (NormalStageSystem.STAGE_TYPE != StageType.QUIZ)
        {
            gameObject.SetActive(false);
            return;
        }
        quizSummonSystem.OnSummonComplete.Subscribe(_ =>
        {
            Construct();
        }).AddTo(this);
    }

    public void Construct()
    {
        if (NormalStageSystem.STAGE_TYPE != StageType.QUIZ)
        {
            gameObject.SetActive(false);
            return;
        }
        List<Namo> enemyNamos = new List<Namo>();
        for (int i = 0; i < namoCreateManager.GetBlackTransform().childCount; i++)
        {
            Transform child = namoCreateManager.GetBlackTransform().GetChild(i);
            if (child.gameObject.activeSelf && child.TryGetComponent<Namo>(out Namo namo))
            {
                enemyNamos.Add(namo);
            }
        }
        Debug.Log($"Enemy Namos Count: {enemyNamos.Count}");
        EnemyHpUI.InitializeHpBars(enemyNamos, "", 0);

        List<Namo> myNamos = new List<Namo>();
        for (int i = 0; i < namoCreateManager.GetWhiteTransform().childCount; i++)
        {
            Transform child = namoCreateManager.GetWhiteTransform().GetChild(i);
            if (child.gameObject.activeSelf && child.TryGetComponent<Namo>(out Namo namo))
            {
                myNamos.Add(namo);
            }
        }
        UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();

        MyHpUI.InitializeHpBars(myNamos, "", 0);

    }
}