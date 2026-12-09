using System;
using System.Collections.Generic;
using UnityEngine;
// using GooglePlayGames;
using BackEnd;
using LitJson;
using UnityEngine.Events;
using UniRx;
// using AppleAuth;

public class BackEndManager
{
    public static BackEndManager Instance
    {
        get
        { return instance; }
    }
    private static BackEndManager instance = null;

    public event Action<BackendReturnObject> onHandleBackendError;

    private Dictionary<string, JsonData> recordCache;

    private bool isInit = false;
    public bool IsInit
    {
        get { return isInit; }
    }
    private float getTimeTick = 0;
    private DateTime lastServerTime = DateTime.MinValue;
    private DateTime lastLocalTime;
    public Subject<Unit> OnInit = new Subject<Unit>();

    private TheBackend.ToolKit.InvalidFilter.FilterManager filterManager = new ();
    public TheBackend.ToolKit.InvalidFilter.FilterManager FilterManager => filterManager;
    
    public BackEndManager()
    {
        if (instance == null)
            instance = this;

        if(filterManager.LoadInvalidString())
        {
            Debug.Log("FilterManager Load Invalid String Success");
        }
        else
        {
            Debug.LogError("FilterManager Load Invalid String Failed");
        }

        recordCache = new Dictionary<string, JsonData>();

        Init();

        SendQueue.StartSendQueue();
        LoadTime();
    }
    
    public void LoadTime()
    {
        lastServerTime = GetRealServerTime();

        lastLocalTime = DateTime.Now;
        Debug.Log("ReLoadTime");
    }

    public System.TimeSpan GetLocalTimeDiff()
    {
        DateTime now = DateTime.Now;
        return now - lastLocalTime;
    }

    private void OnApplicationQuit()
    {
        if (!string.IsNullOrEmpty(Backend.UserInDate))
        {
            Debug.LogFormat("Logging out BackEnd Member ({0})", Backend.UserInDate);
            Backend.BMember.Logout();
        }
    }

    public void Init()
    {
        BackendReturnObject obj = Backend.Initialize();

        string message;
        if (obj.IsSuccess())
            message = "BackEnd initialized";
        else
            message = "BackEnd is failed to be iniaitlized";

        Debug.Log(message);
        Debug.Log(Backend.Utils.GetGoogleHash());

        isInit = true;
        OnInit.OnNext(Unit.Default);
    }

    public void LoginWithID(string id, string password, Action<BackendReturnObject> callback)
    {
        // SendQueue.Enqueue(Backend.BMember.CustomLogin, id, password, callback);
    }

    public void LoginWithGuest(Action<BackendReturnObject> callback)
    {
        // SendQueue.Enqueue(Backend.BMember.GuestLogin, callback);
        BackendReturnObject guestLoginCallback = Backend.BMember.GuestLogin();
        callback.Invoke(guestLoginCallback);
    }

    // public void LoginWithGPGS(Action<BackendReturnObject> callback)
    // {
    //     string token = GetGPGSToken();
    //     // SendQueue.Enqueue(Backend.BMember.AuthorizeFederation, token, FederationType.Google, callback);
    // }

    public void LoginWithGoogle(Action<BackendReturnObject> callback)
    {
#if UNITY_IOS
        TheBackend.ToolKit.GoogleLogin.iOS.GoogleLoginCallback loginCallback = new TheBackend.ToolKit.GoogleLogin.iOS.GoogleLoginCallback(
            (bool isSuccess, string erreor, string tocken) =>
            {
                GoogleLoginCallback(isSuccess, erreor, tocken, callback);
            }
        );
        TheBackend.ToolKit.GoogleLogin.iOS.GoogleSignOutCallback signOutCallback = new TheBackend.ToolKit.GoogleLogin.iOS.GoogleSignOutCallback(
            (bool isSuccess, string errorMessage) =>
            {
                TheBackend.ToolKit.GoogleLogin.iOS.GoogleLogin(loginCallback);
            }
        );

        TheBackend.ToolKit.GoogleLogin.iOS.GoogleSignOut(signOutCallback);

#else
        // TheBackend.ToolKit.GoogleLogin.Android.GoogleSignOut(true, (bool isSuccess, string errorMessage) =>
        // {
        //     if (isSuccess)
        //     {
        //     }
        // });
                
        TheBackend.ToolKit.GoogleLogin.Android.GoogleSignOut(true, (bool isSuccess, string errorMessage) => {
            if (isSuccess)
            {
                TheBackend.ToolKit.GoogleLogin.Android.GoogleLogin(true, 
                (bool isSuccess, string errorMessage, string token) => GoogleLoginCallback(isSuccess, errorMessage, token, callback));
            }
            else
            {
                TheBackend.ToolKit.GoogleLogin.Android.GoogleLogin(true, 
                (bool isSuccess, string errorMessage, string token) => GoogleLoginCallback(isSuccess, errorMessage, token, callback));
            }
        });

#endif
    }
    //YP23U9J6ND
    public void LoginWithApple(Action<BackendReturnObject> callback, string token)
    {
        var bro = Backend.BMember.AuthorizeFederation(token, FederationType.Apple);

        callback?.Invoke(bro);
    }

    public void SetUp()
    {
        
    }
    
    private void GoogleLoginCallback(bool isSuccess, string errorMessage, string token, Action<BackendReturnObject> callback)
    {
        if (isSuccess == false)
        {
            Debug.LogError(errorMessage);
            return;
        }

        Debug.Log("구글 토큰 : " + token);
        var bro = Backend.BMember.AuthorizeFederation(token, FederationType.Google);
        callback?.Invoke(bro);
        Debug.Log("페데레이션 로그인 결과 : " + bro);
    }

    // private string GetGPGSToken()
    // {
    //     if (PlayGamesPlatform.Instance.localUser.authenticated)
    //     {
    //         string idToken = PlayGamesPlatform.Instance.GetIdToken();
    //         return idToken;
    //     }
    //     else
    //         throw new GPGSTokenLoadException();
    // }


    private bool isGetServerTime = false;
    public DateTime GetRealServerTime()
    {
        var obj = Backend.Utils.GetServerTime();
        DateTime now = DateTime.Parse(obj.GetReturnValuetoJSON()["utcTime"].ToString());
        now = now.ToUniversalTime();
        now = now.AddHours(9); // Convert to KST (Korea Standard Time)
        return now;
    }
    public DateTime GetCurrentServerTime(UnityAction<DateTime> action = null)
    {
        BackEndManagerTimeChecker.Instance.CheckTime();
        DateTime now = DateTime.Now;
        DateTime result = lastServerTime + (now - lastLocalTime);
        action?.Invoke(result);
        return result;
        if(!isGetServerTime && getTimeTick >= 0)
        {
            isGetServerTime = true;
            Backend.Utils.GetServerTime((callback) =>
            {
                string time = callback.GetReturnValuetoJSON()["utcTime"].ToString();
                DateTime parsedDate = DateTime.Parse(time, System.Globalization.CultureInfo.CreateSpecificCulture("KO-KR"));
                lastServerTime = parsedDate;
                action?.Invoke(parsedDate);
                isGetServerTime = false;
                getTimeTick = 0;
            });
        }

        if(lastServerTime == DateTime.MinValue)
        {
            var obj = Backend.Utils.GetServerTime();
            lastServerTime = DateTime.Parse(obj.GetReturnValuetoJSON()["utcTime"].ToString());
            return lastServerTime;
        }
        else
        {  
            return lastServerTime + TimeSpan.FromSeconds(getTimeTick);
        }
    }

    public string GetUserInDate()
    {
        return Backend.BMember.GetUserInfo().GetInDate();
    }

    public string GetNickName(string inDate)
    {
        BackendReturnObject obj = Backend.Social.GetUserInfoByInDate(inDate);

        if (!obj.IsSuccess())
        {
            return "ERRORNICKNAME";
        }

        try
        {
            JsonData jsonData = obj.GetReturnValuetoJSON();
            
            if(jsonData == null)
            {
                return "ERRORNICKNAME";
            }

            return obj.GetReturnValuetoJSON()["row"]["nickname"].ToString();
        }
        catch(Exception e)
        {
            return "ERRORNICKNAME";
        }
    }

    public class GPGSTokenLoadException : Exception
    {
        public GPGSTokenLoadException() : base()
        {

        }
    }
}