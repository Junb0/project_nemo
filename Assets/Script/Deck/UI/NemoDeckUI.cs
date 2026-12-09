using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;

public class NemoDeckUI : MonoBehaviour
{
    [SerializeField] private NemoDeckScroll nemoDeckScroll;
    public NemoDeckScroll NemoDeckScroll
    {
        get{ return nemoDeckScroll; }
    }
    [SerializeField] private DeckFieldUI deckFieldUI;
    [SerializeField] private NemoInfoUI nemoInfoUI;
    [SerializeField] private DeckFieldPresetUI deckFieldPresetUI;

    [SerializeField] private GameObject fieldDim;

    public Subject<Unit> OnCloseSubject = new Subject<Unit>();

    private bool isInit = false;

    public void Start()
    {
        Init();
    }

    public void Init()
    {
        if(isInit)
        {
            return;
        }
        
        UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();
        nemoDeckScroll.Init();
        deckFieldUI.Init();
        nemoDeckScroll.OnNemoIconClickSubject.Subscribe(id => 
            {
                userDeckDB.AddNemo(deckFieldUI.TaretDeckType, id);
            }   
        ).AddTo(this.gameObject);

        deckFieldUI.OnNemoIconClickSubject.Subscribe(id => SetNemoInfoUI(id)).AddTo(this.gameObject);
        deckFieldUI.OnNemoIconReleaseSubject.Subscribe(_ => SetNemoInfoUI(-1)).AddTo(this.gameObject);

        // deckFieldUI.LoadDeckData(userDeckDB.GetCurrentStageDeckType());

        deckFieldPresetUI.Init();
        isInit = true;
    }

    public void OnAutoDeck()
    {
        UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();
        userDeckDB.ApplyAutoDeck(userDeckDB.GetCurrentStageDeckType());
    }

    public void SetIsSelect(bool isSelect)
    {
        fieldDim.SetActive(isSelect);
    }

    public void SetNemoInfoUI(int id)
    {
        // nemoInfoUI.SetId(id);
    }

    public void SetDeckType(UserDeckDB.DeckType deckType)
    {
        deckFieldUI.LoadDeckData(deckType);
    }

    public void OnCloseUI()
    {
        gameObject.SetActive(false);
        OnCloseSubject.OnNext(Unit.Default);
    }
}
