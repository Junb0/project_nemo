using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;
using System;
using FlowDot.Events;
public class StageEventPrograssUI : MonoBehaviour
{
    private Animator animator;
    public void Init(Action action, bool success, bool skip = false)
    {
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }
        gameObject.SetActive(true);
        float time = skip ? 0.6f : 0;
        float soundDelay = skip ? 0.8f:2;
        if(success)
        {
            animator.Play("SuccessAnimation", 0, time);
            
            Observable.Timer(TimeSpan.FromSeconds(soundDelay)).Subscribe(_ =>
            {
            EventBroadcaster.Broadcast<PlaySFX>(new PlaySFX(103, Vector3.zero));
            }).AddTo(this);
        }
        else
        {
            animator.Play("FailAnimation", 0, time);
            Observable.Timer(TimeSpan.FromSeconds(soundDelay)).Subscribe(_ =>
            {
                EventBroadcaster.Broadcast<PlaySFX>(new PlaySFX(104, Vector3.zero));
            }).AddTo(this);
        }
        StartCoroutine(Play(action, skip?0.8f:2));
    }
    IEnumerator Play(Action action, float time)
    {
        yield return new WaitForSeconds(time);
        action?.Invoke();
    }
}