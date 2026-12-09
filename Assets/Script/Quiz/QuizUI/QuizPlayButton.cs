using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using Zenject;
using BackEnd;
using System;


public class QuizPlayButton : MonoBehaviour
{
    [Inject] private SceneLoadingSystem sceneLoadingSystem;
    [Inject] private PopupAgent popupAgent;
    public void OnClick()
    {
        if(IsWarningTime())
        {
            popupAgent.ShowYesOrNo("오전 00시부터 오전 01시 사이에 종료되는 게임은 랭킹에 등재되지 않습니다.\n그래도 퀴즈를 시작하시겠습니까?", () =>
            {
                DoGameStart();
            }, null);
        }
        else
        {
            DoGameStart();
        }
    }

    public void DoGameStart()
    {
        NormalStageSystem.STAGE_TYPE = StageType.QUIZ;
        sceneLoadingSystem.StartLoad(2, 3);
    }

    public bool IsWarningTime()
    {
        DateTime now = BackEndManager.Instance.GetCurrentServerTime();
        if(now.Hour == 23 && now.Minute >= 30)
        {
            return true;
        }

        if(now.Hour == 0)
        {
            return true;
        }

        return false;
    }
}