using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;

public class NemoSelectQuickPopup : MonoBehaviour
{
    [SerializeField] private NemoIcon nemoIconPrefab;
    [SerializeField] private Transform parent;
    private List<NemoIcon> nemoIcons = new List<NemoIcon>();
    public Subject<int> OnNemoIconClickSubject = new Subject<int>();

    private CompositeDisposable disposables = new CompositeDisposable();


    public void SetList(int[] activeIds)
    {
        disposables.Clear();
        for(int i = 0; i < activeIds.Length; ++i)
        {
            NemoIcon nemoIcon = ObjectPool.Spawn(nemoIconPrefab, parent);
            nemoIcon.SetId(activeIds[i]);
            nemoIcons.Add(nemoIcon);
            nemoIcon.transform.localScale = Vector3.one;

            disposables.Add(nemoIcon.OnClickSubject.Subscribe(id => OnClickNemoIcon(id)));
        }
    }
    public void OnClickNemoIcon(int id)
    {
        OnNemoIconClickSubject.OnNext(id);
    }
}
