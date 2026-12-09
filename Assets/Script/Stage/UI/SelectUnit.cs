using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using System.Linq;

public class SelectUnit : MonoBehaviour
{
    public Subject<Unit>[] OnSelectUnitSubject = new Subject<Unit>[5];
    public PopupAgent popupAgent;
    [SerializeField] private NamoDeckCreate namoDeckCreate;

    public Subject<Unit> OnCloseSubject = new Subject<Unit>();

    [SerializeField] private Button[] unitButtons;

    public void Awake()
    {
        UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();
        UserDeckDB.DeckData deckData = userDeckDB.GetDeckData(userDeckDB.GetCurrentStageDeckType());

        
        for(int i=0;i<5;i++)
        if(namoDeckCreate.CreatedNamoList.Count > i)
        {
            unitButtons[i].gameObject.SetActive(true);
        }
        else
        {
            unitButtons[i].gameObject.SetActive(false);
        }

        int[] keys = deckData.nemoPosition.Keys.ToArray();

        OnCloseSubject.Subscribe(_ => OnClose());
        for (int i = 0; i < OnSelectUnitSubject.Length; i++)
        {
            OnSelectUnitSubject[i] = new Subject<Unit>();

            int index = i;

        }
        for(int i=0;i<unitButtons.Length;i++)
        {
            int index = i;
            unitButtons[i].onClick.AddListener(() => OnClick(index));
            unitButtons[i].transform.GetChild(0).GetComponent<NemoIcon>().SetId(keys[i]);
        }
    }
    public void Open(bool[] canSelect)
    {
        popupAgent.PushPopup(gameObject);
        for(int i=0;i<unitButtons.Length;i++)
        {
            unitButtons[i].interactable = canSelect[i];
        }
    }
    public void OnClick(int index)
    {
        OnSelectUnitSubject[index].OnNext(Unit.Default);
    }
    public void OnClose()
    {
        for (int i = 0; i < OnSelectUnitSubject.Length; i++)
        {
            OnSelectUnitSubject[i] = new Subject<Unit>();
        }
        gameObject.SetActive(false);
    }

}
