using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class GoldMove : MonoBehaviour
{
    private float moveSpeed = 0.4f;
    private int gold = 0;
    
    private TrailRenderer trailRenderer;
    private void Awake()
    {
        trailRenderer = GetComponent<TrailRenderer>();
    }
    public void OnInit()
    {
        Vector3 screenPos = RectTransformUtility.WorldToScreenPoint(null, GoldUIMove.uiPos);

        screenPos.z = 10;
        Vector3 worldTargetPos = GoldUIMove.mainCamera.ScreenToWorldPoint(screenPos); // 5f는 대략적인 골드 오브젝트 깊이


        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        transform.DOMove(transform.position + new Vector3(Random.Range(-moveSpeed, moveSpeed), Random.Range(-moveSpeed, moveSpeed), 0), 0.5f).SetEase(Ease.OutBack).OnComplete(() =>
        {
            transform.DOMove(worldTargetPos, 0.5f).SetEase(Ease.OutQuad).OnComplete(() =>
            {
                if (gold > 0)
                {
                    itemsDB.AddItem(11, gold, false);
                    StageSpecialStat.goldCount += gold;
                }
                gameObject.SetActive(false);
            });
        });
    }
    public void SetGold(int gold)
    {
        this.gold = gold;
        trailRenderer.Clear();
        OnInit();
    }
}
