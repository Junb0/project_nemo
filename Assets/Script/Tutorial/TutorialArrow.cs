using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class TutorialArrow : MonoBehaviour
{
    public void ShowArrow(Vector3 position, Canvas canvas, bool isLocal)
    {
        Debug.Log("ShowArrow: " + position);
        transform.DOKill();
        
        if(isLocal)
        {
            transform.localPosition = position;
            transform.DOLocalMoveX(transform.localPosition.x - 60f, 0.5f).SetLoops(-1, LoopType.Yoyo);
        }
        else
        {
            transform.position = position;
            transform.DOMoveX(transform.position.x - 60f, 0.5f).SetLoops(-1, LoopType.Yoyo);
        }
    }
}
