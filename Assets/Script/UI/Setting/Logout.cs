using BackEnd;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Logout : MonoBehaviour
{
    [SerializeField] private PopupAgent popupAgent;
    public void OnClick()
    {
        popupAgent.ShowYesOrNo("로그아웃 하시겠습니까? 로그아웃 후 재실행이 필요합니다.", 
            () => {
                SendQueue.Enqueue(Backend.BMember.Logout, (callback) => {
                // SceneManager.LoadScene(0);
                Application.Quit();
                });
            }, 
            () => { });
    }
}
