using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BackEnd;
using System;
using LitJson;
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
    {
        BackendReturnObject obj = Backend.Utils.GetServerStatus();

        if (!obj.IsSuccess())
        {
            return false;
        }

        int serverState = int.Parse(obj.GetReturnValuetoJSON()["serverStatus"].ToString());
        if (serverState == 0)
        {
            return true;
        }

        return false;
    }

    
    public bool CheckVersion()
    {
        Version client = new Version(Application.version);
        Debug.Log("Current version: " + client);

        #if !UNITY_EDITOR
        BackendReturnObject obj = Backend.Utils.GetLatestVersion();

        if (!obj.IsSuccess())
        {
            
            return false;
        }

        Version server = new Version(obj.GetReturnValuetoJSON()["version"].ToString());

        if (client == null)
        {
            return false;
        }

        if (server.CompareTo(client) > 0)
        {
            int updateType = int.Parse(obj.GetReturnValuetoJSON()["type"].ToString());
            if(updateType == 1)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        #endif

        return true;
    }
}
