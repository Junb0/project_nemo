using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

public class UnitListScroll : MonoBehaviour
{
    [SerializeField] private Transform content;
    [SerializeField] private NemoIconDetail nemoIconPrefab;
    [SerializeField] private NemoInfoUI displayUnitInformation;
    [SerializeField] private PopupAgent popupAgent;

    private List<NemoIconDetail> nemoIcons = new List<NemoIconDetail>();
    public List<NemoIconDetail> NemoIcons
    {
        get { return nemoIcons; }
    }
    
    public Subject<int> OnNemoIconClickSubject = new Subject<int>();

    public enum SortType
    {
        Id,
        Grade,
        Level,
        Power
    }
    private bool upsign;
    private SortType sortType = SortType.Power;

    public void Start()
    {
        Init(); 
    }

    public void Init()
    {
        List<int> spawnedIds = new List<int>();
        spawnedIds = nemoIcons.Select(n => n.Id).ToList();

        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        NemoInfoDatabase nemoInfoDB = DatabaseCenter.Get<NemoInfoDatabase>();
        int[] hasUnit = userNemoDB.GetHasNemoIds();

        for(int i = 0; i < hasUnit.Length; ++i)
        {
            if(spawnedIds.Contains(hasUnit[i]))
            {
                continue;
            }
            NemoIconDetail instance = ObjectPool.Spawn(nemoIconPrefab, content);
            instance.transform.localScale = Vector3.one;
            instance.SetId(hasUnit[i]);
            instance.OnClickSubject.Subscribe(id => OnClickNemoIcon(id)).AddTo(this);
            instance.DetailButton.onClick.RemoveAllListeners();  
            instance.DetailButton.onClick.AddListener(() => OnClickDisplayUnitIcon(instance.Id));
            nemoIcons.Add(instance);
        }

    }

    public SortType SortModeChange()
    {
        sortType = (SortType)(((int)sortType + 1) % Enum.GetValues(typeof(SortType)).Length);
        OnClickNemoIcon(-1);
        return sortType;
    }
    public bool SignModeChange()
    {
        upsign = !upsign;
        OnClickNemoIcon(-1);
        return upsign;
    }

    public void SortUnit(ref NemoIconDetail[] list, Func<int, bool> filterQuary = null)
    {
        Array.Sort(list, (a, b) =>
        {
            UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();

            
            if (filterQuary != null && ((!filterQuary(a.Id)) ^ (!filterQuary(b.Id))))
                return filterQuary(a.Id) ? 1 : -1;
            switch (sortType)
            {
                case SortType.Id:
                    if (upsign)
                        return a.Id - b.Id;
                    else
                        return b.Id - a.Id;
                case SortType.Grade:
                    if (upsign)
                        return userNemoDB.GetNemoData(a.Id).addGrade - userNemoDB.GetNemoData(b.Id).addGrade;
                    else
                        return userNemoDB.GetNemoData(b.Id).addGrade - userNemoDB.GetNemoData(a.Id).addGrade;
                case SortType.Level:
                    if (upsign)
                        return userNemoDB.GetLevel(a.Id) - userNemoDB.GetLevel(b.Id);
                    else
                        return userNemoDB.GetLevel(b.Id) - userNemoDB.GetLevel(a.Id);
                case SortType.Power:
                    if (upsign)
                        return a.Power - b.Power;
                    else
                        return b.Power - a.Power;
            }
            return 0;
        });
    }
    public void DisplayUnits(Func<int, bool> filterQuary = null, bool isLockLoadTotalPower = false)
    {
        
        Init();     
        for(int i = 0; i < nemoIcons.Count; ++i)
        {
            if(!filterQuary(nemoIcons[i].Id))
            {
                nemoIcons[i].gameObject.SetActive(false);
            }
            else
            {
                // nemoIcons[i].IsLockLoadTotalPower = isLockLoadTotalPower;
                // nemoIcons[i].SelectedImage.gameObject.SetActive(false);
                nemoIcons[i].gameObject.SetActive(true);
            }
        }

        NemoIconDetail[] displayList = nemoIcons.ToArray();

        SortUnit(ref displayList, filterQuary);
        
        for(int i = 0; i < displayList.Length; ++i)
        {
            displayList[i].transform.SetSiblingIndex(i);
        }


        // for (int i = 0, c = 0; i < removeList.Count; ++i)
        // {
        //     NemoIconDetail nemoIcon = null;

        //     if (c < nemoIcons.Count)
        //     {
        //         nemoIcon = nemoIcons[c++];
        //     }
        //     else
        //     {
        //         NemoIconDetail instance = ObjectPool.Spawn(nemoIconPrefab, content);
        //         instance.transform.localScale = Vector3.one;
        //         nemoIcon = instance;
        //         nemoIcon.OnClickSubject.Subscribe(id => OnClickNemoIcon(id));
        //         nemoIcon.DetailButton.onClick.RemoveAllListeners();  
        //         nemoIcon.DetailButton.onClick.AddListener(() => OnClickDisplayUnitIcon(nemoIcon.Id));
        //         nemoIcons.Add(nemoIcon);
        //         c++;
        //     }

        //     nemoIcon.SetId(removeList[i]);
        //     if (filterQuary != null && !filterQuary(removeList[i]))
        //     {
        //         nemoIcon.SelectedImage.gameObject.SetActive(true);
        //         nemoIcon.gameObject.SetActive(false);
        //     }
        //     else
        //     {
        //         nemoIcon.SelectedImage.gameObject.SetActive(false);
        //         nemoIcon.gameObject.SetActive(true);
        //     }
        //     // nemoIcon.gameObject.SetActive(true);
        //     nemoIcon.IsLockLoadTotalPower = isLockLoadTotalPower;
        // }
    }

    public void OnClickNemoIcon(int id)
    {
        OnNemoIconClickSubject.OnNext(id);
    }
    public void OnClickDisplayUnitIcon(int id)
    {
        displayUnitInformation = popupAgent.PushPopup("Popup/UnitInfo").GetComponent<NemoInfoUI>();
      
        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        int specLevel = userNemoDB.GetLevel(id);
        int realLevel = userNemoDB.GetNemoData(id).level;
        // displayUnitInformation.gameObject.SetActive(true);
        displayUnitInformation.SetId(id, realLevel, specLevel);
    }
/*
    public void OnClickDisplayUnitIcon(NemoIcon nemoIcon)
    {
        int id = nemoIcon.Id;

        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        int level = userNemoDB.GetNemoData(id).level;

        displayUnitInformation.GetComponent<DisplayUnitInformation>().Initialize(id, level);
        GetComponentInParent<PopupManagement>().PushPopup(displayUnitInformation);
    }*/
}
