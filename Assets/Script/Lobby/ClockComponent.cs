using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class ClockComponent : MonoBehaviour
{
    private float _secondTimer = 1f;
    private bool _skipFrame = false;

    void Update()
    {
        if (_skipFrame)
        {
            _skipFrame = false;
        }
        else
        {
            _secondTimer -= Time.unscaledDeltaTime;
            if (_secondTimer <= 0f && Clock.IsTicking)
            {
                _secondTimer = 1f;
                Clock.Tick();
            }
        }
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (hasFocus) _skipFrame = true;
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        if (!pauseStatus) _skipFrame = true;
    }
}