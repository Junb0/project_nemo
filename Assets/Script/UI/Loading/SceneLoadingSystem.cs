using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UniRx;
using System;
public class SceneLoadingSystem : MonoBehaviour
{
    [SerializeField] private Canvas canvas;
    [SerializeField] private Animator animator;

    private System.IDisposable disposable;

    private bool isAnimateEnd = false;
    private bool isLoading = false;

    public void StartLoad(int nowScene, int sceneName)
    {
        if(isLoading)
        {
            return;
        }
        isLoading = true;
        StartCoroutine(LoadScene(nowScene, sceneName));
    }
    public IEnumerator LoadScene(int nowScene, int sceneName)
    {
        isAnimateEnd = false;
        disposable?.Dispose();
        canvas.enabled = true;
        animator.SetBool("IsLoading", true);

        AsyncOperation unloadOp = SceneManager.UnloadSceneAsync(nowScene);
        yield return unloadOp;
        var task = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);

        task.allowSceneActivation = false;

        Observable.Timer(System.TimeSpan.FromSeconds(1), Scheduler.MainThreadIgnoreTimeScale).Subscribe(_ =>
        {
            isAnimateEnd = true;
        }).AddTo(this);
        
        disposable = Observable.EveryUpdate().Subscribe((_) =>
        {
            if (task.progress >= 0.9f && isAnimateEnd)
            {
                animator.SetBool("IsLoading", false);
                task.allowSceneActivation = true;
                Observable.Timer(System.TimeSpan.FromSeconds(1), Scheduler.MainThreadIgnoreTimeScale).Subscribe(_ =>
                {
                    canvas.enabled = false;
                    isLoading = false;
                    GC.Collect();
                });
                disposable?.Dispose();
            }
        }).AddTo(this);

    }
}
