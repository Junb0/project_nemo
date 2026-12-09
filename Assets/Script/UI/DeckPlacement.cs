using System;
using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;

public class DeckPlacement : MonoBehaviour
{
    [SerializeField]
    private GameObject deckPlacementUnitPrefab;

    [SerializeField]
    private RectTransform fieldRectTransform;

    [SerializeField]
    private bool isAutoSave = true;

    private List<GameObject> unitPool = new List<GameObject>();
    private List<DeckPlacementUnit> unitPoolScript = new List<DeckPlacementUnit>();

    private DeckFieldAlignment deckFieldAlignment;

    private UserDeckDB.DeckType targetDeckType = UserDeckDB.DeckType.Stage_1;

    public Subject<int> OnNemoRelaseSubject = new Subject<int>();

    public GameObject guideLine;

    private void Start()
    {
        Initialize();
    }

    private void OnDisable()
    {
        if (isAutoSave)
        {
            SaveDeckData(targetDeckType);
        }
    }

    public void Initialize()
    {
        UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();
        userDeckDB.OnDeckDataChange.Subscribe(tuple => UpdateDeckPlacement()).AddTo(this.gameObject);
        deckFieldAlignment = new DeckFieldAlignment(unitPool, fieldRectTransform);
    }

    public void SetDeckType(UserDeckDB.DeckType deckType)
    {
        if (deckType != targetDeckType && isAutoSave)
        {
            SaveDeckData(targetDeckType);
        }
        targetDeckType = deckType;
        UpdateDeckPlacement();
        SelectUnit(null);
    }

    public void UpdateDeckPlacement()
    {
        UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();
        UserDeckDB.DeckData deckData = userDeckDB.GetDeckData(targetDeckType);


        var deckUnits = deckData.nemoPosition;
        if(deckUnits == null)
        {
            return;   
        }
        
        for (int i = 0; i < unitPool.Count; i++)
        {
            unitPool[i].SetActive(false);
        }

        int index = 0;
        foreach (var deckUnit in deckUnits)
        {
            DeckPlacementUnit instance = null;
            if (index < unitPool.Count)
            {
                instance = unitPoolScript[index];
            }
            else
            {
                instance = Instantiate(deckPlacementUnitPrefab, fieldRectTransform).GetComponent<DeckPlacementUnit>();
                instance.OnSelectSubject.Subscribe(SelectUnit).AddTo(this.gameObject);
                instance.OnDropSubject.Subscribe(MoveUnit).AddTo(this.gameObject);
                instance.OnReleaseSubject.Subscribe(ReleaseUnit).AddTo(this.gameObject);

                instance.OnDragSubject.Subscribe(ShowGuideLine).AddTo(this.gameObject);

                unitPool.Add(instance.gameObject);
                unitPoolScript.Add(instance);
            }
            instance.gameObject.SetActive(true);
            instance.SetID(deckUnit.Key);
            instance.GetComponent<RectTransform>().anchoredPosition = ParseToFieldPosition(deckUnit.Value);
            index++;
        }
    }

    public void SelectUnit(DeckPlacementUnit target)
    {
        for (int i = 0; i < unitPoolScript.Count; i++)
        {
            unitPoolScript[i].SetSelected(unitPoolScript[i] == target);
        }
    }

    public void MoveUnit(DeckPlacementUnit target)
    {
        // deckFieldAlignment.OnDropFieldIcon(target.gameObject);

        int id = target.ID;
        UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();
        userDeckDB.SetNemoPosition(targetDeckType, id, ParseToSavePosition(target.GetComponent<RectTransform>().anchoredPosition));
    }

    public void ReleaseUnit(DeckPlacementUnit target)
    {
        OnNemoRelaseSubject.OnNext(target.ID);
        SelectUnit(null);
    }

    public void ReleaseUnit(NemoIcon target)
    {
        OnNemoRelaseSubject.OnNext(target.Id);
        SelectUnit(null);
    }

    public void ShowGuideLine(bool a)
    {
        guideLine.SetActive(a);
    }
    public Vector2 ParseToFieldPosition(Vector2 position)
    {

        Vector2 parsePosition = new Vector2();
        parsePosition.x = position.x * fieldRectTransform.sizeDelta.x / 100f;
        parsePosition.y = position.y * fieldRectTransform.sizeDelta.y / 100f;

        Vector2 pos = parsePosition + (Vector2)fieldRectTransform.position - fieldRectTransform.sizeDelta / 2f;
        return pos;
    }

    public Vector2 ParseToSavePosition(Vector2 position)
    {
        Debug.Log("position : " + position);

        Vector2 parsePosition = new Vector2();
        parsePosition.x = (position.x - fieldRectTransform.position.x + fieldRectTransform.sizeDelta.x / 2f)
            / fieldRectTransform.sizeDelta.x;
        parsePosition.y = (position.y - fieldRectTransform.position.y + fieldRectTransform.sizeDelta.y / 2f)
            / fieldRectTransform.sizeDelta.y;

        Debug.Log("parsePosition : " + parsePosition);
        
        return parsePosition;
    }

    public void SaveDeckData(UserDeckDB.DeckType deckType)
    {
        UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();
        userDeckDB.SaveDeckData(deckType);
    }
}
