using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;

public class ActClear : MonoBehaviour
{
    [SerializeField] private TMP_Text mana;
    [SerializeField]private TMP_Text clear;
    [SerializeField] private TMP_Text clearDetail;

    private ManaShopSystem manaShopSystem;

    public Subject<Unit> OnOpenActSubject = new Subject<Unit>();

    public void Awake()
    {
        manaShopSystem = GetComponentInParent<ManaShopSystem>();
    }
    public void StartActClear(string mana)
    {
        int num = StageBinder.normalStageSystem.ActIndex+1;

        this.mana.text = SteamText.T("stage.ActClear.1") + mana;
        clear.text = SteamText.T("stage.ActClear.2")+num+SteamText.T("stage.ActClear.3");
        clearDetail.text = "Act "+num+" / 8";
        //모든 자식 오브젝트를 찾아서 활성화 시킨다.
        for (int i = 0; i < transform.childCount; i++)
        {
            transform.GetChild(i).gameObject.SetActive(true);
        }
        OnOpenActSubject.OnNext(Unit.Default);
    }
    public void Close()
    {
        //모든 자식 오브젝트를 찾아서 비활성화 시킨다.
        for (int i = 0; i < transform.childCount; i++)
        {
            transform.GetChild(i).gameObject.SetActive(false);
        }
        manaShopSystem.OnCloseClearActSubject.OnNext(Unit.Default);
    } 
    public void AddMana(string str)
    {
        mana.text += "<color=red> + " + str+"</color>";
    }

}
