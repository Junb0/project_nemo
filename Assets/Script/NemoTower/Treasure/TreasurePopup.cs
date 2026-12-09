using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zenject;
using UniRx;
using UnityEngine.UI;

public class TreasurePopup : MonoBehaviour
{
    [SerializeField] private Transform content;
    [SerializeField] private TreasureListElement treasureListElementPrefab;

    [Inject] private PopupAgent popupAgent;
    [SerializeField] private ScrollRect scrollRect;
    public ScrollRect ScrollRect => scrollRect;
    [SerializeField] private TreasureInfoPopup treasureInfoPopupPrefab;

    private List<TreasureListElement> elementList = new List<TreasureListElement>();
    public List<TreasureListElement> ElementList => elementList;

    private bool isInit = false;
    
    public void Start()
    {
        Open();
        isInit = true;
    }

    public void OnEnable()
    {
        if(isInit)
        {
            Sort();
        }
    }

    public void Sort()
    {
        TreasureDB treasureDB = DatabaseCenter.Get<TreasureDB>();
        
        for(int i = 0; i < elementList.Count; ++i)
        {
            elementList[i].SetTreasureData(treasureDB.GetTreasureData(elementList[i].CurrentTreasureData.id));
            bool hasTreasure = treasureDB.HasTreasure(elementList[i].CurrentTreasureData.id);
            if(hasTreasure)
            {
                elementList[i].transform.SetAsFirstSibling();
                elementList[i].SetHasTreasure(true);
            }
            else
            {
                elementList[i].transform.SetAsLastSibling();
                elementList[i].SetHasTreasure(false);
            }
        }
    }

    public void Open()
    {
        TreasureDB treasureDB = DatabaseCenter.Get<TreasureDB>();
        TreasureInfoDatabase treasureInfoDatabase = DatabaseCenter.Get<TreasureInfoDatabase>();
        List<TreasureInfo> allTreasureInfo = treasureInfoDatabase.GetAllTreasureInfo();
        foreach (var treasureInfo in allTreasureInfo)
        {
            TreasureListElement element = ObjectPool.Spawn(treasureListElementPrefab, content);
            element.transform.localScale = Vector3.one;
            element.SetTreasureData(treasureDB.GetTreasureData(treasureInfo.id));
            elementList.Add(element);
        }

        for(int i = 0; i < elementList.Count; ++i)
        {
            bool hasTreasure = treasureDB.HasTreasure(elementList[i].CurrentTreasureData.id);
            if(hasTreasure)
            {
                elementList[i].transform.SetAsLastSibling();
                elementList[i].SetHasTreasure(true);
            }
            else
            {
                elementList[i].transform.SetAsFirstSibling();
                elementList[i].SetHasTreasure(false);
            }
        }

        elementList.Select(x => x.OnClick).Merge().Subscribe(OnClickElement).AddTo(this);
        Sort();
    }

    public void OnClickElement(TreasureDB.TreasureData treasureData)
    {
        TreasureInfoPopup popup = popupAgent.PushPopupPrefab(treasureInfoPopupPrefab.gameObject).GetComponent<TreasureInfoPopup>();
        popup.SetTreasureData(treasureData);
    }
}
