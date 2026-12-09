using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Linq;
using DG.Tweening;

public class NemoList : MonoBehaviour
{
    [SerializeField] private Transform content;

    private List<NemoListIcon> nemoIcons = new List<NemoListIcon>();
    [SerializeField] private NemoListIcon[] nemoIconPool;

    public Subject<int> OnNemoIconClickSubject = new Subject<int>();

    public void Start()
    {
        Init();
    }

    public void Init()
    {
        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        NemoInfoDatabase nemoInfoDB = DatabaseCenter.Get<NemoInfoDatabase>();
        int nemoCount = nemoInfoDB.GetNemoCount();

        int[] keys = nemoInfoDB.NemoInfoDataDic.Keys.ToArray();

        for(int i = 0; i < nemoIconPool.Length; ++i)
        {
            if(i < nemoCount)
            {
                nemoIconPool[i].SetId(userNemoDB.GetNemoData(keys[i]).id);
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
