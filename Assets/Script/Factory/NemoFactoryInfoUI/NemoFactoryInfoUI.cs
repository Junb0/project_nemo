using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
public class NemoFactoryInfoUI : MonoBehaviour
{
    [SerializeField] private NemoList nemoList;
    [SerializeField] private NemoInfoUI nemoInfoUI;
    [SerializeField] private NemoTrainingUI nemoTrainingUI;

    [SerializeField] private GameObject popupContent;

    private int nemoId = 0;

    public void Start()
    {
        nemoList.OnNemoIconClickSubject.Subscribe(id => Open(id));
    }

    public void Open(int nemoId)
    {
        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        popupContent.gameObject.SetActive(true);

        this.nemoId = nemoId;
        // nemoInfoUI.SetId(nemoId);
        nemoTrainingUI.SetLevel(nemoId, userNemoDB.GetNemoData(nemoId).level);
    }

    public void Close()
    {
        popupContent.gameObject.SetActive(false);
    }
}
