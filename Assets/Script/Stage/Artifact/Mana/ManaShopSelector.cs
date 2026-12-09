using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;

public class ManaShopSelector : MonoBehaviour
{
    public Subject<int> OnSelectElementSubject = new Subject<int>();

    [SerializeField] private Canvas selectCanvas;

    private ManaShopInfoDatabase.ManaShopElemnt[] selectPool;
    [SerializeField] private ManaShopSelectButton[] manaShopSelectButton;

    private ManaShopSystem manaShopSystem;

    public void Start()
    {
        for(int i = 0; i < manaShopSelectButton.Length; ++i)
        {
            int index = i;
            manaShopSelectButton[i].OnClickSubject.Subscribe((_) =>
            {
                OnSelectIndex(index);
            });
        }
    }

    public void StartSelect(ManaShopSystem manaShopSystem)
    {
        this.manaShopSystem = manaShopSystem;
        selectCanvas.enabled = true;
        ArtifactInfoDatabase artifactInfoDatabase = DatabaseCenter.Get<ArtifactInfoDatabase>();
        SetRandomSelectPool();
    }

    public void SetRandomSelectPool()
    {
        ManaShopInfoDatabase manaShopInfoDatabase = DatabaseCenter.Get<ManaShopInfoDatabase>();
        selectPool = manaShopInfoDatabase.GetRandomElement(manaShopSelectButton.Length);

        for(int i = 0; i < selectPool.Length; ++i)
        {
            manaShopSelectButton[i].Init(selectPool[i], i);
        }
    }

    public void OnSelectIndex(int index)
    {
        if(selectPool[index].manaCost > manaShopSystem.GetMana().Value)
        {
            return;
        }

        manaShopSystem.AddMana(-selectPool[index].manaCost);
        manaShopSelectButton[index].SetSoldOut(true);
        SelectElement(selectPool[index].id);
    }

    public void SelectElement(int elementId)
    {
        OnSelectElementSubject.OnNext(elementId);
    }

    public void Close()
    {
        selectCanvas.enabled = false;
        manaShopSystem.Close();
    }
}
