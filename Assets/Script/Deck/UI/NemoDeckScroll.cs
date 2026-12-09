using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;

public class NemoDeckScroll : MonoBehaviour
{
    [SerializeField] private Transform content;

    private List<NemoIcon> nemoIcons = new List<NemoIcon>();
    [SerializeField] private NemoIcon[] nemoIconPool;
    public NemoIcon[] NemoIconPool
    {
        get{ return nemoIconPool;}
    }

    public Subject<int> OnNemoIconClickSubject = new Subject<int>();

    public void Init()
    {
        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        NemoInfoDatabase nemoInfoDB = DatabaseCenter.Get<NemoInfoDatabase>();
        int[] hasUnit = userNemoDB.GetHasNemoIds();

        for(int i = 0; i < nemoIconPool.Length; ++i)
        {
            if(i < hasUnit.Length)
            {
                nemoIconPool[i].SetId(hasUnit[i]);
                nemoIcons.Add(nemoIconPool[i]);
                nemoIconPool[i].gameObject.SetActive(true);
            }
            else
            {
                nemoIconPool[i].gameObject.SetActive(false);
            }
            
            nemoIconPool[i].OnClickSubject.Subscribe(id => OnClickNemoIcon(id));
        }
    }

    public void OnClickNemoIcon(int id)
    {
        OnNemoIconClickSubject.OnNext(id);
    }
}
