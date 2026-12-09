using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackEndManagerTimeChecker : MonoBehaviour
{
    private float localTime = 0;
    private static BackEndManagerTimeChecker instance;
    public static BackEndManagerTimeChecker Instance
    {
        get
        {
            return instance;
        }
    }

    public void Start()
    {
        instance = this;
    }
    public void OnplicationPause(bool pause)
    {
        if(pause)
        {

        }
    }

    public void OnApplicationFocus(bool focus)
    {
        if (focus)
        {
            // BackEndManager.Instance.LoadTime();
        }
    }

    public void Update()
    {
        localTime += Time.unscaledDeltaTime;
    }

    public void CheckTime()
    {
        System.TimeSpan diff = BackEndManager.Instance.GetLocalTimeDiff();
        float diffMinutes = (float)diff.TotalMinutes;
        float localTimeMinutes = localTime / 60f;

        float localDiff = Mathf.Abs(diffMinutes - localTimeMinutes);

        if(localDiff > 1f)
        {
            Debug.Log("TIME>> LOCAL DIFF");
            BackEndManager.Instance.LoadTime();
            localTime = 0;
        }

        if(diff.TotalMinutes >= 5)
        {
            Debug.Log("TIME>> 5 DIFF");
            BackEndManager.Instance.LoadTime();
            localTime = 0;
        }
    }
}
