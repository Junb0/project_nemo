using System;

// using GooglePlayGames;
// using GooglePlayGames.BasicApi;

using UnityEngine;

public class PlayGamesManager : MonoBehaviour
{
    public static PlayGamesManager Instance
    {
        get
        { return instance; }
    }
    private static PlayGamesManager instance = null;

    public bool Authenticated
    {
        get
        { return authenticated; }
    }
    private bool authenticated;

    private void Awake()
    {
        if (instance == null)
            instance = this;
        authenticated = false;
    }

    private void Start()
    {
        // PlayGamesClientConfiguration config = new PlayGamesClientConfiguration
        // .Builder()
        // .RequestServerAuthCode(false)
        // .RequestEmail()
        // .RequestIdToken()
        // .Build();

        // PlayGamesPlatform.InitializeInstance(config);
        // PlayGamesPlatform.DebugLogEnabled = true;
        // PlayGamesPlatform.Activate();
    }

    public void Authenticate(Action<bool> onAuthenticate)
    {
        // PlayGamesPlatform.Instance.Authenticate((status) =>
        // {
        //     if (status)
        //         Debug.Log("Google Play Games : Success (" + Social.localUser.userName + ")");
        //     else
        //         Debug.Log("Google Play Games : Fail");

        //     authenticated = status;
        //     if (onAuthenticate != null)
        //         onAuthenticate(status);
        // });
    }
}