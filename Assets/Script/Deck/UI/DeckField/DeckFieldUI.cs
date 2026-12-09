using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using UnityEngine.UI;
using System.Linq;
using System;

public class DeckFieldUI : MonoBehaviour
{
    [SerializeField] private NemoIcon[] nemoIcons;
    private DeckFieldIcon[] deckFieldIcons;
    
    [SerializeField] private DeckFieldReleaseButton deckFieldReleaseButton;
    [SerializeField] private RectTransform fieldRectTransform;

    [SerializeField] private DeckIcons deckIcons;
    public DeckIcons DeckIcons
    {
        get{ return deckIcons; }
    }

    [SerializeField] private bool isAutoSave = true;
    public bool IsAutoSave
    {
        get{ return isAutoSave; }
    }

    private UserDeckDB.DeckType taretDeckType = UserDeckDB.DeckType.Stage_1;
    public UserDeckDB.DeckType TaretDeckType
    {
        get{ return taretDeckType; }
    }

    public Subject<int> OnNemoIconClickSubject = new Subject<int>();
    public Subject<Unit> OnNemoIconReleaseSubject = new Subject<Unit>();

    private DeckFieldAlignment deckFieldAlignment;

    public void OnDisable()
    {
        if(isAutoSave)
        {
            OnSave();
        }
    }

    public void Init()
    {
        deckFieldIcons = new DeckFieldIcon[nemoIcons.Length];
        deckFieldAlignment = new DeckFieldAlignment(Array.ConvertAll<DeckFieldIcon, GameObject>(deckFieldIcons, input => input.gameObject), fieldRectTransform);

        UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();

        userDeckDB.OnRemoveDeckData.Subscribe(tuple => 
        {
            for(int i = 0; i < nemoIcons.Length; i++)
            {
                if(nemoIcons[i].Id == tuple.id)
                {
                    nemoIcons[i].SetId(0);
                    nemoIcons[i].gameObject.SetActive(false);
                    break;
                }
            }
        }).AddTo(this.gameObject);

        userDeckDB.OnAddDeckData.Subscribe(tuple => 
        {
            for(int i = 0; i < nemoIcons.Length; i++)
            {
                if(nemoIcons[i].Id == 0)
                {
                    SetNemo(tuple.id, i);
                    if(deckFieldAlignment.OnDropFieldIcon(deckFieldIcons[i].gameObject))
                    {
                        if(isAutoSave)
                        {
                            UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();
                            userDeckDB.SetNemoPosition(taretDeckType, nemoIcons[i].Id, ParseToSavePosition(nemoIcons[i].transform.position));
                        }
                    }
                    break;
                }
            }
        }).AddTo(this.gameObject);

        for(int i = 0; i < nemoIcons.Length; i++)
        {
            int index = i;
            nemoIcons[i].SetId(0);
            nemoIcons[i].OnClickSubject.Subscribe(id => OnClickNemoIcon(index));
            nemoIcons[i].gameObject.SetActive(false);

            deckFieldIcons[i] = nemoIcons[i].GetComponent<DeckFieldIcon>();
        }

        deckFieldIcons.Select(icon => { return icon.OnDropSubject; }).Merge().Subscribe(
            (fieldIcon) => 
            {
                deckFieldAlignment.OnDropFieldIcon(fieldIcon.gameObject);

                UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();
                int id = fieldIcon.GetComponent<NemoIcon>().Id;
                userDeckDB.SetNemoPosition(taretDeckType, id, ParseToSavePosition(fieldIcon.transform.position));
            }
        ).AddTo(this.gameObject);
    }

    public void JustRestore()
    {
        UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();
        UserDeckDB.DeckData deck = userDeckDB.GetDeckData(taretDeckType);
        int[] keys = deck.nemoPosition.Keys.ToArray();

        for(int i = 0; i < keys.Length; ++i)
        {
            if(deck.nemoPosition.ContainsKey(keys[i]))
            {
                SetNemo(keys[i], i);
                nemoIcons[i].transform.position = ParseToFieldPosition(deck.nemoPosition[keys[i]]);
            }
        }
    }


    private void SetNemo(int id, int index)
    {
        nemoIcons[index].SetId(id);
        nemoIcons[index].gameObject.SetActive(id > 0);
    }

    public Vector2 ParseToFieldPosition(Vector2 position)
    {
        Vector2 parsePosition = new Vector2();
        parsePosition.x = position.x * fieldRectTransform.sizeDelta.x;
        parsePosition.y = position.y * fieldRectTransform.sizeDelta.y;
        return parsePosition + (Vector2)fieldRectTransform.position - fieldRectTransform.sizeDelta / 2f;
    }

    public Vector2 ParseToSavePosition(Vector2 position)
    {
        Vector2 parsePosition = new Vector2();
        parsePosition.x = (position.x - fieldRectTransform.position.x + fieldRectTransform.sizeDelta.x / 2f) 
            / fieldRectTransform.sizeDelta.x;
        parsePosition.y = (position.y - fieldRectTransform.position.y + fieldRectTransform.sizeDelta.y / 2f) 
            / fieldRectTransform.sizeDelta.y;
        return parsePosition;
    }

    public void LoadDeckData(UserDeckDB.DeckType deckType)
    {
        taretDeckType = deckType;
     
        deckIcons.SetDeckType(deckType);
        UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();
        UserDeckDB.DeckData deck = userDeckDB.GetDeckData(deckType);
        
        if(deck == null)
        {
            SetAllDisable();

            return;
        }

        if(deck.nemoPosition.Count == 0)
        {
            SetAllDisable();

            return;
        }

        int[] keys = deck.nemoPosition.Keys.ToArray();

        for(int i = 0; i < keys.Length; ++i)
        {
            if(deck.nemoPosition.ContainsKey(keys[i]))
            {
                // nemoIcons[i].gameObject.SetActive(keys[i] != 0);
                SetNemo(keys[i], i);
                nemoIcons[i].transform.position = ParseToFieldPosition(deck.nemoPosition[keys[i]]);
            }
        }
    }

    private void SetAllDisable()
    {
        for(int i = 0; i < nemoIcons.Length; i++)
        {
            nemoIcons[i].gameObject.SetActive(false);
        }
    }
    
    public void OnSave()
    {
        SaveDeckData(taretDeckType);
    }

    public void SaveDeckData(UserDeckDB.DeckType deckType)
    {
        /*
        UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();
        UserDeckDB.DeckData deck = userDeckDB.GetDeckData(deckType);
        deck.nemoPosition.Clear();

        for(int i = 0; i < nemoIcons.Length; i++)
        {
            if(nemoIcons[i].gameObject.activeSelf)
            {
                deck.nemoPosition.Add(nemoIcons[i].Id, ParseToSavePosition(nemoIcons[i].transform.position));
            }
        }

        userDeckDB.SaveDeckData(deckType);*/
    }

    public void OnClickNemoIcon(int index)
    {
        deckFieldReleaseButton.SetTarget(nemoIcons[index]);
        deckFieldReleaseButton.gameObject.SetActive(true);

        OnNemoIconClickSubject.OnNext(nemoIcons[index].Id);
    }

    public void OnReleaseNemoIcon()
    {
        for(int i = 0; i < deckIcons.NemoIcons.Length; ++i)
        {
            if(deckIcons.NemoIcons[i].Id == deckFieldReleaseButton.TargetId)
            {
                UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();
                userDeckDB.RemoveNemo(taretDeckType, deckFieldReleaseButton.TargetId);
                break;
            }
        }
        
        deckFieldReleaseButton.gameObject.SetActive(false);
        OnNemoIconReleaseSubject.OnNext(Unit.Default);
    }

    // public void DeckRechecker()
    // {
    //     for(int i = 0; i < nemoIcons.Length; ++i)
    //     {
    //         if(nemoIcons[i].Id != 0)
    //         {
    //             if(deckIcons.NemoIcons[i] != nemoIcons[i])
    //             {
    //                 nemoIcons[i].SetId(deckIcons.NemoIcons[i].Id);                
    //                 if(deckFieldAlignment.OnDropFieldIcon(deckFieldIcons[i]))
    //                 {
    //                     if(isAutoSave)
    //                     {
    //                         UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();
    //                         userDeckDB.SetNemoPosition(taretDeckType, nemoIcons[i].Id, ParseToSavePosition(nemoIcons[i].transform.position));
    //                     }
    //                 }
    //             }
    //         }
    //     }
    // }
}
