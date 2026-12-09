using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UniRx;

public class GoldUIMove : MonoBehaviour
{
    private bool isMove = false;
    private float time = 0;

    public static Vector3 uiPos;
    public static Camera mainCamera;
    public void Start()
    {
        ((RectTransform)transform).anchoredPosition += new Vector2(310f, 0);
        uiPos = ((RectTransform)transform).GetChild(1).position;
        ((RectTransform)transform).anchoredPosition -= new Vector2(310f, 0);
        mainCamera = GameObject.Find("Main Camera 2").GetComponent<Camera>();
        StageBinder.stageActSystem.OnSpawnAllEnemy.Subscribe((x) =>
        {
            foreach (var enemy in x)
            {
                if (enemy == null) continue;
                enemy.OnDropGold.Subscribe((gold) =>
                {
                    if (!isMove && time <= 0)
                    {
                        ((RectTransform)transform).DOAnchorPosX(((RectTransform)transform).anchoredPosition.x + 310f, 0.5f).SetEase(Ease.OutBack);
                        time = 4;
                        isMove = true;
                    }
                    else if (isMove)
                    {
                        time = 4;
                    }
                }).AddTo(this);
            }
        }).AddTo(this);
    }
    public void Update()
    {
        if (isMove)
        {
            time -= Time.deltaTime;
            if (time <= 0)
            {
                isMove = false;
                ((RectTransform)transform).DOAnchorPosX(((RectTransform)transform).anchoredPosition.x - 310f, 0.5f).SetEase(Ease.OutBack);
                time = 0.6f;
            }
        }
        else if (time > 0)
        {
            time -= Time.deltaTime;
        }
    }
    
}
