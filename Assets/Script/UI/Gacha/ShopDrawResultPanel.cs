using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System;
using Unity.VisualScripting;

public class ShopDrawResultPanel : MonoBehaviour
{
    [SerializeField]
    private GameObject[] objectCapsules;

    private Coroutine coroutineCapsules = null;

    [SerializeField]
    private GameObject objectSkipButton;

    [SerializeField]
    private GameObject objectConfirmButton;

    int drawnCount = 0;
    private int[] unitIDs;

    private void Awake()
    {
        for (int i = 0; i < objectCapsules.Length; i++)
        {
            objectCapsules[i].GetComponentInChildren<ShopDrawCapsule>().OnDrawnEvent.Subscribe((_) => IncrementDrawnCount(1));
        }
    }

    public void Initialize(int[] unitIDs, ShopDrawMenu.CapsuleData[] capsuleDatas)
    {
        this.unitIDs = unitIDs;
        for (int i = 0; i < Math.Min(objectCapsules.Length, unitIDs.Length); i++)
        {
            objectCapsules[i].GetComponentInChildren<ShopDrawCapsule>().SetID(unitIDs[i], capsuleDatas[i]);
        }
    }

    private void OnEnable()
    {
        if (coroutineCapsules != null)
            StopCoroutine(coroutineCapsules);

        for (int i = 0; i < objectCapsules.Length; i++)
            objectCapsules[i].SetActive(false);
        foreach (GameObject capsule in objectCapsules)
        {
            capsule.GetComponentInChildren<ShopDrawCapsule>().ResetAnimation();
        }
        objectSkipButton.SetActive(false);
        objectConfirmButton.SetActive(false);

        coroutineCapsules = StartCoroutine(ShowCapsules());
    }

    private IEnumerator ShowCapsules()
    {
        yield return new WaitForSeconds(0.5f);

        for (int i = 0; i < unitIDs.Length; i++)
        {
            Animation animation = objectCapsules[i].GetComponent<Animation>();

            animation.Rewind();
            animation.Play();
            animation.Sample();
            animation.Stop();

            objectCapsules[i].SetActive(true);
            EventBroadcaster.Broadcast<PlaySFX>(new PlaySFX(15, Vector3.zero));
            yield return new WaitForSeconds(0.1f);
        }

        objectSkipButton.SetActive(true);
        coroutineCapsules = null;
    }

    public void SkipResult()
    {
        foreach (GameObject capsule in objectCapsules)
        {
            if(capsule.activeSelf)
            {
                capsule.GetComponentInChildren<ShopDrawCapsule>().PlayAnimation(false);
            }
        }

        IncrementDrawnCount(objectCapsules.Length);
        EventBroadcaster.Broadcast<PlaySFX>(new PlaySFX(16, Vector3.zero));
        Observable.Timer(System.TimeSpan.FromSeconds(0.2f)).Subscribe(_ => 
        {
            EventBroadcaster.Broadcast<PlaySFX>(new PlaySFX(101, Vector3.zero));    
        });
    }

    private void IncrementDrawnCount(int value)
    {
        drawnCount += value;

        if (drawnCount >= unitIDs.Length)
        {
            objectSkipButton.SetActive(false);
            Observable.Timer(TimeSpan.FromSeconds(1f)).Subscribe(_ => OnAllCapsulesDrawn()).AddTo(this);
            // OnAllCapsulesDrawn();
        }
    }

    protected void OnAllCapsulesDrawn()
    {
        objectSkipButton.SetActive(false);
        objectConfirmButton.SetActive(true);
    }
}
