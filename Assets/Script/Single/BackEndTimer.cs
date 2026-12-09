using System.Collections;
using System.Collections.Generic;
using BackEnd;
using UnityEngine;
using UniRx;

public class BackEndTimer : MonoBehaviour
{
    private bool isRunning = false;
    private float time = 0;

    public static Subject<Unit> SecondTick = new Subject<Unit>();

    public void StartRunning()
    {
        isRunning = true;
    }

    public void Update()
    {
        if(!isRunning)
        {
            return;
        }

        time += Time.deltaTime;

        if(time >= 0.1f)
        {
            SecondTick.OnNext(Unit.Default);
            time = 0;
            // Do something
        }
    }
}
