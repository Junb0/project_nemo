using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;

public class DeckFieldReleaseButton : MonoBehaviour
{
    private NemoIcon targetNemoIcon;
    public int TargetId
    {
        get{ return targetNemoIcon.Id; }
    }

    private bool isNotClose = false;

    public void SetTarget(NemoIcon nemoIcon)
    {
        targetNemoIcon = nemoIcon;
        isNotClose = true;

        Observable.Timer(System.TimeSpan.FromSeconds(0.2f)).Subscribe(_ => isNotClose = false).AddTo(this.gameObject);
    }

    public void Update()
    {
        if(targetNemoIcon == null)
        {
            return;
        }

        transform.position = targetNemoIcon.transform.position + Vector3.up * 100;

        if(Input.GetMouseButtonUp(0) && !isNotClose)
        {
            gameObject.SetActive(false);
        }
    }
}
