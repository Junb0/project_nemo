using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Zenject;
using DG.Tweening;
using UniRx;

public class TreasureGachaPopup : MonoBehaviour
{
    [SerializeField] private Animator gachaAnimator;
    [SerializeField] private Button nextButton;
    [Inject] private PopupAgent popupAgent;

    [SerializeField] private TreasureListElement[] treasureListElements;
    [SerializeField] private TreasureListElement[] throwAwayTreasureListElements;

    [SerializeField] private GameObject endObject;
    

    public void StartReady(int[] resultIds)
    {
        endObject.SetActive(false);
        gachaAnimator.SetInteger("State", 0);
        nextButton.onClick.RemoveAllListeners();
        nextButton.onClick.AddListener(StartGacha);
        

        for (int i = 0; i < treasureListElements.Length; ++i)
        {
            if (i < resultIds.Length)
            {
                TreasureDB.TreasureData data = new TreasureDB.TreasureData();
                data.id = resultIds[i];
                data.level = 1;
                treasureListElements[i].gameObject.SetActive(true);
                treasureListElements[i].SetTreasureData(data);
            }
            else
            {
                treasureListElements[i].gameObject.SetActive(false);
            }
        }

        for (int i = 0; i < throwAwayTreasureListElements.Length; ++i)
        {
            if (i < resultIds.Length)
            {
                TreasureDB.TreasureData data = new TreasureDB.TreasureData();
                data.id = resultIds[i];
                data.level = 1;
                throwAwayTreasureListElements[i].gameObject.SetActive(true);
                throwAwayTreasureListElements[i].SetTreasureData(data);
            }
            else
            {
                throwAwayTreasureListElements[i].gameObject.SetActive(false);
            }
        }
    }

    public void StartGacha()
    {
        gachaAnimator.SetInteger("State", 1);
        nextButton.onClick.RemoveAllListeners();
    }

    public void StartResult()
    {
        gachaAnimator.SetInteger("State", 2);
        nextButton.onClick.RemoveAllListeners();
        nextButton.onClick.AddListener(() => popupAgent.ClosePopup() );
        nextButton.gameObject.SetActive(false);

        for(int i = 0; i < treasureListElements.Length; ++i)
        {
            treasureListElements[i].transform.localScale = Vector3.zero;
        
            float delay = i * 0.1f;
            int index = i;
            Observable.Timer(System.TimeSpan.FromSeconds(delay)).Subscribe(_ =>
            {
                treasureListElements[index].transform.DOScale(Vector3.one, 0.3f).SetEase(Ease.OutBack);
            }).AddTo(this);

            if(i == treasureListElements.Length - 1)
            {
                Observable.Timer(System.TimeSpan.FromSeconds(delay + 0.3f)).Subscribe(_ =>
                {
                    nextButton.gameObject.SetActive(true);
                    endObject.SetActive(true);
                }).AddTo(this);
            }
        }

    }
}
