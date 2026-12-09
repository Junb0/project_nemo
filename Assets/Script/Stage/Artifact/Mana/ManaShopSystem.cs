using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;

public class ManaShopSystem : MonoBehaviour
{
    private ReactiveProperty<int> mana = new ReactiveProperty<int>(0);

    public Subject<UniRx.Unit> OnSelectArtifactSubject = new Subject<Unit>();
    public Subject<Unit> OnCloseShopSubject = new Subject<Unit>();

    public Subject<Unit> OnCloseClearActSubject = new Subject<Unit>();

    public Subject<Unit> OnCloseBlessingSelectSubject = new Subject<Unit>();
    public Subject<Unit> OnCloseArtifactSelectSubject = new Subject<Unit>();


    [SerializeField] private StageScrollController stageScrollController;
    [SerializeField] private StageArtifactController stageArtifactController;
    [SerializeField] private StageTraitController stageTraitController;

    [SerializeField] private ActClear actClear;
    [SerializeField] private BlessingSelect blessingSelect;


    private string manaUp = "";
    private int usedMana = 0;

    public void UseMana(int value)
    {
        mana.Value -= value;
        usedMana += value;
    }
    public ReactiveProperty<int> GetMana()
    {
        return mana;
    }
    public int GetUseMana()
    {
        return usedMana;
    }
    public void Awake()
    {/*
        manaShopSelector.OnSelectElementSubject.Subscribe(elementId =>
        {
            if(elementId >= (int)ManaShopInfoDatabase.ShopType.Scroll)
            {
                stageScrollController.UseScroll(elementId);
            }
            else if(elementId >= (int)ManaShopInfoDatabase.ShopType.Trait)
            {
                stageTraitController.GetTrait(elementId);
            }
            else
            {
                stageArtifactController.GetArtifact(elementId);
            }
        });*/

        OnCloseClearActSubject.Subscribe(_ =>
        {
            StartBlessingSelect();   
        });
        OnCloseBlessingSelectSubject.Subscribe(_ =>
        {
            StartArtifactSelect();
        });
        OnCloseArtifactSelectSubject.Subscribe(_ =>
        {
            Close();
        });
    }

    public void AddMana(int value)
    {
        mana.Value += value;
        if(manaUp == "")
        {
            manaUp += "+ "+value.ToString();
        }
    }

    public void StartActClear()
    {
        actClear.StartActClear(manaUp);
    }
    public void StartBlessingSelect()
    {
        blessingSelect.Open();
    }
    public void StartArtifactSelect()
    {
    }

    public void StartSelect()
    {
        GetComponent<Canvas>().enabled = true;
        StartActClear();
    }

    public void Close()
    {
        GetComponent<Canvas>().enabled = false;
        OnCloseShopSubject.OnNext(Unit.Default);
        manaUp = "";
    }
}
