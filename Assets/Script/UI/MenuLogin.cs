using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BackEnd;
using UnityEngine.SceneManagement;

public class MenuLogin : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }
    public void Login()
    {
        BackendReturnObject bro = Backend.BMember.GuestLogin("게스트 로그인으로 로그인함");
        if (bro.IsSuccess())
        {
            Debug.Log("게스트 로그인에 성공했습니다");
            SceneManager.LoadScene(1);
        }
    }
}
