using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;
using System;
public class StageEventStartUI : MonoBehaviour
{
    private Animator animator;
    public void Init(Action action)
    {
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }
        gameObject.SetActive(true);
        animator.Play("SpotAnimation", 0, 0);
        StartCoroutine(Play(action));
        EventBroadcaster.Broadcast<PlaySFX>(new PlaySFX(102, Vector3.zero));
    }
    IEnumerator Play(Action action)
    {
        yield return new WaitForSeconds(1.0f);
        action?.Invoke();
    }
}