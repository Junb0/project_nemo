using UnityEngine;
using BackEnd;

#if !UNITY_IOS
using TheBackend.ToolKit.Question;
#endif
public class BackendQuestionButton : MonoBehaviour
{
    private string authCode = "";
    
    public void OpenQuestionView()
    {
        var bro = Backend.Question.GetQuestionAuthorize();
        string questionAuthorize = bro.GetReturnValuetoJSON()["authorize"].ToString();

        #if UNITY_ANDROID
        TheBackend.ToolKit.Question.Android.OpenQuestionView(questionAuthorize, Backend.UserInDate, (error) =>
        {
            Debug.LogError("1:1 문의창 활성화중 에러가 발생했습니다 : " + error);
        });

        #elif UNITY_IOS
            TheBackend.ToolKit.Question.iOS.OpenQuestionView(questionAuthorize, Backend.UserInDate, (error) =>
            {
                Debug.LogError("1:1 문의창 활성화중 에러가 발생했습니다 : " + error);
            });
        #endif
    }
}