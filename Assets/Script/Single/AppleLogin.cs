using UnityEngine;

// 스팀판: Sign in with Apple(AppleAuth)을 뺐다. 주입·씬 참조를 깨지 않으려고 실패만 돌려주는 빈 클래스로 남긴다.
public class AppleLogin : MonoBehaviour
{
    public void Login(System.Action<bool, string> callback)
    {
        callback?.Invoke(false, null);
    }

    public void LogOut()
    {
    }
}
