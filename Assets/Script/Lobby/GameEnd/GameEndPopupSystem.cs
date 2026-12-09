using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using Zenject;

public class GameEndPopupSystem : ITickable
{
    private PopupAgent popupAgent;

    public GameEndPopupSystem(PopupAgent popupAgent)
    {
        this.popupAgent = popupAgent;
    }

    public void Tick()
    {
        if (popupAgent.Management.IsNothingPopup())
        {
            if(Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Backspace))
            {
                Debug.Log("GameEndPopupSystem Tick");
                Observable
                    .NextFrame()
                    .Take(1)
                    .Subscribe(_ => ShowGameEndPopup());
            }
        }
    }

    private void ShowGameEndPopup()
    {
        if (popupAgent.Management.IsNothingPopup())
        {
            Debug.Log("GameEndPopupSystem - Show Game End Popup");
            popupAgent.ShowYesOrNo("게임을 종료하시겠습니까?", () =>
            {
                Application.Quit();
            }, null);
        }
        else
        {
            Debug.Log("GameEndPopupSystem - Popup already exists");
        }
    }
}
