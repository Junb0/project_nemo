using UniRx;
using UnityEngine;

public class AnotherStorySelectPopup : MonoBehaviour
{
    [SerializeField] private AnotherStorySelectUI[] anotherStorySelectUIs;

    public Subject<int> OnClickAnotherStorySelectButton = new Subject<int>();

    public void Start()
    {
        foreach (var ui in anotherStorySelectUIs)
        {
            ui.OnClickSelectButton.Subscribe(id =>
            {
                OnClickAnotherStorySelectButton.OnNext(id);
            }).AddTo(this);
        }
    }
}
