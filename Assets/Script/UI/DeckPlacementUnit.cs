using System.Collections;
using System.Collections.Generic;
using UniRx;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class DeckPlacementUnit : MonoBehaviour, IDragHandler, IEndDragHandler
{
    public int ID
    {
        get { return deckIcon.Id; }
    }

    [SerializeField]
    private GameObject detailedAnchor;

    [SerializeField]
    private RectTransform boundRect;

    private NemoIcon deckIcon;

    public Subject<DeckPlacementUnit> OnSelectSubject = new Subject<DeckPlacementUnit>();
    public Subject<DeckPlacementUnit> OnDropSubject = new Subject<DeckPlacementUnit>();
    public Subject<DeckPlacementUnit> OnReleaseSubject = new Subject<DeckPlacementUnit>();

    public Subject<bool> OnDragSubject = new Subject<bool>();

    private void Awake()
    {
        deckIcon = GetComponent<NemoIcon>();
    }

    private void Start()
    {
        SetSelected(false);
    }

    public void SetID(int id)
    {
        deckIcon.SetId(id);
    }

    public void SetSelected(bool isSelected)
    {
        detailedAnchor.SetActive(isSelected);
    }

    public void OnSelectButton()
    {
        RectTransform rectTransform = GetComponent<RectTransform>();
        rectTransform.SetAsLastSibling();

        OnSelectSubject.OnNext(this);
    }

    public void OnReleaseButton()
    {
        OnReleaseSubject.OnNext(this);
    }

    public void OnDrag(PointerEventData eventData)
    {
        OnDragSubject.OnNext(true);
        RectTransform rectTransform = GetComponent<RectTransform>();

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(boundRect, eventData.position, eventData.enterEventCamera, out Vector2 localPoint))
        {
            float mySize = rectTransform.rect.width / 2;
            localPoint.x = Mathf.Clamp(localPoint.x, -boundRect.rect.width / 2f + mySize, boundRect.rect.width / 2f - mySize);
            localPoint.y = Mathf.Clamp(localPoint.y, -boundRect.rect.height / 2f + mySize, boundRect.rect.height / 2f - mySize);

            localPoint.x -= localPoint.x % 64;
            localPoint.y -= localPoint.y % 64;

            if(CheckPos(localPoint))
            rectTransform.localPosition = localPoint;
        }
    }
    public bool CheckPos(Vector2 pos)
    {
        Transform parent = transform.parent;
        for(int i = 0; i < parent.childCount; i++)
        {
            if (parent.GetChild(i) == transform)
                continue;
            if(parent.GetChild(i).name == "Button Deck Unit(Clone)" || parent.GetChild(i).name == "Button Deck Unit")
            {
            if(parent.GetChild(i).gameObject.activeSelf)
            
            if (Vector2.Distance(parent.GetChild(i).GetComponent<RectTransform>().anchoredPosition, pos) < 48)
            {
                return false;
            }
            }
        }
        return true;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        OnDragSubject.OnNext(false);
        OnDropSubject.OnNext(this);
    }
}
