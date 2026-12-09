using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;

public class SelectNamoUI : MonoBehaviour
{
    [SerializeField] private NemoIcon selectNamoButton;
    [SerializeField] private Transform selectNamoButtonParent;
    private List<NemoIcon> nemoIcons = new List<NemoIcon>();
    public Subject<int> OnClickSubject = new Subject<int>();

    private int selectedNemoId = 0;
    void OnEnable()
    {
        if(nemoIcons.Count != 0)
        {
            return;
        }
        NemoInfoDatabase nemoInfoDatabase = DatabaseCenter.Get<NemoInfoDatabase>();
        PlayerIconDB playerIconDB = DatabaseCenter.Get<PlayerIconDB>();
        for(int i=0;i<nemoInfoDatabase.GetNemoCount();i++)
        {
            NemoIcon icon = Instantiate(selectNamoButton, selectNamoButtonParent);
            icon.gameObject.SetActive(true);
            icon.SetId(1001+i);
            nemoIcons.Add(icon);
            int index = i;
            icon.OnClickSubject.Subscribe(_ =>
            {
                UnSelectAll();
                nemoIcons[index].GetComponent<Image>().color = Color.red;
                selectedNemoId = index+1;
            }).AddTo(this);
        }
    }
    public void UnSelectAll()
    {
        for(int i=0;i<nemoIcons.Count;i++)
        {
            nemoIcons[i].GetComponent<Image>().color = Color.white;
        }
        selectedNemoId = 0;
    }

    public void Close()
    {
        if(selectedNemoId != 0)
        {
            OnClickSubject.OnNext(selectedNemoId);
        }
        selectedNemoId = 0;
        UnSelectAll();
        gameObject.SetActive(false);
    }

}
