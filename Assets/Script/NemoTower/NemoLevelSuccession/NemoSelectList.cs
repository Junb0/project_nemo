using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using Zenject;

public class NemoSelectList : MonoBehaviour
{
    [SerializeField] private NemoIcon nemoIconPrefab;

    [SerializeField] private Transform iconParent;

    private List<NemoIcon> icons = new List<NemoIcon>();
    public Subject<int> OnClickSubject = new Subject<int>();
    [Inject] private PopupAgent popupAgent;

    private CompositeDisposable disposables = new CompositeDisposable();
    [SerializeField] private bool isCloseOnSelect = true;

    public void OpenPopup(int[] nemoIds, System.Action<int> onSelectCallback)
    {
        ClearIcons();

        foreach (var id in nemoIds)
        {
            var icon = Instantiate(nemoIconPrefab, iconParent);
            icon.SetId(id, false);
            disposables.Add(icon.OnClickSubject.Subscribe(nemoId => 
            {
                onSelectCallback?.Invoke(nemoId);

                if (isCloseOnSelect)
                    popupAgent.ClosePopup();
            }).AddTo(this));
            icons.Add(icon);
        }
    }

    public void ClearIcons()
    {
        disposables.Clear();
        foreach (var icon in icons)
        {
            Destroy(icon.gameObject);
        }
        icons.Clear();
    }
}
