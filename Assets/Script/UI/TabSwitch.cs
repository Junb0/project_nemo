using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using UniRx;

public class TabSwitch : MonoBehaviour
{
    [SerializeField]
    private GameObject[] tabObjects;

    [SerializeField]
    private Button[] tabButtons;

    [SerializeField]
    private int defaultTab = 0;

    [SerializeField]
    private bool disableActiveTabButton = true;

    [SerializeField]
    private bool switchDefaultOnEnable = true;

    private int _index = -1;
    public int CurrentIndex => _index;

    [SerializeField] private RectTransform tabPointer;
    [SerializeField] private Vector2Int tapPointerVisibleIndexRange = new Vector2Int(0, 1);

    [SerializeField] private GameObject tabParentObject;

    public Subject<int> OnTabChange = new Subject<int>();

    private void Awake()
    {
        for (int i = 0; i < tabButtons.Length; i++)
        {
            int index = i;
            tabButtons[i].onClick.AddListener(() => OnClickTab(index));
        }
    }

    private void OnEnable()
    {
        if (switchDefaultOnEnable)
        {
            OnClickTab(defaultTab);
        }
        if(tabPointer != null)
            tabPointer.gameObject.SetActive(false);
    }

    public void CloseTab()
    {
        if(tabParentObject != null)
            tabParentObject.gameObject.SetActive(false);

        if(tabPointer != null)
            tabPointer.gameObject.SetActive(false);
        _index = -1;
        OnTabChange.OnNext(-1);
    }

    public void OnClickTab(int index)
    {
        if(index == _index)
        {
            CloseTab();
            return;
        }

        if(tabParentObject != null)
            tabParentObject.gameObject.SetActive(true);


        _index = index;

        for (int i = 0; i < tabObjects.Length; i++)
        {
            tabObjects[i].SetActive(i == index);
        }

        if (disableActiveTabButton)
        {
            for (int i = 0; i < tabButtons.Length; i++)
            {
                tabButtons[i].interactable = i != index;
            }
        }

        if(tabPointer != null)
        {
            tabPointer.transform.DOMoveX(tabButtons[index].transform.position.x, 0.05f);

            if(index < tapPointerVisibleIndexRange.x || index > tapPointerVisibleIndexRange.y)
            {
                tabPointer.gameObject.SetActive(false);
            }
            else
            {
                tabPointer.gameObject.SetActive(true);
            }
        }

        OnTabChange.OnNext(index);
    }
}
