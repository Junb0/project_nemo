using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UniRx;

public class FactoryTabButton : MonoBehaviour
{
    [SerializeField] private FactoryUI factoryUI;
    [SerializeField] private Button button;
    [SerializeField] private TextMeshProUGUI text;

    [SerializeField] private int index;
    
    public void Start()
    {
        factoryUI.OnChangeTab.Subscribe(i =>
        {
            SetOn(i);
        });

        SetOn(factoryUI.Index);
    }

    public void OnClick()
    {
        factoryUI.OnAction(index);
    }

    public void SetOn(int index)
    {
        // button.interactable = this.index != index;
        // button.image.color = this.index == index ? Color.white : Color.clear;
    }
}
