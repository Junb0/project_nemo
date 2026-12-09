using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Threading.Tasks;

public class BackEndCoherencyChecker
{
    // private bool CheckTime()
    // {

    // }

    public void CheckConnectInternet(System.Action<bool> callback)
    {
        WWW sender = new WWW("http://google.com");
        Task.Run(() =>
        {
            while (!sender.isDone) ;

            if(string.IsNullOrEmpty(sender.error))
            {
                callback(true);
            }
            else
            {
                callback(false);
            }
        });
    }

    public bool CheckServerState()
    { return default; }

    
    public bool CheckVersion()
    { return default; }
}
