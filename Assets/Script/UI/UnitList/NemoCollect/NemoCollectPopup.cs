using UniRx;
using UnityEngine;
using System.Linq;

public class NemoCollectPopup : MonoBehaviour
{
    [SerializeField] private NemoCollectPopupElement[] popupElements;
    [SerializeField] private NemoCollectAbilityIndex abilityIndex;
    private CompositeDisposable disposables = new CompositeDisposable();

    public void Start()
    {
        NemoCollectInfoDatabase nemoCollectInfoDatabase = DatabaseCenter.Get<NemoCollectInfoDatabase>();
        int[] nemoCollectIDs = nemoCollectInfoDatabase.AllNemoCollectIDs();

        for (int i = 0; i < popupElements.Length; i++)
        {
            if (i < nemoCollectIDs.Length)
            {
                popupElements[i].SetData(nemoCollectIDs[i]);
                popupElements[i].gameObject.SetActive(true);
            }
            else
            {
                popupElements[i].gameObject.SetActive(false);
            }
        }

        popupElements.Select(x => x.OnClickSubject)
            .Merge()
            .Subscribe(OnClickNemoCollectPopupElement)
            .AddTo(disposables);
    }

    private void OnClickNemoCollectPopupElement(int id)
    {
        NemoCollectInfoDatabase nemoCollectInfoDatabase = DatabaseCenter.Get<NemoCollectInfoDatabase>();
        var abilityInfosDict = nemoCollectInfoDatabase.GetAllCollectAbilityInfo(id);

        abilityIndex.SetId(id);
    }
}
